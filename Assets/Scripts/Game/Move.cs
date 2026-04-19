/// <summary>
/// Egy sakklépést reprezentáló struktúra az AI keresőhöz.
///
/// A GameBoardUI tuple-alapú (int, int) lépéseit felváltja a keresőn belül,
/// hogy a move ordering, a transzpozíciós tábla és a PVS egységes típuson dolgozzon.
/// A UI felé visszafelé továbbra is (fromCol, fromRow, toCol, toRow) int-ek mennek.
/// </summary>
public struct Move
{
    public int FromCol;
    public int FromRow;
    public int ToCol;
    public int ToRow;

    public Move(int fc, int fr, int tc, int tr)
    {
        FromCol = fc;
        FromRow = fr;
        ToCol   = tc;
        ToRow   = tr;
    }

    /// <summary>Érvénytelen / null lépés jelzésére.</summary>
    public static readonly Move None = new Move(-1, -1, -1, -1);

    public bool IsNone => FromCol < 0;

    public override string ToString() =>
        $"{(char)('a' + FromCol)}{FromRow + 1}->{(char)('a' + ToCol)}{ToRow + 1}";
}
