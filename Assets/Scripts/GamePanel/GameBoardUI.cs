using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// A sakktábla UI-ja a Parti panelen belül.
/// 8x8 racs, amelyen a figurak elhelyezhetok es mozgathatok.
///
/// FONTOS: A figura szin-azonositasa ChessPieceData.isWhite alapjan tortenik,
/// NEM a row pozicio alapjan – igy a mozgas soran sem vesz el az informacio.
/// </summary>
public class GameBoardUI : MonoBehaviour
{
    // ── Inspector kotesek ───────────────────────────────────────────────

    [Header("Tabla beallitasok")]
    public Color lightSquareColor = new Color(0.83f, 0.72f, 0.59f);
    public Color darkSquareColor  = new Color(0.42f, 0.30f, 0.23f);
    public Color selectedColor    = new Color(1f,   0.84f, 0.0f, 0.7f);
    public Color validMoveColor   = new Color(0f,   0.8f,  0.0f, 0.6f);
    public Color lastMoveColor    = new Color(1f,   0.84f, 0.0f, 0.3f);
    public Color inCheckColor     = new Color(1f,   0.1f,  0.1f, 0.6f);

    // ── Belso strukturak ─────────────────────────────────────────────────

    private class Square
    {
        public Image background;
        public Image pieceImage;
        public Color baseColor;
        public int col, row;
    }

    private Square[,] _squares = new Square[8, 8];
    private ChessPieceData[,] _board = new ChessPieceData[8, 8];

    private bool _isWhiteTurn = true;
    private bool _locked = false;
    private int? _selCol = null;
    private int? _selRow = null;
    private bool _selIsOwn = false;
    private List<(int c, int r)> _validMoves = new List<(int, int)>();
    private (int c, int r)? _lastMoveFrom = null;
    private (int c, int r)? _lastMoveTo   = null;

    private Action<string, bool> _onMoveMade;

    // ── Animacio ──────────────────────────────────────────────────────────
    private bool _animating = false;
    private const float MOVE_ANIM_DURATION = 0.2f;
    private Coroutine _moveAnimCoroutine;
    private GameObject _moveAnimGO;
    private int _animToCol, _animToRow;
    private PieceType _animType;
    private bool _animIsWhite;

    // AI hozzaferes
    public ChessPieceData[,] Board => _board;
    public bool IsWhiteTurn => _isWhiteTurn;

    /// <summary>Letiltja a tábla interakciót (játék végén).</summary>
    public void LockBoard()
    {
        _locked = true;
        ClearSelection();
    }

    private GamePanelController _panelController;

    // ── Zobrist hash ─────────────────────────────────────────────────────
    // Az aktualis tablaallas inkrementalis Zobrist hashje.
    // Lepesenkent XOR-ral frissitjuk – nem kell minden lepesnel ujraszamolni.
    // _positionHashCounts: haromszoros ismetles detekcioja ulong kulccsal.
    // CurrentZobristHash: a ChessAI szamara erheto el (transzpoziciós tabla).
    private ulong _zobristHash;
    private readonly Dictionary<ulong, int> _positionHashCounts = new Dictionary<ulong, int>();
    public ulong CurrentZobristHash => _zobristHash;

    // ── Inicializalas ───────────────────────────────────────────────────

    public void Init(
        List<ChessPieceData> whitePieces,
        List<ChessPieceData> blackPieces,
        Action<string, bool> onMoveMade)
    {
        _onMoveMade = onMoveMade;
        _panelController = GetComponentInParent<GamePanelController>();
        _locked = false;
        _animating = false;

        BuildSquares();
        PlacePieces(whitePieces, blackPieces);

        // Zobrist hash teljes kiszamitasa az indulo allasbol.
        // Ezutan minden lepesnel inkrementalisan frissitjuk ExecuteMove()-ban.
        _positionHashCounts.Clear();
        _zobristHash = global::ZobristHash.Compute(_board, _isWhiteTurn);
        RecordPosition();
    }

    // ── Tabla felepitese ─────────────────────────────────────────────────

    private void BuildSquares()
    {
        var grid = GetComponent<GridLayoutGroup>();
        if (grid != null) DestroyImmediate(grid);

        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        float cellSize = 1f / 8f;

        for (int row = 7; row >= 0; row--)
        {
            for (int col = 0; col < 8; col++)
            {
                // Külső keret – fekete border
                var sqGO = new GameObject($"Sq_{col}_{row}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                sqGO.transform.SetParent(transform, false);

                var sqRT = sqGO.GetComponent<RectTransform>();
                sqRT.anchorMin = new Vector2(col * cellSize, row * cellSize);
                sqRT.anchorMax = new Vector2((col + 1) * cellSize, (row + 1) * cellSize);
                sqRT.offsetMin = Vector2.zero;
                sqRT.offsetMax = Vector2.zero;
                sqGO.GetComponent<Image>().color = Color.black;

                // Belső szín – 3px border elhagyásával
                bool isLight = (col + row) % 2 == 1;
                var innerGO = new GameObject("Inner", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                innerGO.transform.SetParent(sqGO.transform, false);
                var innerRT = innerGO.GetComponent<RectTransform>();
                innerRT.anchorMin = Vector2.zero;
                innerRT.anchorMax = Vector2.one;
                innerRT.offsetMin = new Vector2(2f, 2f);
                innerRT.offsetMax = new Vector2(-2f, -2f);
                var bg = innerGO.GetComponent<Image>();
                bg.color = isLight ? lightSquareColor : darkSquareColor;
                bg.raycastTarget = false;

                var pieceGO = new GameObject("Piece", typeof(RectTransform));
                pieceGO.transform.SetParent(sqGO.transform, false);
                var rt = pieceGO.GetComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = new Vector2(4, 4);
                rt.offsetMax = new Vector2(-4, -4);
                var pieceImg = pieceGO.AddComponent<Image>();
                pieceImg.color = Color.clear;
                pieceImg.preserveAspect = true;
                pieceImg.raycastTarget = false;

                _squares[col, row] = new Square
                {
                    background = bg,
                    pieceImage = pieceImg,
                    baseColor  = bg.color,
                    col = col,
                    row = row
                };

                int cc = col, rr = row;
                var btn = sqGO.AddComponent<Button>();
                btn.transition = Selectable.Transition.None;
                btn.onClick.AddListener(() => OnSquareClicked(cc, rr));
            }
        }
    }

    // ── Figurak elhelyezese ──────────────────────────────────────────────

    private void PlacePieces(List<ChessPieceData> white, List<ChessPieceData> black)
    {
        foreach (var p in white)
        {
            if (p.col >= 0 && p.row >= 0 && p.col < 8 && p.row < 8)
            {
                var placed = p.Clone();
                placed.isWhite = true;
                _board[placed.col, placed.row] = placed;
                SetPieceSprite(placed.col, placed.row, placed.type, isWhite: true);
            }
        }

        foreach (var p in black)
        {
            if (p.col >= 0 && p.row >= 0 && p.col < 8 && p.row < 8)
            {
                int mirroredRow = 7 - p.row;
                var placed = p.Clone();
                placed.row = mirroredRow;
                placed.isWhite = false;
                _board[placed.col, placed.row] = placed;
                SetPieceSprite(placed.col, placed.row, placed.type, isWhite: false);
            }
        }
    }

    private void SetPieceSprite(int col, int row, PieceType type, bool isWhite)
    {
        if (_squares[col, row] == null) return;
        var img = _squares[col, row].pieceImage;

        Sprite sp = PieceSprites.Get(type, isWhite ? PieceSprites.Variant.Vilagos : PieceSprites.Variant.Sotet);

        if (sp == null)
        {
            string prefix = isWhite ? "Vilagos" : "Sotet";
            sp = Resources.Load<Sprite>($"Figurak/{prefix}{PieceTypeName(type)}");
        }

        if (sp != null) { img.sprite = sp; img.color = Color.white; }
        else            { img.sprite = null; img.color = Color.clear; }
    }

    private static string PieceTypeName(PieceType t) => t switch
    {
        PieceType.Kiraly  => "Kiraly",  PieceType.Gyalog  => "Gyalog",
        PieceType.Gyaraly => "Gyaraly", PieceType.Futo    => "Futo",
        PieceType.Huszar  => "Huszar",  PieceType.Furaly  => "Furaly",
        PieceType.Bastya  => "Bastya",  PieceType.Fuszar  => "Fuszar",
        PieceType.Hustya  => "Hustya",  PieceType.Vezer   => "Vezer",
        PieceType.Huzer   => "Huzer",   _                 => "Gyalog"
    };

    // ── Klikk kezeles ───────────────────────────────────────────────────

    private void OnSquareClicked(int col, int row)
    {
        if (_locked || _animating) return;

        if (_selCol.HasValue && _selIsOwn && _validMoves.Contains((col, row)))
        {
            ExecuteMove(_selCol.Value, _selRow.Value, col, row);
            ClearSelection();
            return;
        }

        ClearSelection();

        var piece = _board[col, row];
        if (piece != null)
        {
            bool isOwnPiece = (_isWhiteTurn && piece.isWhite) || (!_isWhiteTurn && !piece.isWhite);
            SelectSquare(col, row, isOwnPiece);
        }
    }

    private void SelectSquare(int col, int row, bool isOwn)
    {
        _selCol = col;
        _selRow = row;
        _selIsOwn = isOwn;
        HighlightSquare(col, row, selectedColor);
        _validMoves = GetValidMoves(col, row);
        foreach (var (c, r) in _validMoves)
            HighlightSquare(c, r, validMoveColor);
    }

    private void ClearSelection()
    {
        if (_selCol.HasValue) RestoreSquareColor(_selCol.Value, _selRow.Value);
        foreach (var (c, r) in _validMoves) RestoreSquareColor(c, r);
        _selCol = null; _selRow = null; _selIsOwn = false; _validMoves.Clear();
    }

    // ── Lepes vegrehajtasa ───────────────────────────────────────────────

    private void ExecuteMove(int fromCol, int fromRow, int toCol, int toRow)
    {
        var piece = _board[fromCol, fromRow];
        if (piece == null) return;

        bool pieceIsWhite = piece.isWhite;

        // Zobrist inkrementalis frissites (lepes ELOTT)
        // 1. Letott figura kivonasa (ha van)
        var captured = _board[toCol, toRow];
        if (captured != null)
            _zobristHash ^= global::ZobristHash.PieceValue(toCol, toRow, captured.type, captured.isWhite);
        // 2. Mozgo figura kivonasa a regi mezorol
        _zobristHash ^= global::ZobristHash.PieceValue(fromCol, fromRow, piece.type, piece.isWhite);

        // Tabla allapot frissitese
        _board[toCol, toRow] = null;
        ClearPieceSprite(toCol, toRow);

        piece.col = toCol;
        piece.row = toRow;
        _board[toCol, toRow]     = piece;
        _board[fromCol, fromRow] = null;

        // Gyalog eloleptetés: ha az utolso sorba er, vezerré valik
        if (piece.type == PieceType.Gyalog || piece.type == PieceType.Gyaraly)
        {
            bool reachedEnd = pieceIsWhite ? (toRow == 7) : (toRow == 0);
            if (reachedEnd)
                piece.type = PieceType.Vezer;
        }

        // Zobrist inkrementalis frissites (lepes UTAN)
        // 3. Mozgo figura (esetleg eloleptetett tipussal) hozzaadasa az uj mezore
        _zobristHash ^= global::ZobristHash.PieceValue(toCol, toRow, piece.type, piece.isWhite);
        // 4. Side-to-move bit valtas
        _zobristHash ^= global::ZobristHash.SideToMoveValue;

        // UI frissites – animalt
        StartMoveAnimation(fromCol, fromRow, toCol, toRow, piece.type, pieceIsWhite);

        if (_lastMoveFrom.HasValue) RestoreSquareColor(_lastMoveFrom.Value.c, _lastMoveFrom.Value.r);
        if (_lastMoveTo.HasValue)   RestoreSquareColor(_lastMoveTo.Value.c,   _lastMoveTo.Value.r);
        _lastMoveFrom = (fromCol, fromRow);
        _lastMoveTo   = (toCol, toRow);
        HighlightSquare(fromCol, fromRow, lastMoveColor);
        HighlightSquare(toCol,   toRow,   lastMoveColor);

        string notation = BuildNotation(piece.type, fromCol, fromRow, toCol, toRow);
        _onMoveMade?.Invoke(notation, _isWhiteTurn);

        RecordPosition();
        CheckGameEndConditions();

        _isWhiteTurn = !_isWhiteTurn;
    }

    // ── AI lepes ────────────────────────────────────────────────────────

    public void ExecuteMoveAI(int fromCol, int fromRow, int toCol, int toRow)
    {
        var piece = _board[fromCol, fromRow];
        if (piece == null)
        {
            Debug.LogWarning($"[GameBoardUI] AI lepes: nincs figura ({fromCol},{fromRow})-on");
            return;
        }

        var target = _board[toCol, toRow];
        if (target != null && target.isWhite == piece.isWhite)
        {
            Debug.LogWarning($"[GameBoardUI] AI ervenytelen lepes (sajat figura utese): ({fromCol},{fromRow})->({toCol},{toRow})");
            return;
        }

        var sim = SimulateMove(_board, fromCol, fromRow, toCol, toRow);
        if (IsKingInCheckOnBoard(sim, piece.isWhite))
        {
            Debug.LogWarning($"[GameBoardUI] AI lepes utan sakkban marad: ({fromCol},{fromRow})->({toCol},{toRow})");
            return;
        }

        ExecuteMove(fromCol, fromRow, toCol, toRow);
    }

    // ── Lepeslogika ──────────────────────────────────────────────────────
    //
    // ARCHITEKTURA:
    //   GetValidMoves()        -> legalis lepesek (lepes utan nem marad sakk)
    //   GetPseudoMoves()       -> pseudo-legal (sakk-szures nelkul, NEM rekurziv)
    //   IsKingInCheckOnBoard() -> GetPseudoMoves() alapjan, NEM rekurziv
    //   SimulateMove()         -> immutable tablamasolat (AI keresohöz)

    private List<(int, int)> GetValidMoves(int col, int row)
    {
        var piece = _board[col, row];
        if (piece == null) return new List<(int, int)>();

        var pseudo = GetPseudoMoves(_board, col, row);
        bool isWhite = piece.isWhite;
        var legal = new List<(int, int)>(pseudo.Count);
        foreach (var (tc, tr) in pseudo)
        {
            var sim = SimulateMove(_board, col, row, tc, tr);
            if (!IsKingInCheckOnBoard(sim, isWhite))
                legal.Add((tc, tr));
        }
        return legal;
    }

    /// <summary>Pseudo-legal lepesek – sakk-szures nelkul, NEM rekurziv.</summary>
    private static List<(int, int)> GetPseudoMoves(ChessPieceData[,] b, int col, int row)
    {
        var moves = new List<(int, int)>();
        var piece = b[col, row];
        if (piece == null) return moves;
        bool isWhite = piece.isWhite;

        switch (piece.type)
        {
            case PieceType.Gyalog:
                PawnMoves(b, col, row, isWhite, moves); break;
            case PieceType.Gyaraly:
                PawnMoves(b, col, row, isWhite, moves);
                KingMoves(b, col, row, isWhite, moves); break;
            case PieceType.Futo:
                DiagMoves(b, col, row, isWhite, moves); break;
            case PieceType.Furaly:
                DiagMoves(b, col, row, isWhite, moves);
                KingMoves(b, col, row, isWhite, moves); break;
            case PieceType.Huszar:
                KnightMoves(b, col, row, isWhite, moves); break;
            case PieceType.Fuszar:
                KnightMoves(b, col, row, isWhite, moves);
                DiagMoves(b, col, row, isWhite, moves); break;
            case PieceType.Bastya:
                StraightMoves(b, col, row, isWhite, moves); break;
            case PieceType.Hustya:
                StraightMoves(b, col, row, isWhite, moves);
                KnightMoves(b, col, row, isWhite, moves); break;
            case PieceType.Vezer:
                StraightMoves(b, col, row, isWhite, moves);
                DiagMoves(b, col, row, isWhite, moves); break;
            case PieceType.Huzer:
                StraightMoves(b, col, row, isWhite, moves);
                DiagMoves(b, col, row, isWhite, moves);
                KnightMoves(b, col, row, isWhite, moves); break;
            case PieceType.Kiraly:
                KingMoves(b, col, row, isWhite, moves); break;
        }
        return moves;
    }

    private static bool IsKingInCheckOnBoard(ChessPieceData[,] b, bool isWhiteKing)
    {
        int kc = -1, kr = -1;
        for (int c = 0; c < 8; c++)
            for (int r = 0; r < 8; r++)
            {
                var p = b[c, r];
                if (p != null && p.type == PieceType.Kiraly && p.isWhite == isWhiteKing)
                { kc = c; kr = r; }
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

    private bool IsKingInCheck(bool isWhiteKing) => IsKingInCheckOnBoard(_board, isWhiteKing);

    /// <summary>Immutable tablamasolat a keresohöz (AI SimulateMove).</summary>
    private static ChessPieceData[,] SimulateMove(ChessPieceData[,] b, int fc, int fr, int tc, int tr)
    {
        var nb = new ChessPieceData[8, 8];
        for (int c = 0; c < 8; c++)
            for (int r = 0; r < 8; r++)
                nb[c, r] = b[c, r]?.Clone();
        var piece = nb[fc, fr];
        if (piece == null) return nb;
        piece.col = tc;
        piece.row = tr;
        nb[tc, tr] = piece;
        nb[fc, fr] = null;
        return nb;
    }

    // ── Figura-lepes generaltorok ──────────────────────────────────────────

    private static bool InBounds(int c, int r) => c >= 0 && c < 8 && r >= 0 && r < 8;

    private static void TryAdd(List<(int,int)> m, int c, int r)
    {
        if (!m.Contains((c, r))) m.Add((c, r));
    }

    private static bool CanLand(ChessPieceData[,] b, int col, int row, bool isWhite)
    {
        if (!InBounds(col, row)) return false;
        var p = b[col, row];
        return p == null || p.isWhite != isWhite;
    }

    private static void PawnMoves(ChessPieceData[,] b, int col, int row, bool isWhite, List<(int,int)> m)
    {
        int dir = isWhite ? 1 : -1;
        int nr = row + dir;
        if (!InBounds(col, nr)) return;

        if (b[col, nr] == null)
        {
            TryAdd(m, col, nr);
            bool startRow = isWhite ? row == 1 : row == 6;
            int nr2 = row + 2 * dir;
            if (startRow && InBounds(col, nr2) && b[col, nr2] == null)
                TryAdd(m, col, nr2);
        }
        foreach (int dc in new[] { -1, 1 })
        {
            int nc = col + dc;
            if (!InBounds(nc, nr)) continue;
            var t = b[nc, nr];
            if (t != null && t.isWhite != isWhite)
                TryAdd(m, nc, nr);
        }
    }

    private static void KingMoves(ChessPieceData[,] b, int col, int row, bool isWhite, List<(int,int)> m)
    {
        int[] dx = { -1,0,1,-1,1,-1,0,1 };
        int[] dy = { -1,-1,-1,0,0,1,1,1 };
        for (int i = 0; i < 8; i++)
        {
            int nc = col+dx[i], nr = row+dy[i];
            if (CanLand(b, nc, nr, isWhite)) TryAdd(m, nc, nr);
        }
    }

    private static void KnightMoves(ChessPieceData[,] b, int col, int row, bool isWhite, List<(int,int)> m)
    {
        int[] dc = { 1,2,2,1,-1,-2,-2,-1 };
        int[] dr = { 2,1,-1,-2,-2,-1,1,2 };
        for (int i = 0; i < 8; i++)
        {
            int nc = col+dc[i], nr = row+dr[i];
            if (CanLand(b, nc, nr, isWhite)) TryAdd(m, nc, nr);
        }
    }

    private static void DiagMoves(ChessPieceData[,] b, int col, int row, bool isWhite, List<(int,int)> m)
        => RayMoves(b, col, row, isWhite, m, new[]{1,1,-1,-1}, new[]{1,-1,1,-1});

    private static void StraightMoves(ChessPieceData[,] b, int col, int row, bool isWhite, List<(int,int)> m)
        => RayMoves(b, col, row, isWhite, m, new[]{0,0,1,-1}, new[]{1,-1,0,0});

    private static void RayMoves(ChessPieceData[,] b, int col, int row, bool isWhite,
        List<(int,int)> m, int[] dc, int[] dr)
    {
        for (int d = 0; d < dc.Length; d++)
        {
            int nc = col+dc[d], nr = row+dr[d];
            while (InBounds(nc, nr))
            {
                var t = b[nc, nr];
                if (t == null)
                {
                    TryAdd(m, nc, nr);
                }
                else
                {
                    if (t.isWhite != isWhite) TryAdd(m, nc, nr);
                    break;
                }
                nc += dc[d]; nr += dr[d];
            }
        }
    }

    // ── Jatek vege ellenorzes ────────────────────────────────────────────

    private void CheckGameEndConditions()
    {
        // Haromszoros ismetles: Zobrist hash alapjan, string allokacio nelkul
        if (_positionHashCounts.TryGetValue(_zobristHash, out int repeatCount) && repeatCount >= 3)
        {
            _panelController?.NotifyDrawByRepetition();
            return;
        }

        bool nextIsWhite = !_isWhiteTurn;
        bool hasAnyMove = false;

        for (int c = 0; c < 8 && !hasAnyMove; c++)
            for (int r = 0; r < 8 && !hasAnyMove; r++)
            {
                var p = _board[c, r];
                if (p == null || p.isWhite != nextIsWhite) continue;
                if (GetValidMoves(c, r).Count > 0) hasAnyMove = true;
            }

        if (!hasAnyMove)
        {
            bool inCheck = IsKingInCheck(nextIsWhite);
            if (inCheck) _panelController?.NotifyCheckmate(whiteWon: !nextIsWhite);
            else         _panelController?.NotifyStalemate();
        }
        else if (IsKingInCheck(nextIsWhite))
        {
            HighlightKing(nextIsWhite);
        }
    }

    private void HighlightKing(bool isWhiteKing)
    {
        for (int c = 0; c < 8; c++)
            for (int r = 0; r < 8; r++)
            {
                var p = _board[c, r];
                if (p != null && p.type == PieceType.Kiraly && p.isWhite == isWhiteKing)
                {
                    HighlightSquare(c, r, inCheckColor);
                    return;
                }
            }
    }

    // ── Pozicio rogzites (haromszoros ismetles) ───────────────────────────

    private void RecordPosition()
    {
        if (_positionHashCounts.ContainsKey(_zobristHash))
            _positionHashCounts[_zobristHash]++;
        else
            _positionHashCounts[_zobristHash] = 1;
    }

    // ── Jeloles ─────────────────────────────────────────────────────────

    private static string BuildNotation(PieceType type, int fromCol, int fromRow, int toCol, int toRow)
    {
        string col  = ((char)('a' + toCol)).ToString();
        string row  = (toRow + 1).ToString();
        string pre  = (type == PieceType.Gyalog || type == PieceType.Gyaraly) ? "" : PiecePrefix(type);
        return $"{pre}{col}{row}";
    }

    private static string PiecePrefix(PieceType t) => t switch
    {
        PieceType.Kiraly  => "K",  PieceType.Vezer  => "V",  PieceType.Huzer  => "Hz",
        PieceType.Bastya  => "B",  PieceType.Hustya => "Hy", PieceType.Huszar => "H",
        PieceType.Fuszar  => "Fsz",PieceType.Futo   => "F",  PieceType.Furaly => "Fr",
        _ => ""
    };

    // ── Lepes animacio ─────────────────────────────────────────────────

    private void StartMoveAnimation(int fromCol, int fromRow, int toCol, int toRow,
        PieceType type, bool isWhite)
    {
        if (_moveAnimCoroutine != null)
        {
            StopCoroutine(_moveAnimCoroutine);
            SetPieceSprite(_animToCol, _animToRow, _animType, _animIsWhite);
            FinishMoveAnimation();
        }

        _animToCol = toCol;
        _animToRow = toRow;
        _animType = type;
        _animIsWhite = isWhite;

        ClearPieceSprite(fromCol, fromRow);
        _moveAnimCoroutine = StartCoroutine(AnimatePieceMove(fromCol, fromRow, toCol, toRow, type, isWhite));
    }

    private void FinishMoveAnimation()
    {
        if (_moveAnimGO != null)
        {
            Destroy(_moveAnimGO);
            _moveAnimGO = null;
        }
        _moveAnimCoroutine = null;
        _animating = false;
    }

    private IEnumerator AnimatePieceMove(int fromCol, int fromRow, int toCol, int toRow,
        PieceType type, bool isWhite)
    {
        _animating = true;

        _moveAnimGO = new GameObject("AnimPiece", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        _moveAnimGO.transform.SetParent(transform, false);
        _moveAnimGO.transform.SetAsLastSibling();

        var tempRT = _moveAnimGO.GetComponent<RectTransform>();
        var tempImg = _moveAnimGO.GetComponent<Image>();

        Sprite sp = PieceSprites.Get(type, isWhite ? PieceSprites.Variant.Vilagos : PieceSprites.Variant.Sotet);
        if (sp == null)
        {
            string prefix = isWhite ? "Vilagos" : "Sotet";
            sp = Resources.Load<Sprite>($"Figurak/{prefix}{PieceTypeName(type)}");
        }
        tempImg.sprite = sp;
        tempImg.preserveAspect = true;
        tempImg.raycastTarget = false;
        tempImg.color = sp != null ? Color.white : Color.clear;

        float cs = 1f / 8f;
        Vector2 fromAnchorMin = new Vector2(fromCol * cs, fromRow * cs);
        Vector2 fromAnchorMax = new Vector2((fromCol + 1) * cs, (fromRow + 1) * cs);
        Vector2 toAnchorMin   = new Vector2(toCol * cs, toRow * cs);
        Vector2 toAnchorMax   = new Vector2((toCol + 1) * cs, (toRow + 1) * cs);

        tempRT.anchorMin = fromAnchorMin;
        tempRT.anchorMax = fromAnchorMax;
        tempRT.offsetMin = new Vector2(4, 4);
        tempRT.offsetMax = new Vector2(-4, -4);

        float elapsed = 0f;
        while (elapsed < MOVE_ANIM_DURATION)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0, 1, elapsed / MOVE_ANIM_DURATION);
            tempRT.anchorMin = Vector2.Lerp(fromAnchorMin, toAnchorMin, t);
            tempRT.anchorMax = Vector2.Lerp(fromAnchorMax, toAnchorMax, t);
            yield return null;
        }

        SetPieceSprite(toCol, toRow, type, isWhite);
        FinishMoveAnimation();
    }

    // ── UI segedek ───────────────────────────────────────────────────────

    private void HighlightSquare(int col, int row, Color c)
    {
        if (_squares[col, row] != null)
        {
            Color baseCol = _squares[col, row].baseColor;
            Color blended = Color.Lerp(baseCol, new Color(c.r, c.g, c.b, 1f), c.a);
            _squares[col, row].background.color = blended;
        }
    }

    private void RestoreSquareColor(int col, int row)
    {
        if (_squares[col, row] != null)
            _squares[col, row].background.color = _squares[col, row].baseColor;
    }

    private void ClearPieceSprite(int col, int row)
    {
        if (_squares[col, row] != null)
        {
            _squares[col, row].pieceImage.sprite = null;
            _squares[col, row].pieceImage.color  = Color.clear;
        }
    }
}
