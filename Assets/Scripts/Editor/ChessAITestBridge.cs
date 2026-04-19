using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

/// <summary>
/// Tesztelesi segédosztaly a ChessAI logikajanak közvetlen meghivasara.
/// Editor-only: az Assembly-CSharp-Editor assembly-ben él, látja az
/// Assembly-CSharp összes típusát (ChessPieceData, Move, stb.).
/// </summary>
public class ChessAITestBridge
{
    private const int MAX_DEPTH     = 6;
    private const int INF           = 1_000_000;
    private const int MATE_SCORE    =   900_000;
    private const int TIME_LIMIT_MS =  10_000;

    private const int NMP_MIN_DEPTH  = 3;
    private const int NMP_REDUCTION  = 2;
    private const int LMR_MOVE_LIMIT = 4;
    private const int LMR_MIN_DEPTH  = 3;

    private TranspositionTable _tt      = new TranspositionTable(128);
    private Move[,]            _killers = new Move[MAX_DEPTH * 4 + 4, 2];
    private int[,,,,]          _history = new int[2, 8, 8, 8, 8];

    public Move FindBestMove(ChessPieceData[,] board, bool isWhite)
    {
        _tt = new TranspositionTable(128);
        MoveOrderer.Reset(_killers, _history);

        Move bestMove = Move.None;
        var startTime = DateTime.UtcNow;

        // Figurák összértékének meghatározása
        int totalValue = 0;
        for (int col = 0; col < 8; col++)
        {
            for (int row = 0; row < 8; row++)
            {
                var piece = board[col, row];
                if (piece != null)
                {
                    totalValue += GetPieceValue(piece.type);
                }
            }
        }

        // Mélység meghatározása összérték alapján
        int maxDepth;
        if (totalValue < 15)
            maxDepth = MAX_DEPTH * 4;      // < 15 pont: 24 mélység
        else if (totalValue < 30)
            maxDepth = MAX_DEPTH * 3;      // < 30 pont: 18 mélység
        else if (totalValue < 60)
            maxDepth = MAX_DEPTH * 2;      // < 60 pont: 12 mélység
        else
            maxDepth = MAX_DEPTH;          // >= 60 pont: 6 mélység

        int reachedDepth = 0;
        for (int depth = 1; depth <= maxDepth; depth++)
        {
            if ((DateTime.UtcNow - startTime).TotalMilliseconds > TIME_LIMIT_MS) break;
            Move candidate = Move.None;
            PVSRoot(board, depth, isWhite, out candidate);
            if (!candidate.IsNone) bestMove = candidate;
            reachedDepth = depth;
        }
        
        UnityEngine.Debug.Log($"[AI] Reached depth: {reachedDepth}/{maxDepth}, Material: {totalValue}");
        return bestMove;
    }

    private int GetPieceValue(PieceType type)
    {
        switch (type)
        {
            case PieceType.Gyalog:   return 1;
            case PieceType.Huszar:   return 3;
            case PieceType.Futo:     return 3;
            case PieceType.Bastya:   return 5;
            case PieceType.Vezer:    return 9;
            case PieceType.Kiraly:   return 0;
            // Különleges figurák
            case PieceType.Gyaraly:  return 1;  // Gyalog + Király mozgás
            case PieceType.Furaly:   return 3;  // Futó + Király mozgás
            case PieceType.Fuszar:   return 6;  // Futó + Huszár mozgás
            case PieceType.Hustya:   return 8;  // Bástya + Huszár mozgás
            case PieceType.Huzer:    return 12; // Vezér + Huszár mozgás
            default: return 0;
        }
    }

    public List<Move> GetPrincipalVariation(ChessPieceData[,] board, bool isWhite, int maxMoves = 20)
    {
        var pv = new List<Move>();
        var currentBoard = board;
        bool currentIsWhite = isWhite;
        var seenPositions = new HashSet<ulong>();

        for (int i = 0; i < maxMoves; i++)
        {
            ulong hash = ZobristHash.Compute(currentBoard, currentIsWhite);
            
            // Ciklus elkerülése
            if (seenPositions.Contains(hash)) break;
            seenPositions.Add(hash);

            // TT-ből legjobb lépés lekérése
            var bestMove = GetTTBestMove(hash);
            if (bestMove.IsNone) break;

            // Lépés ellenőrzése
            var piece = currentBoard[bestMove.FromCol, bestMove.FromRow];
            if (piece == null || piece.isWhite != currentIsWhite) break;

            pv.Add(bestMove);
            currentBoard = SimulateMove(currentBoard, bestMove);
            currentIsWhite = !currentIsWhite;
        }

        return pv;
    }

    private int PVSRoot(ChessPieceData[,] board, int depth, bool isWhite, out Move bestMove)
    {
        bestMove = Move.None;
        int alpha = -INF, beta = INF, best = -INF;
        ulong hash  = ZobristHash.Compute(board, isWhite);
        Move ttBest = GetTTBestMove(hash);
        var rawMoves = GetAllMovesForSide(board, isWhite);
        if (rawMoves.Count == 0) return 0;
        var moves = MoveOrderer.Order(board, rawMoves, 0, ttBest, _killers, _history);
        for (int i = 0; i < moves.Count; i++)
        {
            var m = moves[i]; var child = SimulateMove(board, m); int score;
            if (i == 0) score = -PVS(child, depth-1, -beta, -alpha, !isWhite, false);
            else
            {
                score = -PVS(child, depth-1, -alpha-1, -alpha, !isWhite, false);
                if (score > alpha && score < beta) score = -PVS(child, depth-1, -beta, -alpha, !isWhite, false);
            }
            if (score > best) { best = score; bestMove = m; }
            if (score > alpha) alpha = score;
            if (alpha >= beta) break;
        }
        var flag = best <= -INF+1 ? TranspositionTable.EntryFlag.UpperBound
                 : best >= beta   ? TranspositionTable.EntryFlag.LowerBound
                                  : TranspositionTable.EntryFlag.Exact;
        _tt.Store(hash, depth, best, flag, bestMove.FromCol, bestMove.FromRow, bestMove.ToCol, bestMove.ToRow);
        return best;
    }

    private int PVS(ChessPieceData[,] board, int depth, int alpha, int beta, bool isWhite, bool nullMoveAllowed)
    {
        ulong hash = ZobristHash.Compute(board, isWhite);
        var ttEntry = _tt.Probe(hash);
        if (ttEntry.HasValue && ttEntry.Value.Depth >= depth)
        {
            var e = ttEntry.Value;
            if (e.Flag == TranspositionTable.EntryFlag.Exact)      return e.Score;
            if (e.Flag == TranspositionTable.EntryFlag.LowerBound) alpha = Math.Max(alpha, e.Score);
            if (e.Flag == TranspositionTable.EntryFlag.UpperBound) beta  = Math.Min(beta,  e.Score);
            if (alpha >= beta) return e.Score;
        }
        if (depth == 0) { int ev = Evaluate(board, isWhite); _tt.Store(hash, 0, ev, TranspositionTable.EntryFlag.Exact); return ev; }
        bool inCheck = IsKingInCheck(board, isWhite);
        if (nullMoveAllowed && depth >= NMP_MIN_DEPTH && !inCheck && CountNonKingPieces(board, isWhite) >= 2)
        {
            int ns = -PVS(board, depth-1-NMP_REDUCTION, -beta, -beta+1, !isWhite, false);
            if (ns >= beta) { _tt.Store(hash, depth, beta, TranspositionTable.EntryFlag.LowerBound); return beta; }
        }
        Move ttBest  = GetTTBestMove(hash);
        var rawMoves = GetAllMovesForSide(board, isWhite);
        if (rawMoves.Count == 0) return inCheck ? -(MATE_SCORE-(MAX_DEPTH-depth)) : 0;
        var moves = MoveOrderer.Order(board, rawMoves, depth, ttBest, _killers, _history);
        int bestScore = -INF; Move bestMove = Move.None; var origAlpha = alpha;
        for (int i = 0; i < moves.Count; i++)
        {
            var m = moves[i];
            bool isCap  = board[m.ToCol, m.ToRow] != null;
            bool isProm = IsPromotionMove(board, m);
            var child   = SimulateMove(board, m);
            bool gCheck = IsKingInCheck(child, !isWhite);
            int score;
            if (i == 0) score = -PVS(child, depth-1, -beta, -alpha, !isWhite, true);
            else
            {
                bool lmr = i >= LMR_MOVE_LIMIT && depth >= LMR_MIN_DEPTH && !isCap && !isProm && !gCheck && !inCheck;
                int sd = lmr ? depth-2 : depth-1;
                score = -PVS(child, sd, -alpha-1, -alpha, !isWhite, true);
                if (lmr && score > alpha) score = -PVS(child, depth-1, -alpha-1, -alpha, !isWhite, true);
                if (score > alpha && score < beta) score = -PVS(child, depth-1, -beta, -alpha, !isWhite, true);
            }
            if (score > bestScore) { bestScore = score; bestMove = m; }
            if (score > alpha) alpha = score;
            if (alpha >= beta) { if (!isCap) MoveOrderer.UpdateOnCutoff(m, depth, _killers, _history, isWhite); break; }
        }
        var sf = bestScore <= origAlpha ? TranspositionTable.EntryFlag.UpperBound
               : bestScore >= beta      ? TranspositionTable.EntryFlag.LowerBound
                                        : TranspositionTable.EntryFlag.Exact;
        _tt.Store(hash, depth, bestScore, sf, bestMove.FromCol, bestMove.FromRow, bestMove.ToCol, bestMove.ToRow);
        return bestScore;
    }

    private static int Evaluate(ChessPieceData[,] b, bool isWhite)
    {
        int s = 0;
        int totalMaterial = 0;
        for (int c=0;c<8;c++) for (int r=0;r<8;r++) { var p=b[c,r]; if(p==null) continue; totalMaterial+=MatV(p.type); int v=MatV(p.type)+PosB(p.type,c,r,p.isWhite); s+=p.isWhite==isWhite?v:-v; }
        // Végjáték bónusz: gyalog előrehaladás + király támogatás
        if (totalMaterial < 42000) // kb. 2 király + kevés anyag
        {
            s += EndgameBonus(b, isWhite, totalMaterial);
        }
        return s;
    }

    private static int EndgameBonus(ChessPieceData[,] b, bool isWhite, int totalMaterial)
    {
        int bonus = 0;

        for (int c = 0; c < 8; c++)
            for (int r = 0; r < 8; r++)
            {
                var p = b[c, r];
                if (p == null) continue;
                if (p.type != PieceType.Gyalog && p.type != PieceType.Gyaraly) continue;

                int advance = p.isWhite ? r : (7 - r);
                int sign = (p.isWhite == isWhite) ? 1 : -1;

                // Erős progresszív bónusz: minél előrébb van a gyalog, annál több
                bonus += sign * advance * advance * 10;
            }

        return bonus;
    }
    private static int MatV(PieceType t) => t switch { PieceType.Kiraly=>20000, PieceType.Gyalog=>100, PieceType.Gyaraly=>220, PieceType.Futo=>330, PieceType.Huszar=>320, PieceType.Furaly=>390, PieceType.Bastya=>500, PieceType.Fuszar=>640, PieceType.Hustya=>820, PieceType.Vezer=>900, PieceType.Huzer=>1400, _=>100 };
    private static int PosB(PieceType t,int c,int r,bool w) { if(t==PieceType.Gyalog||t==PieceType.Gyaraly) return (w?r:7-r)*5; if(t==PieceType.Kiraly) return (Math.Abs(c-3)+Math.Abs(r-3))*3; return (6-Math.Abs(c-3)-Math.Abs(r-3))*3; }
    private static int CountNonKingPieces(ChessPieceData[,] b,bool w) { int n=0; for(int c=0;c<8;c++) for(int r=0;r<8;r++){var p=b[c,r];if(p!=null&&p.isWhite==w&&p.type!=PieceType.Kiraly)n++;} return n; }
    private static bool IsPromotionMove(ChessPieceData[,] b,Move m){var p=b[m.FromCol,m.FromRow];if(p==null)return false;if(p.type!=PieceType.Gyalog&&p.type!=PieceType.Gyaraly)return false;return p.isWhite?m.ToRow==7:m.ToRow==0;}
    private static List<(int,int,int,int)> GetAllMovesForSide(ChessPieceData[,] b,bool w){var r=new List<(int,int,int,int)>();for(int c=0;c<8;c++)for(int ro=0;ro<8;ro++){var p=b[c,ro];if(p==null||p.isWhite!=w)continue;foreach(var(tc,tr)in GetPseudoMoves(b,c,ro)){var s=SimulateMove(b,new Move(c,ro,tc,tr));if(!IsKingInCheck(s,w))r.Add((c,ro,tc,tr));}}return r;}
    public static ChessPieceData[,] SimulateMove(ChessPieceData[,] b,Move m){var nb=new ChessPieceData[8,8];for(int c=0;c<8;c++)for(int r=0;r<8;r++)nb[c,r]=b[c,r]?.Clone();var p=nb[m.FromCol,m.FromRow];if(p==null)return nb;p.col=m.ToCol;p.row=m.ToRow;nb[m.ToCol,m.ToRow]=p;nb[m.FromCol,m.FromRow]=null;if((p.type==PieceType.Gyalog||p.type==PieceType.Gyaraly)&&(p.isWhite?m.ToRow==7:m.ToRow==0))p.type=PieceType.Vezer;return nb;}
    private static List<(int,int)> GetPseudoMoves(ChessPieceData[,] b,int col,int row){var m=new List<(int,int)>();var p=b[col,row];if(p==null)return m;bool w=p.isWhite;switch(p.type){case PieceType.Gyalog:Pw(b,col,row,w,m);break;case PieceType.Gyaraly:Pw(b,col,row,w,m);Kw(b,col,row,w,m);break;case PieceType.Futo:Dg(b,col,row,w,m);break;case PieceType.Furaly:Dg(b,col,row,w,m);Kw(b,col,row,w,m);break;case PieceType.Huszar:Kn(b,col,row,w,m);break;case PieceType.Fuszar:Kn(b,col,row,w,m);Dg(b,col,row,w,m);break;case PieceType.Bastya:St(b,col,row,w,m);break;case PieceType.Hustya:St(b,col,row,w,m);Kn(b,col,row,w,m);break;case PieceType.Vezer:St(b,col,row,w,m);Dg(b,col,row,w,m);break;case PieceType.Huzer:St(b,col,row,w,m);Dg(b,col,row,w,m);Kn(b,col,row,w,m);break;case PieceType.Kiraly:Kw(b,col,row,w,m);break;}return m;}
    private static bool IsKingInCheck(ChessPieceData[,] b,bool wk){int kc=-1,kr=-1;for(int c=0;c<8;c++)for(int r=0;r<8;r++){var p=b[c,r];if(p!=null&&p.type==PieceType.Kiraly&&p.isWhite==wk){kc=c;kr=r;break;}}if(kc<0)return false;for(int c=0;c<8;c++)for(int r=0;r<8;r++){var p=b[c,r];if(p==null||p.isWhite==wk)continue;foreach(var mv in GetPseudoMoves(b,c,r))if(mv.Item1==kc&&mv.Item2==kr)return true;}return false;}
    private Move GetTTBestMove(ulong hash){var e=_tt.Probe(hash);if(!e.HasValue)return Move.None;return new Move(e.Value.BestFromCol,e.Value.BestFromRow,e.Value.BestToCol,e.Value.BestToRow);}
    private static bool IB(int c,int r)=>c>=0&&c<8&&r>=0&&r<8;
    private static void TA(List<(int,int)> m,int c,int r){if(!m.Contains((c,r)))m.Add((c,r));}
    private static bool CL(ChessPieceData[,] b,int c,int r,bool w){if(!IB(c,r))return false;var p=b[c,r];return p==null||p.isWhite!=w;}
    private static void Pw(ChessPieceData[,] b,int col,int row,bool w,List<(int,int)> m){int d=w?1:-1,nr=row+d;if(!IB(col,nr))return;if(b[col,nr]==null){TA(m,col,nr);bool s=w?row==1:row==6;int n2=row+2*d;if(s&&IB(col,n2)&&b[col,n2]==null)TA(m,col,n2);}foreach(int dc in new[]{-1,1}){int nc=col+dc;if(!IB(nc,nr))continue;var t=b[nc,nr];if(t!=null&&t.isWhite!=w)TA(m,nc,nr);}}
    private static void Kw(ChessPieceData[,] b,int col,int row,bool w,List<(int,int)> m){int[] dx={-1,0,1,-1,1,-1,0,1},dy={-1,-1,-1,0,0,1,1,1};for(int i=0;i<8;i++){int nc=col+dx[i],nr=row+dy[i];if(CL(b,nc,nr,w))TA(m,nc,nr);}}
    private static void Kn(ChessPieceData[,] b,int col,int row,bool w,List<(int,int)> m){int[] dc={1,2,2,1,-1,-2,-2,-1},dr={2,1,-1,-2,-2,-1,1,2};for(int i=0;i<8;i++){int nc=col+dc[i],nr=row+dr[i];if(CL(b,nc,nr,w))TA(m,nc,nr);}}
    private static void Dg(ChessPieceData[,] b,int col,int row,bool w,List<(int,int)> m)=>Ry(b,col,row,w,m,new[]{1,1,-1,-1},new[]{1,-1,1,-1});
    private static void St(ChessPieceData[,] b,int col,int row,bool w,List<(int,int)> m)=>Ry(b,col,row,w,m,new[]{0,0,1,-1},new[]{1,-1,0,0});
    private static void Ry(ChessPieceData[,] b,int col,int row,bool w,List<(int,int)> m,int[] dc,int[] dr){for(int d=0;d<dc.Length;d++){int nc=col+dc[d],nr=row+dr[d];while(IB(nc,nr)){var t=b[nc,nr];if(t==null)TA(m,nc,nr);else{if(t.isWhite!=w)TA(m,nc,nr);break;}nc+=dc[d];nr+=dr[d];}}}
}
