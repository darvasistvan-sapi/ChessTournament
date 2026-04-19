using System;

/// <summary>
/// Zobrist-hashing implementáció a sakktábla pozícióinak gyors azonosítására.
///
/// Helyettesíti a GameBoardUI.GetBoardKey() string-összefűzését:
///   - String allokáció helyett egyetlen ulong XOR-sorozat
///   - Lépéskor inkrementálisan frissíthető: hash ^= Remove(old) ^ Add(new)
///   - Ugyanaz a hash értéke azonos táblaállásokra garantált
///
/// Figuraindex-kiosztás:
///   PieceType (0-10) × szín (0=fehér, 1=fekete) = 22 slot / mező
///   Tábla: 8×8×22 = 1408 véletlenszám
///   Plusz 1 extra: fekete lép (side-to-move bit)
/// </summary>
public static class ZobristHash
{
    // [col, row, pieceSlot]  pieceSlot = (int)PieceType * 2 + (isWhite ? 0 : 1)
    private static readonly ulong[,,] _table = new ulong[8, 8, 22];
    private static readonly ulong _blackToMove;

    static ZobristHash()
    {
        // Determinisztikus seed → reprodukálható hash értékek minden indításnál
        var rng = new Random(0x5A4B3C2D);

        for (int c = 0; c < 8; c++)
            for (int r = 0; r < 8; r++)
                for (int s = 0; s < 22; s++)
                    _table[c, r, s] = NextUlong(rng);

        _blackToMove = NextUlong(rng);
    }

    // ── Public API ────────────────────────────────────────────────────────

    /// <summary>
    /// Egy figura slot-indexe a táblában.
    /// pieceSlot = type * 2 + (isWhite ? 0 : 1)
    /// </summary>
    public static int Slot(PieceType type, bool isWhite)
        => (int)type * 2 + (isWhite ? 0 : 1);

    /// <summary>
    /// Hash-érték egy (col, row, type, isWhite) figura-mező kombinációhoz.
    /// XOR-ral használható lépésnél: hash ^= PieceValue(...) a régi + új pozícióra.
    /// </summary>
    public static ulong PieceValue(int col, int row, PieceType type, bool isWhite)
        => _table[col, row, Slot(type, isWhite)];

    /// <summary>
    /// A "fekete lép" bitet XOR-ozza a hash-be / ki.
    /// Minden lépésváltáskor meg kell hívni: hash ^= SideToMoveValue.
    /// </summary>
    public static ulong SideToMoveValue => _blackToMove;

    /// <summary>
    /// Teljes tábla hash-ének kiszámítása nulláról (inicializáláshoz).
    /// Lépésenként inkrementálisan frissítsd PieceValue()-val, ne ezt hívd minden lépésnél!
    /// </summary>
    public static ulong Compute(ChessPieceData[,] board, bool isWhiteTurn)
    {
        ulong h = 0UL;

        for (int c = 0; c < 8; c++)
            for (int r = 0; r < 8; r++)
            {
                var p = board[c, r];
                if (p != null)
                    h ^= PieceValue(c, r, p.type, p.isWhite);
            }

        if (!isWhiteTurn)
            h ^= _blackToMove;

        return h;
    }

    // ── Segéd ─────────────────────────────────────────────────────────────

    private static ulong NextUlong(Random rng)
    {
        var buf = new byte[8];
        rng.NextBytes(buf);
        return BitConverter.ToUInt64(buf, 0);
    }
}
