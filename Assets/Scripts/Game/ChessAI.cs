using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Sakk AI motor.
///
/// KERESESI STACK:
///   RequestMove()      - hatterzsakon inditja a keresest (Task.Run), UI szabad marad
///   SearchBestMove()   - iterative deepening 1..MAX_DEPTH-ig (vagy ido korlat)
///   PVS()              - Principal Variation Search alfa-beta vagassal
///                        + transzpoziciós tabla probe/store
///                        + move ordering (TT best -> captures MVV-LVA -> killers -> history)
///                        + null move pruning (depth >= 3, nem sakkban)
///                        + Late Move Reductions (i >= 4, depth >= 3, csendes lepes)
///   Evaluate()         - anyagi ertek + piece-square pozicio bonus
///
/// NULL MOVE PRUNING:
///   Ha az aktualis fel "nem lep" (null move) es az ellenfél válasza is beta felett van
///   csökkentett melysegen, akkor ez az ag vágható. Zugzwang-guard: kizarjuk ha
///   a lepő felnek 2-nel kevesebb nem-kiraly figuraja van.
///
/// LATE MOVE REDUCTIONS (LMR):
///   A lepeslista vegén lévo csendes lepeseket (i >= LMR_MOVE_LIMIT) csökkentett
///   melysegen keressuk. Ha az eredmeny alpha felett van, újrakeresés teljes melysegen.
///   Nem alkalmazható: sakk, utes, eloleptetés.
///
/// THREADING:
///   A kereses System.Threading.Tasks.Task.Run()-on fut.
///   A callback (bestMove -> ExecuteMoveAI) volatile flag + Update() mintán keresztül
///   tér vissza a főszálra.
///
/// ILLESZKEDÉS:
///   GamePanelController elvarja:
///     bool IsThinking
///     Action&lt;string&gt; OnVariantUpding
///     void RequestMove(board, isWhite, callback)
/// </summary>
public class ChessAI : MonoBehaviour
{
    // ── Konfiguracio ──────────────────────────────────────────────────────
    private const int MAX_DEPTH     = 6;
    private const int INF           = 1_000_000;
    private const int MATE_SCORE    =   900_000;  // >= ennyi -> matt
    private const int TIME_LIMIT_MS =   3_000;    // ms, iterative deepening idokorlat

    // Null move pruning parameterek
    private const int NMP_MIN_DEPTH = 3;   // minimum melyseg az NMP-hez
    private const int NMP_REDUCTION = 2;   // R: mennyivel csökkentjük a melységet

    // Late Move Reductions parameterek
    private const int LMR_MOVE_LIMIT = 4;  // i >= ennyitől alkalmazzuk
    private const int LMR_MIN_DEPTH  = 3;  // minimum melyseg az LMR-hez

    // ── Publikus allapot ──────────────────────────────────────────────────
    public bool IsThinking { get; private set; }

    /// <summary>Hatterzsakról érkező variáns-szöveg; az Update() olvassa ki a főszálon.</summary>
    public Action<string> OnVariantUpding;

    // ── Belso keresési allapot ────────────────────────────────────────────
    private TranspositionTable _tt = new TranspositionTable(32);

    // Killer slots: [maxDepth, 2] – elég nagy a dinamikus mélységhez (max 4x szorzó)
    private readonly Move[,] _killers = new Move[MAX_DEPTH * 4 + 4, 2];

    // History: [szin(0=feher,1=fekete), fromCol, fromRow, toCol, toRow]
    private readonly int[,,,,] _history = new int[2, 8, 8, 8, 8];

    private CancellationTokenSource _cts;

    // Callback visszateres a főszálra (volatile: hatterzsal irja, Update() olvassa)
    private volatile bool _hasPendingMove;
    private int _pendingFc, _pendingFr, _pendingTc, _pendingTr;
    private Action<int, int, int, int> _moveCallback;

    // ── Unity Lifecycle ───────────────────────────────────────────────────

    private void Update()
    {
        if (_hasPendingMove)
        {
            _hasPendingMove = false;
            _moveCallback?.Invoke(_pendingFc, _pendingFr, _pendingTc, _pendingTr);
        }
    }

    private void OnDestroy()
    {
        _cts?.Cancel();
    }

    // ── Public API ────────────────────────────────────────────────────────

    public void RequestMove(
        ChessPieceData[,] board,
        bool isWhite,
        Action<int, int, int, int> callback,
        int difficulty = 1,
        float remainingTimeSec = float.MaxValue)
    {
        if (IsThinking) return;

        IsThinking = true;
        _moveCallback = callback;

        var boardCopy = CloneBoard(board);

        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        Task.Run(() =>
        {
            try
            {
                Move best = SearchBestMove(boardCopy, isWhite, token, difficulty, remainingTimeSec);

                if (!token.IsCancellationRequested && !best.IsNone)
                {
                    _pendingFc = best.FromCol;
                    _pendingFr = best.FromRow;
                    _pendingTc = best.ToCol;
                    _pendingTr = best.ToRow;
                    _hasPendingMove = true;
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                Debug.LogError("[ChessAI] Keresesi hiba: " + ex);
            }
            finally
            {
                IsThinking = false;
            }
        }, token);
    }

    // ── Iterative Deepening ───────────────────────────────────────────────

    private Move SearchBestMove(ChessPieceData[,] board, bool isWhite, CancellationToken ct,
                                  int difficulty = 1, float remainingTimeSec = float.MaxValue)
    {
        MoveOrderer.Reset(_killers, _history);

        // Alap mélység a nehézségi szint alapján: Easy=2, Medium=4, Hard=6
        int baseDepth = (difficulty + 1) * 2;
        if (baseDepth > MAX_DEPTH) baseDepth = MAX_DEPTH;

        // Anyagérték-alapú szorzó
        int totalValue = 0;
        for (int col = 0; col < 8; col++)
            for (int row = 0; row < 8; row++)
            {
                var piece = board[col, row];
                if (piece != null) totalValue += GetPieceValue(piece.type);
            }

        int multiplier;
        if (totalValue < 15) multiplier = 4;
        else if (totalValue < 30) multiplier = 3;
        else if (totalValue < 60) multiplier = 2;
        else multiplier = 1;

        // Idő alapú limitálás: <10s → nincs szorzó, <30s → max 2x
        if (remainingTimeSec < 10f)
            multiplier = 1;
        else if (remainingTimeSec < 30f && multiplier > 2)
            multiplier = 2;

        int maxDepth = baseDepth * multiplier;

        Move bestMove = Move.None;
        var startTime = DateTime.UtcNow;

        for (int depth = 1; depth <= maxDepth; depth++)
        {
            if (ct.IsCancellationRequested) break;
            if ((DateTime.UtcNow - startTime).TotalMilliseconds > TIME_LIMIT_MS) break;

            Move candidate = Move.None;
            int score = PVSRoot(board, depth, isWhite, ct, out candidate);

            if (!ct.IsCancellationRequested && !candidate.IsNone)
            {
                bestMove = candidate;
                OnVariantUpding?.Invoke($"melyseg={depth}/{maxDepth} ertek={score:+0;-0} lepes={bestMove}");
            }
        }

        Debug.Log($"[ChessAI] Depth: {baseDepth}x{multiplier}={maxDepth}, Material: {totalValue}, Time: {remainingTimeSec:F1}s");
        return bestMove;
    }

    // ── PVS gyoker (külön, hogy a legjobb lepest visszakapjuk) ───────────

    private int PVSRoot(
        ChessPieceData[,] board,
        int depth,
        bool isWhite,
        CancellationToken ct,
        out Move bestMove)
    {
        bestMove = Move.None;
        int alpha = -INF, beta = INF;
        int best  = -INF;

        ulong hash = ZobristHash.Compute(board, isWhite);
        Move ttBest = GetTTBestMove(hash);

        var rawMoves = GetAllMovesForSide(board, isWhite);
        if (rawMoves.Count == 0) return 0;

        var moves = MoveOrderer.Order(board, rawMoves, 0, ttBest, _killers, _history);

        for (int i = 0; i < moves.Count; i++)
        {
            if (ct.IsCancellationRequested) break;

            var m = moves[i];
            var child = SimulateMove(board, m);
            int score;

            if (i == 0)
            {
                score = -PVS(child, depth - 1, -beta, -alpha, !isWhite, ct, false);
            }
            else
            {
                score = -PVS(child, depth - 1, -alpha - 1, -alpha, !isWhite, ct, false);
                if (score > alpha && score < beta)
                    score = -PVS(child, depth - 1, -beta, -alpha, !isWhite, ct, false);
            }

            if (score > best)
            {
                best     = score;
                bestMove = m;
            }
            if (score > alpha) alpha = score;
            if (alpha >= beta) break;
        }

        var flag = best <= -INF + 1 ? TranspositionTable.EntryFlag.UpperBound
                 : best >= beta     ? TranspositionTable.EntryFlag.LowerBound
                                    : TranspositionTable.EntryFlag.Exact;
        _tt.Store(hash, depth, best, flag,
                  bestMove.FromCol, bestMove.FromRow, bestMove.ToCol, bestMove.ToRow);

        return best;
    }

    // ── PVS rekurziv kereses ──────────────────────────────────────────────

    /// <param name="nullMoveAllowed">
    /// Null move pruning csak egyszer alkalmazhatő egymás után – ha az előző hívás
    /// null move volt, a kővetkezőben tiltjuk (NMP lánc megakadályozása).
    /// </param>
    private int PVS(
        ChessPieceData[,] board,
        int depth,
        int alpha,
        int beta,
        bool isWhite,
        CancellationToken ct,
        bool nullMoveAllowed)
    {
        if (ct.IsCancellationRequested) return 0;

        ulong hash = ZobristHash.Compute(board, isWhite);

        // ── Transzpoziciós tabla probe ────────────────────────────────────
        var ttEntry = _tt.Probe(hash);
        if (ttEntry.HasValue && ttEntry.Value.Depth >= depth)
        {
            var e = ttEntry.Value;
            if (e.Flag == TranspositionTable.EntryFlag.Exact)      return e.Score;
            if (e.Flag == TranspositionTable.EntryFlag.LowerBound) alpha = Math.Max(alpha, e.Score);
            if (e.Flag == TranspositionTable.EntryFlag.UpperBound) beta  = Math.Min(beta,  e.Score);
            if (alpha >= beta) return e.Score;
        }

        // ── Level csúcs ───────────────────────────────────────────────────
        if (depth == 0)
        {
            int eval = Evaluate(board, isWhite);
            _tt.Store(hash, 0, eval, TranspositionTable.EntryFlag.Exact);
            return eval;
        }

        bool inCheck = IsKingInCheck(board, isWhite);

        // ── Null Move Pruning ─────────────────────────────────────────────
        // Feltetelek:
        //   - NMP engedélyezve (nem null move utáni hivas)
        //   - Elég nagy melység (>= NMP_MIN_DEPTH)
        //   - Nem sakkban
        //   - Nem zugzwang-gyanús: legalabb 2 nem-kiraly figura van
        if (nullMoveAllowed
            && depth >= NMP_MIN_DEPTH
            && !inCheck
            && CountNonKingPieces(board, isWhite) >= 2)
        {
            // Null move: az ellenfél lép, mi "kihagyjuk" a lepesünket
            // Csökkentett melységen keresünk (R = NMP_REDUCTION)
            int nullScore = -PVS(board, depth - 1 - NMP_REDUCTION,
                                 -beta, -beta + 1, !isWhite, ct,
                                 nullMoveAllowed: false);  // NMP lánc tiltása

            if (nullScore >= beta)
            {
                // Beta-vágás: ez az ág valószínűleg nem fog jobb eredményt adni
                // Tároljuk a táblában mint LowerBound
                _tt.Store(hash, depth, beta, TranspositionTable.EntryFlag.LowerBound);
                return beta;
            }
        }

        // ── Lépésgenerálás és rendezés ────────────────────────────────────
        Move ttBest = GetTTBestMove(hash);
        var rawMoves = GetAllMovesForSide(board, isWhite);

        if (rawMoves.Count == 0)
        {
            // Matt vagy patt
            return inCheck ? -(MATE_SCORE - (MAX_DEPTH - depth)) : 0;
        }

        var moves = MoveOrderer.Order(board, rawMoves, depth, ttBest, _killers, _history);

        // ── PVS lepéshurok ────────────────────────────────────────────────
        int bestScore = -INF;
        Move bestMove = Move.None;
        var origAlpha = alpha;

        for (int i = 0; i < moves.Count; i++)
        {
            if (ct.IsCancellationRequested) return 0;

            var m = moves[i];
            bool isCapture   = board[m.ToCol, m.ToRow] != null;
            bool isPromotion = IsPromotionMove(board, m);

            var child = SimulateMove(board, m);
            bool givesCheck = IsKingInCheck(child, !isWhite);

            int score;

            if (i == 0)
            {
                // PV-lépés: teljes ablak, teljes melység
                score = -PVS(child, depth - 1, -beta, -alpha, !isWhite, ct, true);
            }
            else
            {
                // ── Late Move Reductions (LMR) ────────────────────────────
                // Csak csendes (nem uto, nem eloleptetéses, nem sakkadó) lepésnél,
                // és csak ha elég mélyen vagyunk és elég sok lepest néztük már.
                bool applyLMR = i >= LMR_MOVE_LIMIT
                             && depth >= LMR_MIN_DEPTH
                             && !isCapture
                             && !isPromotion
                             && !givesCheck
                             && !inCheck;

                int searchDepth = applyLMR ? depth - 2 : depth - 1;

                // Scout próba (csökkentett melységgel ha LMR aktív)
                score = -PVS(child, searchDepth, -alpha - 1, -alpha, !isWhite, ct, true);

                // Re-search feltételek:
                //   1. LMR volt aktív és a scout fail-high-t adott -> teljes melység, szuk ablak
                //   2. Scout fail-high és az ablakban van -> teljes melység, teljes ablak
                if (applyLMR && score > alpha)
                {
                    // LMR-t leállítjuk, újrakeresés teljes melységgel (szuk ablak)
                    score = -PVS(child, depth - 1, -alpha - 1, -alpha, !isWhite, ct, true);
                }
                if (score > alpha && score < beta)
                {
                    // Teljes ablakos újrakeresés (PVS fail-high)
                    score = -PVS(child, depth - 1, -beta, -alpha, !isWhite, ct, true);
                }
            }

            if (score > bestScore)
            {
                bestScore = score;
                bestMove  = m;
            }
            if (score > alpha) alpha = score;

            if (alpha >= beta)
            {
                // Beta-vágás: csak csendes lepésnél frissítjük a killer/history-t
                if (!isCapture)
                    MoveOrderer.UpdateOnCutoff(m, depth, _killers, _history, isWhite);
                break;
            }
        }

        // ── TT tárolás ────────────────────────────────────────────────────
        TranspositionTable.EntryFlag storeFlag;
        if (bestScore <= origAlpha)  storeFlag = TranspositionTable.EntryFlag.UpperBound;
        else if (bestScore >= beta)  storeFlag = TranspositionTable.EntryFlag.LowerBound;
        else                         storeFlag = TranspositionTable.EntryFlag.Exact;

        _tt.Store(hash, depth, bestScore, storeFlag,
                  bestMove.FromCol, bestMove.FromRow, bestMove.ToCol, bestMove.ToRow);

        return bestScore;
    }

    // ── Ertékelőfüggvény ──────────────────────────────────────────────────

    private static int Evaluate(ChessPieceData[,] board, bool isWhite)
    {
        int score = 0;

        for (int c = 0; c < 8; c++)
            for (int r = 0; r < 8; r++)
            {
                var p = board[c, r];
                if (p == null) continue;
                int val = MaterialValue(p.type) + PositionBonus(p.type, c, r, p.isWhite);
                score += p.isWhite == isWhite ? val : -val;
            }

        return score;
    }

    private static int GetPieceValue(PieceType t) => t switch
    {
        PieceType.Gyalog  => 1,  PieceType.Gyaraly => 1,
        PieceType.Huszar  => 3,  PieceType.Futo    => 3,
        PieceType.Furaly  => 3,  PieceType.Fuszar  => 6,
        PieceType.Bastya  => 5,  PieceType.Hustya  => 8,
        PieceType.Vezer   => 9,  PieceType.Huzer   => 12,
        _                 => 0,
    };

    private static int MaterialValue(PieceType t) => t switch
    {
        PieceType.Kiraly  => 20000,
        PieceType.Gyalog  =>   100,
        PieceType.Gyaraly =>   220,
        PieceType.Futo    =>   330,
        PieceType.Huszar  =>   320,
        PieceType.Furaly  =>   390,
        PieceType.Bastya  =>   500,
        PieceType.Fuszar  =>   640,
        PieceType.Hustya  =>   820,
        PieceType.Vezer   =>   900,
        PieceType.Huzer   =>  1400,
        _                 =>   100,
    };

    private static int PositionBonus(PieceType t, int col, int row, bool isWhite)
    {
        if (t == PieceType.Gyalog || t == PieceType.Gyaraly)
        {
            int advance = isWhite ? row : (7 - row);
            return advance * 5;
        }
        if (t == PieceType.Kiraly)
        {
            int centerDist = Math.Abs(col - 3) + Math.Abs(row - 3);
            return centerDist * 3;
        }
        int distC = Math.Abs(col - 3);
        int distR = Math.Abs(row - 3);
        return (6 - distC - distR) * 3;
    }

    // ── Segedek ───────────────────────────────────────────────────────────

    /// <summary>
    /// Null move pruning zugzwang-guard: megszamolja az adott szin nem-kiraly figurait.
    /// Ha <= 1, zugzwang-gyanús pozíció, NMP-t kikapcsoljuk.
    /// </summary>
    private static int CountNonKingPieces(ChessPieceData[,] board, bool isWhite)
    {
        int count = 0;
        for (int c = 0; c < 8; c++)
            for (int r = 0; r < 8; r++)
            {
                var p = board[c, r];
                if (p != null && p.isWhite == isWhite && p.type != PieceType.Kiraly)
                    count++;
            }
        return count;
    }

    /// <summary>
    /// Eloleptetési lépés-e? LMR tiltásához szükséges.
    /// Gyalog vagy Gyáraly az utolsó sorba lép.
    /// </summary>
    private static bool IsPromotionMove(ChessPieceData[,] board, Move m)
    {
        var p = board[m.FromCol, m.FromRow];
        if (p == null) return false;
        if (p.type != PieceType.Gyalog && p.type != PieceType.Gyaraly) return false;
        return p.isWhite ? (m.ToRow == 7) : (m.ToRow == 0);
    }

    /// <summary>Az adott szin összes legális lepése (sakk-szüréssel).</summary>
    private static List<(int fc, int fr, int tc, int tr)> GetAllMovesForSide(
        ChessPieceData[,] board, bool isWhite)
    {
        var result = new List<(int, int, int, int)>();

        for (int c = 0; c < 8; c++)
            for (int r = 0; r < 8; r++)
            {
                var p = board[c, r];
                if (p == null || p.isWhite != isWhite) continue;

                var pseudo = GetPseudoMoves(board, c, r);
                foreach (var (tc, tr) in pseudo)
                {
                    var sim = SimulateMove(board, new Move(c, r, tc, tr));
                    if (!IsKingInCheck(sim, isWhite))
                        result.Add((c, r, tc, tr));
                }
            }

        return result;
    }

    private static ChessPieceData[,] SimulateMove(ChessPieceData[,] b, Move m)
    {
        var nb = new ChessPieceData[8, 8];
        for (int c = 0; c < 8; c++)
            for (int r = 0; r < 8; r++)
                nb[c, r] = b[c, r]?.Clone();

        var piece = nb[m.FromCol, m.FromRow];
        if (piece == null) return nb;

        piece.col = m.ToCol;
        piece.row = m.ToRow;
        nb[m.ToCol,   m.ToRow]   = piece;
        nb[m.FromCol, m.FromRow] = null;

        if (piece.type == PieceType.Gyalog || piece.type == PieceType.Gyaraly)
        {
            bool promoted = piece.isWhite ? (m.ToRow == 7) : (m.ToRow == 0);
            if (promoted) piece.type = PieceType.Vezer;
        }

        return nb;
    }

    private static ChessPieceData[,] CloneBoard(ChessPieceData[,] b)
    {
        var nb = new ChessPieceData[8, 8];
        for (int c = 0; c < 8; c++)
            for (int r = 0; r < 8; r++)
                nb[c, r] = b[c, r]?.Clone();
        return nb;
    }

    private static List<(int, int)> GetPseudoMoves(ChessPieceData[,] b, int col, int row)
    {
        var moves = new List<(int, int)>();
        var piece = b[col, row];
        if (piece == null) return moves;
        bool w = piece.isWhite;

        switch (piece.type)
        {
            case PieceType.Gyalog:  PawnMoves(b,col,row,w,moves); break;
            case PieceType.Gyaraly: PawnMoves(b,col,row,w,moves); KingMoves(b,col,row,w,moves); break;
            case PieceType.Futo:    DiagMoves(b,col,row,w,moves); break;
            case PieceType.Furaly:  DiagMoves(b,col,row,w,moves); KingMoves(b,col,row,w,moves); break;
            case PieceType.Huszar:  KnightMoves(b,col,row,w,moves); break;
            case PieceType.Fuszar:  KnightMoves(b,col,row,w,moves); DiagMoves(b,col,row,w,moves); break;
            case PieceType.Bastya:  StraightMoves(b,col,row,w,moves); break;
            case PieceType.Hustya:  StraightMoves(b,col,row,w,moves); KnightMoves(b,col,row,w,moves); break;
            case PieceType.Vezer:   StraightMoves(b,col,row,w,moves); DiagMoves(b,col,row,w,moves); break;
            case PieceType.Huzer:   StraightMoves(b,col,row,w,moves); DiagMoves(b,col,row,w,moves); KnightMoves(b,col,row,w,moves); break;
            case PieceType.Kiraly:  KingMoves(b,col,row,w,moves); break;
        }
        return moves;
    }

    private static bool IsKingInCheck(ChessPieceData[,] b, bool isWhiteKing)
    {
        int kc = -1, kr = -1;
        for (int c = 0; c < 8; c++)
            for (int r = 0; r < 8; r++)
            {
                var p = b[c, r];
                if (p != null && p.type == PieceType.Kiraly && p.isWhite == isWhiteKing)
                { kc = c; kr = r; break; }
            }
        if (kc < 0) return false;

        for (int c = 0; c < 8; c++)
            for (int r = 0; r < 8; r++)
            {
                var p = b[c, r];
                if (p == null || p.isWhite == isWhiteKing) continue;
                foreach (var mv in GetPseudoMoves(b, c, r))
                    if (mv.Item1 == kc && mv.Item2 == kr) return true;
            }
        return false;
    }

    private Move GetTTBestMove(ulong hash)
    {
        var e = _tt.Probe(hash);
        if (!e.HasValue) return Move.None;
        return new Move(e.Value.BestFromCol, e.Value.BestFromRow,
                        e.Value.BestToCol,   e.Value.BestToRow);
    }

    // ── Figura-lepes generatorok ──────────────────────────────────────────

    private static bool InBounds(int c, int r) => c >= 0 && c < 8 && r >= 0 && r < 8;

    private static void TryAdd(List<(int,int)> m, int c, int r)
    { if (!m.Contains((c,r))) m.Add((c,r)); }

    private static bool CanLand(ChessPieceData[,] b, int col, int row, bool isWhite)
    {
        if (!InBounds(col, row)) return false;
        var p = b[col, row];
        return p == null || p.isWhite != isWhite;
    }

    private static void PawnMoves(ChessPieceData[,] b, int col, int row, bool w, List<(int,int)> m)
    {
        int dir = w ? 1 : -1;
        int nr  = row + dir;
        if (!InBounds(col, nr)) return;
        if (b[col, nr] == null)
        {
            TryAdd(m, col, nr);
            bool start = w ? row == 1 : row == 6;
            int  nr2   = row + 2 * dir;
            if (start && InBounds(col, nr2) && b[col, nr2] == null) TryAdd(m, col, nr2);
        }
        foreach (int dc in new[]{-1,1})
        {
            int nc = col + dc;
            if (!InBounds(nc, nr)) continue;
            var t = b[nc, nr];
            if (t != null && t.isWhite != w) TryAdd(m, nc, nr);
        }
    }

    private static void KingMoves(ChessPieceData[,] b, int col, int row, bool w, List<(int,int)> m)
    {
        int[] dx = {-1,0,1,-1,1,-1,0,1};
        int[] dy = {-1,-1,-1,0,0,1,1,1};
        for (int i = 0; i < 8; i++) { int nc=col+dx[i],nr=row+dy[i]; if(CanLand(b,nc,nr,w)) TryAdd(m,nc,nr); }
    }

    private static void KnightMoves(ChessPieceData[,] b, int col, int row, bool w, List<(int,int)> m)
    {
        int[] dc = {1,2,2,1,-1,-2,-2,-1};
        int[] dr = {2,1,-1,-2,-2,-1,1,2};
        for (int i = 0; i < 8; i++) { int nc=col+dc[i],nr=row+dr[i]; if(CanLand(b,nc,nr,w)) TryAdd(m,nc,nr); }
    }

    private static void DiagMoves(ChessPieceData[,] b, int col, int row, bool w, List<(int,int)> m)
        => RayMoves(b,col,row,w,m,new[]{1,1,-1,-1},new[]{1,-1,1,-1});

    private static void StraightMoves(ChessPieceData[,] b, int col, int row, bool w, List<(int,int)> m)
        => RayMoves(b,col,row,w,m,new[]{0,0,1,-1},new[]{1,-1,0,0});

    private static void RayMoves(ChessPieceData[,] b, int col, int row, bool w,
        List<(int,int)> m, int[] dc, int[] dr)
    {
        for (int d = 0; d < dc.Length; d++)
        {
            int nc = col+dc[d], nr = row+dr[d];
            while (InBounds(nc,nr))
            {
                var t = b[nc,nr];
                if (t == null) { TryAdd(m,nc,nr); }
                else { if (t.isWhite != w) TryAdd(m,nc,nr); break; }
                nc += dc[d]; nr += dr[d];
            }
        }
    }
}
