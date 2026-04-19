/// <summary>
/// A játékban szereplő figurák típusai (Általános leírás alapján).
/// </summary>
public enum PieceType
{
    Kiraly,   // kezdeti figura, nem vásárolható
    Gyalog,   // 1 arany
    Gyaraly,  // 2 arany
    Futo,     // 3 arany
    Huszar,   // 3 arany
    Furaly,   // 4 arany
    Bastya,   // 5 arany
    Fuszar,   // 6 arany
    Hustya,   // 8 arany
    Vezer,    // 9 arany
    Huzer     // 14 arany
}

/// <summary>
/// Egy figura példánya az arénán: típus, megjelenített név, ár, táblapozíció.
/// </summary>
[System.Serializable]
public class ChessPieceData
{
    public PieceType type;
    public string displayName;
    public int price;
    public int col;     // 0-7
    public int row;     // 0-7  (0 = saját első sor)
    public bool isWhite; // szín – nem változik mozgás közben!

    public ChessPieceData(PieceType t, string name, int p)
    {
        type = t;
        displayName = name;
        price = p;
        col = -1;
        row = -1;
    }

    public ChessPieceData Clone()
        => new ChessPieceData(type, displayName, price) { col = col, row = row, isWhite = isWhite };

    /// <summary>Vásárolható figurák katalógusa (Király nem szerepel itt).</summary>
    public static readonly ChessPieceData[] Catalogue = new ChessPieceData[]
    {
        new ChessPieceData(PieceType.Gyalog,  "Gyalog",  1),
        new ChessPieceData(PieceType.Gyaraly, "Gyarály", 2),
        new ChessPieceData(PieceType.Futo,    "Futó",    3),
        new ChessPieceData(PieceType.Huszar,  "Huszár",  3),
        new ChessPieceData(PieceType.Furaly,  "Furály",  4),
        new ChessPieceData(PieceType.Bastya,  "Bástya",  5),
        new ChessPieceData(PieceType.Fuszar,  "Fuszár",  6),
        new ChessPieceData(PieceType.Hustya,  "Hustya",  8),
        new ChessPieceData(PieceType.Vezer,   "Vezér",   9),
        new ChessPieceData(PieceType.Huzer,   "Huzér",   14),
    };
}
