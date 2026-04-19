using System.Collections.Generic;

/// <summary>
/// Transzpozíciós tábla a keresési fa ismétlődő pozícióinak cache-eléséhez.
///
/// Minden bejegyzés tárolja:
///   - Score  : az adott pozíció kiszámított értéke
///   - Depth  : milyen mélységű keresés adta ezt az értéket
///   - Flag   : Exact / LowerBound / UpperBound (alfa-béta ablak típusa)
///   - BestMove: a legjobb lépés (move ordering segítségéhez)
///
/// Felhasználás a keresőben:
///   1. Keresés elején: var entry = TT.Probe(hash) → ha hit és elég mély, return entry.Score
///   2. Keresés végén:  TT.Store(hash, depth, score, flag, bestMove)
///
/// A háromszoros ismétlés detekciójához (GameBoardUI._positionCounts) szintén
/// ezt a hash-t kell használni a string kulcs helyett.
/// </summary>
public class TranspositionTable
{
    // ── Bejegyzés típus ───────────────────────────────────────────────────

    public enum EntryFlag : byte
    {
        Exact      = 0,  // pontos érték (alfa < score < béta)
        LowerBound = 1,  // béta-vágás: a valódi érték >= score
        UpperBound = 2   // alfa nem javult: a valódi érték <= score
    }

    public struct Entry
    {
        public ulong    Hash;
        public int      Score;
        public int      Depth;
        public EntryFlag Flag;
        // BestMove mezők (move ordering 2. lépésben kellenek majd)
        public int      BestFromCol;
        public int      BestFromRow;
        public int      BestToCol;
        public int      BestToRow;
    }

    // ── Belső tábla ───────────────────────────────────────────────────────

    private readonly Entry[] _entries;
    private readonly int     _size;

    /// <param name="sizeMb">Tábla mérete megabájtban (ajánlott: 16-64 MB)</param>
    public TranspositionTable(int sizeMb = 32)
    {
        // Entry mérete ~28 byte; a tömb mérete 2^n a gyors modulo helyett
        int count = (sizeMb * 1024 * 1024) / 28;
        // Kerekítés a legközelebbi 2-hatvány alá (gyors index-számításhoz)
        _size = 1;
        while (_size * 2 <= count) _size *= 2;
        _entries = new Entry[_size];
    }

    // ── Alap műveletek ────────────────────────────────────────────────────

    /// <summary>
    /// Pozíció keresése a táblában.
    /// Visszaad egy bejegyzést ha létezik és a hash egyezik, különben null.
    /// </summary>
    public Entry? Probe(ulong hash)
    {
        int idx = Index(hash);
        var e = _entries[idx];
        if (e.Hash == hash && e.Depth > 0)
            return e;
        return null;
    }

    /// <summary>
    /// Pozíció eltárolása. Always-replace stratégia: mindig felülírja a régi bejegyzést.
    /// Komolyabb motorban depth-preferred / two-tier stratégiát alkalmaznak,
    /// de always-replace elegendő erre a projektre.
    /// </summary>
    public void Store(ulong hash, int depth, int score, EntryFlag flag,
                      int fromCol = -1, int fromRow = -1, int toCol = -1, int toRow = -1)
    {
        int idx = Index(hash);
        _entries[idx] = new Entry
        {
            Hash        = hash,
            Score       = score,
            Depth       = depth,
            Flag        = flag,
            BestFromCol = fromCol,
            BestFromRow = fromRow,
            BestToCol   = toCol,
            BestToRow   = toRow,
        };
    }

    /// <summary>Tábla törlése (új parti indításakor érdemes hívni).</summary>
    public void Clear()
    {
        System.Array.Clear(_entries, 0, _entries.Length);
    }

    // ── Segéd ─────────────────────────────────────────────────────────────

    private int Index(ulong hash) => (int)(hash & (ulong)(_size - 1));
}
