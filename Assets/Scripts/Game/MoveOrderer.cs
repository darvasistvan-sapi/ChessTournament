using System.Collections.Generic;

/// <summary>
/// Lépésrendező (Move Ordering) az alfa-béta / PVS keresőhöz.
///
/// RENDEZÉSI PRIORITÁS (csökkenő):
///   1. Transzpozíciós tábla legjobb lépése (TT best move)
///   2. Ütések – MVV-LVA szerint (legértékesebb áldozat / legolcsóbb támadó)
///   3. Killer lépések (2 slot / mélység)
///   4. History heuristic (globális számláló: hányszor okozott vágást)
///   5. Többi lépés (0 pontszám)
///
/// HASZNÁLAT a keresőben:
///   var moves = MoveOrderer.Order(board, rawMoves, depth, ttBestMove,
///                                 _killers, _history);
///   // ... for each move in moves: PVS rekurzió
///   // vágás esetén:
///   MoveOrderer.UpdateOnCutoff(move, depth, _killers, _history);
/// </summary>
public static class MoveOrderer
{
    // ── Figuraérték-tábla MVV-LVA számításhoz ─────────────────────────────
    // Az értékek centigyalog-egységben (Gyalog = 100).
    // A hibrid figurák a Concept.md arányait követik.
    private static readonly int[] PieceValue = new int[]
    {
        20000, // Kiraly   – sosem üthető le normálisan, de magas érték kell a MVV-LVA-hoz
          100, // Gyalog
          200, // Gyaraly  (Gyalog + Király lépés)
          300, // Futo
          300, // Huszar
          400, // Furaly   (Futó + Király lépés)
          500, // Bastya
          600, // Fuszar   (Huszár + Futó)
          800, // Hustya   (Bástya + Huszár)
          900, // Vezer
         1400, // Huzer    (Vezér + Huszár)
    };

    // ── Lépés pontszámok ──────────────────────────────────────────────────
    private const int TT_BONUS      = 10_000_000;
    private const int CAPTURE_BASE  =  1_000_000;
    private const int KILLER_BONUS  =    900_000;
    // History értékek 0..800_000 közé esnek (növekményes)

    // ── Public API ────────────────────────────────────────────────────────

    /// <summary>
    /// Rendezi a nyers lépéslistát a rendezési prioritás szerint.
    /// Visszaad egy új listát csökkenő prioritás szerint.
    /// </summary>
    /// <param name="board">Aktuális táblaállás.</param>
    /// <param name="moves">GetPseudoMoves() vagy GetValidMoves() eredménye.</param>
    /// <param name="depth">Aktuális keresési mélység (killer indexeléshez).</param>
    /// <param name="ttBest">Transzpozíciós tábla legjobb lépése (Move.None ha nincs).</param>
    /// <param name="killers">Killer tömb [maxDepth, 2] – (fromCol,fromRow,toCol,toRow) int[4].</param>
    /// <param name="history">History tábla [2, 8, 8, 8, 8] – [szín, fc, fr, tc, tr].</param>
    public static List<Move> Order(
        ChessPieceData[,] board,
        List<(int fc, int fr, int tc, int tr)> moves,
        int depth,
        Move ttBest,
        Move[,] killers,
        int[,,,,] history)
    {
        var scored = new List<(Move move, int score)>(moves.Count);

        foreach (var (fc, fr, tc, tr) in moves)
        {
            var m = new Move(fc, fr, tc, tr);
            int score = ScoreMove(board, m, depth, ttBest, killers, history);
            scored.Add((m, score));
        }

        // Insertion sort – lépéslisták általában rövidek (< 60 elem), itt ez a leggyorsabb
        for (int i = 1; i < scored.Count; i++)
        {
            var cur = scored[i];
            int j = i - 1;
            while (j >= 0 && scored[j].score < cur.score)
            {
                scored[j + 1] = scored[j];
                j--;
            }
            scored[j + 1] = cur;
        }

        var result = new List<Move>(scored.Count);
        foreach (var (move, _) in scored)
            result.Add(move);
        return result;
    }

    /// <summary>
    /// Béta-vágás esetén frissíti a killer és history táblákat.
    /// Csak csendes (nem ütő) lépéseknél kell hívni.
    /// </summary>
    public static void UpdateOnCutoff(
        Move m,
        int depth,
        Move[,] killers,
        int[,,,,] history,
        bool isWhite)
    {
        // Killer frissítés: ha az új lépés nem ugyanaz mint a slot-0, shift
        if (!killers[depth, 0].Equals(m))
        {
            killers[depth, 1] = killers[depth, 0];
            killers[depth, 0] = m;
        }

        // History növelés: depth^2 súlyozás (mélyebb vágás = értékesebb info)
        int colorIdx = isWhite ? 0 : 1;
        history[colorIdx, m.FromCol, m.FromRow, m.ToCol, m.ToRow] += depth * depth;

        // Aging: ha túl nagy, felezés (megelőzi a túlcsordulást hosszú partiknál)
        if (history[colorIdx, m.FromCol, m.FromRow, m.ToCol, m.ToRow] > 800_000)
            AgeHistory(history);
    }

    /// <summary>Új parti / keresés indításakor hívd – törli a killer és history táblákat.</summary>
    public static void Reset(Move[,] killers, int[,,,,] history)
    {
        System.Array.Clear(killers,  0, killers.Length);
        System.Array.Clear(history, 0, history.Length);
    }

    // ── Belső segédek ─────────────────────────────────────────────────────

    private static int ScoreMove(
        ChessPieceData[,] board,
        Move m,
        int depth,
        Move ttBest,
        Move[,] killers,
        int[,,,,] history)
    {
        // 1. TT legjobb lépés
        if (!ttBest.IsNone && m.FromCol == ttBest.FromCol && m.FromRow == ttBest.FromRow
                           && m.ToCol   == ttBest.ToCol   && m.ToRow   == ttBest.ToRow)
            return TT_BONUS;

        var attacker = board[m.FromCol, m.FromRow];
        var victim   = board[m.ToCol,   m.ToRow];

        // 2. Ütések – MVV-LVA: max(victim) - min(attacker), eltolva CAPTURE_BASE fölé
        if (victim != null)
        {
            int victimVal   = Value(victim.type);
            int attackerVal = Value(attacker?.type ?? PieceType.Gyalog);
            return CAPTURE_BASE + victimVal - attackerVal / 100;
        }

        // 3. Killer lépések
        if (depth < killers.GetLength(0))
        {
            if (!killers[depth, 0].IsNone && killers[depth, 0].Equals(m)) return KILLER_BONUS;
            if (!killers[depth, 1].IsNone && killers[depth, 1].Equals(m)) return KILLER_BONUS - 1;
        }

        // 4. History heuristic
        int cidx = (attacker != null && attacker.isWhite) ? 0 : 1;
        return history[cidx, m.FromCol, m.FromRow, m.ToCol, m.ToRow];
    }

    private static int Value(PieceType t) =>
        ((int)t < PieceValue.Length) ? PieceValue[(int)t] : 100;

    private static void AgeHistory(int[,,,,] h)
    {
        for (int c = 0; c < 2; c++)
            for (int a = 0; a < 8; a++)
                for (int b = 0; b < 8; b++)
                    for (int x = 0; x < 8; x++)
                        for (int y = 0; y < 8; y++)
                            h[c, a, b, x, y] /= 2;
    }
}
