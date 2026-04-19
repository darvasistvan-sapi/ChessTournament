using NUnit.Framework;

[TestFixture]
public class ChessAITests
{
    private struct ChessAITestCase
    {
        public string Description;
        public bool   WhiteToMove;
        public int    ExpectedFromCol, ExpectedFromRow;
        public int    ExpectedToCol,   ExpectedToRow;
    }

    private static ChessPieceData[,] EmptyBoard() => new ChessPieceData[8, 8];

    private static void Place(ChessPieceData[,] b, PieceType t, bool isWhite, int col, int row)
        => b[col, row] = new ChessPieceData(t, t.ToString(), 0) { isWhite = isWhite, col = col, row = row };

    private static string MoveToNotation(int fromCol, int fromRow, int toCol, int toRow)
    {
        char[] files = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h' };
        return $"{files[fromCol]}{fromRow+1}{files[toCol]}{toRow+1}";
    }

    private static string PieceTypeToSymbol(PieceType type)
    {
        switch (type)
        {
            case PieceType.Kiraly:   return "K";
            case PieceType.Vezer:    return "Q";
            case PieceType.Bastya:   return "R";
            case PieceType.Futo:     return "B";
            case PieceType.Huszar:   return "N";
            case PieceType.Gyalog:   return "P";
            case PieceType.Gyaraly:  return "GP";
            case PieceType.Furaly:   return "FK";
            case PieceType.Fuszar:   return "FH";
            case PieceType.Hustya:   return "BH";
            case PieceType.Huzer:    return "VH";
            default: return "?";
        }
    }

    private static string MoveToNotationWithPiece(ChessPieceData[,] board, int fromCol, int fromRow, int toCol, int toRow)
    {
        var piece = board[fromCol, fromRow];
        string pieceSymbol = piece != null ? PieceTypeToSymbol(piece.type) : "?";
        char[] files = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h' };
        return $"{pieceSymbol}{files[fromCol]}{fromRow+1}{files[toCol]}{toRow+1}";
    }

    private static void RunTest(ChessAITestCase tc, ChessPieceData[,] board)
    {
        var bridge = new ChessAITestBridge();
        Move result = bridge.FindBestMove(board, tc.WhiteToMove);
        Assert.IsFalse(result.IsNone, $"[{tc.Description}] Az AI nem talalt lepest.");
        
        bool moveMatches = result.FromCol == tc.ExpectedFromCol && 
                          result.FromRow == tc.ExpectedFromRow &&
                          result.ToCol == tc.ExpectedToCol && 
                          result.ToRow == tc.ExpectedToRow;
        
        if (!moveMatches)
        {
            string expected = MoveToNotation(tc.ExpectedFromCol, tc.ExpectedFromRow, tc.ExpectedToCol, tc.ExpectedToRow);
            string actual = MoveToNotation(result.FromCol, result.FromRow, result.ToCol, result.ToRow);
            
            // Principal Variation lekérése és kiírása figurákkal
            var pv = bridge.GetPrincipalVariation(board, tc.WhiteToMove);
            string pvString = "";
            var currentBoard = board;
            for (int i = 0; i < pv.Count; i++)
            {
                if (i > 0) pvString += " ";
                pvString += MoveToNotationWithPiece(currentBoard, pv[i].FromCol, pv[i].FromRow, pv[i].ToCol, pv[i].ToRow);
                // Szimuláljuk a lépést a következő iterációhoz
                currentBoard = ChessAITestBridge.SimulateMove(currentBoard, pv[i]);
            }
            
            Assert.Fail($"[{tc.Description}] Lepes elter!\n  Vart:   {expected} ({tc.ExpectedFromCol},{tc.ExpectedFromRow})->({tc.ExpectedToCol},{tc.ExpectedToRow})\n  Kapott: {actual} ({result.FromCol},{result.FromRow})->({result.ToCol},{result.ToRow})\n  PV:     {pvString}");
        }
    }

    [Test] public void T01_VezerUtiVezert_d1d8()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  3, 0); // d1
        Place(b, PieceType.Kiraly, false, 5, 7); // f8
        Place(b, PieceType.Vezer,  false, 3, 7); // d8 vedetlen
        RunTest(new ChessAITestCase { Description="T01", WhiteToMove=true,
            ExpectedFromCol=3, ExpectedFromRow=0, ExpectedToCol=3, ExpectedToRow=7 }, b);
    }

    [Test] public void T02_BastyaUtiVezert_h1h7()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Bastya, true,  7, 0); // h1
        Place(b, PieceType.Kiraly, false, 5, 7); // f8
        Place(b, PieceType.Vezer,  false, 7, 6); // h7 vedetlen
        RunTest(new ChessAITestCase { Description="T02", WhiteToMove=true,
            ExpectedFromCol=7, ExpectedFromRow=0, ExpectedToCol=7, ExpectedToRow=6 }, b);
    }

    [Test] public void T03_HuszarUtiVezert_f3e5()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Huszar, true,  5, 2); // f3
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Vezer,  false, 4, 4); // e5 vedetlen
        RunTest(new ChessAITestCase { Description="T03", WhiteToMove=true,
            ExpectedFromCol=5, ExpectedFromRow=2, ExpectedToCol=4, ExpectedToRow=4 }, b);
    }

    [Test] public void T04_FutoUtiVezert_c1f4()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Futo,   true,  2, 0); // c1
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Vezer,  false, 5, 3); // f4 vedetlen
        RunTest(new ChessAITestCase { Description="T04", WhiteToMove=true,
            ExpectedFromCol=2, ExpectedFromRow=0, ExpectedToCol=5, ExpectedToRow=3 }, b);
    }

    [Test] public void T05_GyalogUtiBastyat_e5d6()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Gyalog, true,  4, 4); // e5
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Bastya, false, 3, 5); // d6 vedetlen
        RunTest(new ChessAITestCase { Description="T05", WhiteToMove=true,
            ExpectedFromCol=4, ExpectedFromRow=4, ExpectedToCol=3, ExpectedToRow=5 }, b);
    }

    [Test] public void T06_VezerUtiBastyat_a4a8()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  0, 3); // a4
        Place(b, PieceType.Kiraly, false, 5, 7); // f8
        Place(b, PieceType.Bastya, false, 0, 7); // a8 vedetlen
        RunTest(new ChessAITestCase { Description="T06", WhiteToMove=true,
            ExpectedFromCol=0, ExpectedFromRow=3, ExpectedToCol=0, ExpectedToRow=7 }, b);
    }

    [Test] public void T07_HuszarUtiBastyat_c3d5()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Huszar, true,  2, 2); // c3
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Bastya, false, 3, 4); // d5 vedetlen
        RunTest(new ChessAITestCase { Description="T07", WhiteToMove=true,
            ExpectedFromCol=2, ExpectedFromRow=2, ExpectedToCol=3, ExpectedToRow=4 }, b);
    }

    [Test] public void T08_FutoUtiBastyat_g2b7()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Futo,   true,  6, 1); // g2
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Bastya, false, 1, 6); // b7 vedetlen
        RunTest(new ChessAITestCase { Description="T08", WhiteToMove=true,
            ExpectedFromCol=6, ExpectedFromRow=1, ExpectedToCol=1, ExpectedToRow=6 }, b);
    }

    [Test] public void T09_BastyaUtiVezert_d1d5()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Bastya, true,  3, 0); // d1
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Vezer,  false, 3, 4); // d5 vedetlen
        RunTest(new ChessAITestCase { Description="T09", WhiteToMove=true,
            ExpectedFromCol=3, ExpectedFromRow=0, ExpectedToCol=3, ExpectedToRow=4 }, b);
    }

    [Test] public void T10_VezerUtiBastyat_e4a8()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  7, 0); // h1
        Place(b, PieceType.Vezer,  true,  4, 3); // e4
        Place(b, PieceType.Kiraly, false, 5, 7); // f8
        Place(b, PieceType.Bastya, false, 0, 7); // a8 vedetlen
        RunTest(new ChessAITestCase { Description="T10", WhiteToMove=true,
            ExpectedFromCol=4, ExpectedFromRow=3, ExpectedToCol=0, ExpectedToRow=7 }, b);
    }

    [Test] public void T11_FeketeHuszarUtiVezert_f6e4()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, false, 4, 7); // e8
        Place(b, PieceType.Huszar, false, 5, 5); // f6
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  4, 3); // e4 vedetlen
        RunTest(new ChessAITestCase { Description="T11", WhiteToMove=false,
            ExpectedFromCol=5, ExpectedFromRow=5, ExpectedToCol=4, ExpectedToRow=3 }, b);
    }

    [Test] public void T12_BastyaUtiBastyat_b1b6()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Bastya, true,  1, 0); // b1
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Bastya, false, 1, 5); // b6 vedetlen
        RunTest(new ChessAITestCase { Description="T12", WhiteToMove=true,
            ExpectedFromCol=1, ExpectedFromRow=0, ExpectedToCol=1, ExpectedToRow=5 }, b);
    }

    [Test] public void T13_FutoUtiBastyat_f1c4()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Futo,   true,  5, 0); // f1
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Bastya, false, 2, 3); // c4 vedetlen
        RunTest(new ChessAITestCase { Description="T13", WhiteToMove=true,
            ExpectedFromCol=5, ExpectedFromRow=0, ExpectedToCol=2, ExpectedToRow=3 }, b);
    }

    [Test] public void T14_HuszarUtiVezert_e5d7()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Huszar, true,  4, 4); // e5
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Vezer,  false, 3, 6); // d7 vedetlen
        RunTest(new ChessAITestCase { Description="T14", WhiteToMove=true,
            ExpectedFromCol=4, ExpectedFromRow=4, ExpectedToCol=3, ExpectedToRow=6 }, b);
    }

    [Test] public void T15_GyalogUtiFutot_c5b6()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Gyalog, true,  2, 4); // c5
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Futo,   false, 1, 5); // b6 vedetlen
        RunTest(new ChessAITestCase { Description="T15", WhiteToMove=true,
            ExpectedFromCol=2, ExpectedFromRow=4, ExpectedToCol=1, ExpectedToRow=5 }, b);
    }

    [Test] public void T16_BastyaUtiVezert_a1a7()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  7, 0); // h1
        Place(b, PieceType.Bastya, true,  0, 0); // a1
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Vezer,  false, 0, 6); // a7 vedetlen
        RunTest(new ChessAITestCase { Description="T16", WhiteToMove=true,
            ExpectedFromCol=0, ExpectedFromRow=0, ExpectedToCol=0, ExpectedToRow=6 }, b);
    }

    // T17: Fekete vezer d8->d1 uti a feher vezert.
    // h7 feher gyalog blokkolja az atlo iranyt d8-tol.
    [Test] public void T17_FeketeVezerUtiVezert_d8d1()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, false, 4, 7); // e8
        Place(b, PieceType.Vezer,  false, 3, 7); // d8
        Place(b, PieceType.Kiraly, true,  5, 0); // f1
        Place(b, PieceType.Vezer,  true,  3, 0); // d1 vedetlen
        Place(b, PieceType.Gyalog, true,  7, 6); // h7 blokkolja az atlo iranyt d8-tol
        RunTest(new ChessAITestCase { Description="T17", WhiteToMove=false,
            ExpectedFromCol=3, ExpectedFromRow=7, ExpectedToCol=3, ExpectedToRow=0 }, b);
    }

    [Test] public void T18_HuszarUtiVezert_g5h7()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Huszar, true,  6, 4); // g5
        Place(b, PieceType.Kiraly, false, 5, 7); // f8
        Place(b, PieceType.Vezer,  false, 7, 6); // h7 vedetlen
        RunTest(new ChessAITestCase { Description="T18", WhiteToMove=true,
            ExpectedFromCol=6, ExpectedFromRow=4, ExpectedToCol=7, ExpectedToRow=6 }, b);
    }

    [Test] public void T19_FutoUtiBastyat_b2e5()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Futo,   true,  1, 1); // b2
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Bastya, false, 4, 4); // e5 vedetlen
        RunTest(new ChessAITestCase { Description="T19", WhiteToMove=true,
            ExpectedFromCol=1, ExpectedFromRow=1, ExpectedToCol=4, ExpectedToRow=4 }, b);
    }

    [Test] public void T20_KiralyUtiGyalogot_e2e3()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 1); // e2
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Gyalog, false, 4, 2); // e3 vedetlen
        RunTest(new ChessAITestCase { Description="T20", WhiteToMove=true,
            ExpectedFromCol=4, ExpectedFromRow=1, ExpectedToCol=4, ExpectedToRow=2 }, b);
    }

    [Test] public void T21_BastyaUtiBastyat_e1e8()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  0, 0); // a1
        Place(b, PieceType.Bastya, true,  4, 0); // e1
        Place(b, PieceType.Kiraly, false, 6, 7); // g8
        Place(b, PieceType.Bastya, false, 4, 7); // e8 vedetlen
        RunTest(new ChessAITestCase { Description="T21", WhiteToMove=true,
            ExpectedFromCol=4, ExpectedFromRow=0, ExpectedToCol=4, ExpectedToRow=7 }, b);
    }

    // T22: Feher vezer c2->c7 uti a fekete bastiyat. c-oszlop nyitott, csak a vezer er el c7-re.
    [Test] public void T22_VezerUtiBastyat_c2c7()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  2, 1); // c2
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Bastya, false, 2, 6); // c7 vedetlen
        RunTest(new ChessAITestCase { Description="T22", WhiteToMove=true,
            ExpectedFromCol=2, ExpectedFromRow=1, ExpectedToCol=2, ExpectedToRow=6 }, b);
    }

    [Test] public void T23_HuszarUtiBastyat_a4b6()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Huszar, true,  0, 3); // a4
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Bastya, false, 1, 5); // b6 vedetlen
        RunTest(new ChessAITestCase { Description="T23", WhiteToMove=true,
            ExpectedFromCol=0, ExpectedFromRow=3, ExpectedToCol=1, ExpectedToRow=5 }, b);
    }

    [Test] public void T24_FeketeFutoUtiBastyat_c8f5()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, false, 4, 7); // e8
        Place(b, PieceType.Futo,   false, 2, 7); // c8
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Bastya, true,  5, 4); // f5 vedetlen
        RunTest(new ChessAITestCase { Description="T24", WhiteToMove=false,
            ExpectedFromCol=2, ExpectedFromRow=7, ExpectedToCol=5, ExpectedToRow=4 }, b);
    }

    [Test] public void T25_BastyaUtiBastyat_c1c7()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Bastya, true,  2, 0); // c1
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Bastya, false, 2, 6); // c7 vedetlen
        RunTest(new ChessAITestCase { Description="T25", WhiteToMove=true,
            ExpectedFromCol=2, ExpectedFromRow=0, ExpectedToCol=2, ExpectedToRow=6 }, b);
    }

    [Test] public void T26_VezerUtiBastyat_b5b8()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  1, 4); // b5
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Bastya, false, 1, 7); // b8 vedetlen
        RunTest(new ChessAITestCase { Description="T26", WhiteToMove=true,
            ExpectedFromCol=1, ExpectedFromRow=4, ExpectedToCol=1, ExpectedToRow=7 }, b);
    }

    [Test] public void T27_FeketeBastyaUtiBastyat_h8h1()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, false, 5, 7); // f8
        Place(b, PieceType.Bastya, false, 7, 7); // h8
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Bastya, true,  7, 0); // h1 vedetlen
        RunTest(new ChessAITestCase { Description="T27", WhiteToMove=false,
            ExpectedFromCol=7, ExpectedFromRow=7, ExpectedToCol=7, ExpectedToRow=0 }, b);
    }

    [Test] public void T28_HuszarUtiVezert_e4f6()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Huszar, true,  4, 3); // e4
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Vezer,  false, 5, 5); // f6 vedetlen
        RunTest(new ChessAITestCase { Description="T28", WhiteToMove=true,
            ExpectedFromCol=4, ExpectedFromRow=3, ExpectedToCol=5, ExpectedToRow=5 }, b);
    }

    [Test] public void T29_FutoUtiBastyat_a2d5()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Futo,   true,  0, 1); // a2
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Bastya, false, 3, 4); // d5 vedetlen
        RunTest(new ChessAITestCase { Description="T29", WhiteToMove=true,
            ExpectedFromCol=0, ExpectedFromRow=1, ExpectedToCol=3, ExpectedToRow=4 }, b);
    }

    [Test] public void T30_BastyaUtiBastyat_f1f6()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Bastya, true,  5, 0); // f1
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Bastya, false, 5, 5); // f6 vedetlen
        RunTest(new ChessAITestCase { Description="T30", WhiteToMove=true,
            ExpectedFromCol=5, ExpectedFromRow=0, ExpectedToCol=5, ExpectedToRow=5 }, b);
    }

    // T31: Huzer h1->g3 uti a fekete bastiyat huszarlepessel (dc=-1, dr=+2).
    // Fekete kiraly d4-on: h1 Huzer nem latja egyenesen sem atlosan.
    [Test] public void T31_HuzerUtiBastyat_h1g3()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Huzer,  true,  7, 0); // h1
        Place(b, PieceType.Bastya, false, 2, 4); // c5
        Place(b, PieceType.Kiraly, false, 3, 3); // d4
        Place(b, PieceType.Bastya, false, 6, 2); // g3 vedetlen, h1->g3 huszarlepes
        RunTest(new ChessAITestCase { Description="T31", WhiteToMove=true,
            ExpectedFromCol=7, ExpectedFromRow=0, ExpectedToCol=6, ExpectedToRow=2 }, b);
    }

    // T32: Hustya a1->b3 uti a fekete vezert huszarlepessel.
    // Fekete kiraly c5-on: Hustya nem latja a1-rol.
    [Test] public void T32_HustyaUtiVezert_a1b3()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Hustya, true,  0, 0); // a1
        Place(b, PieceType.Kiraly, false, 2, 4); // c5
        Place(b, PieceType.Vezer,  false, 1, 2); // b3 vedetlen, a1->b3 huszarlepes
        RunTest(new ChessAITestCase { Description="T32", WhiteToMove=true,
            ExpectedFromCol=0, ExpectedFromRow=0, ExpectedToCol=1, ExpectedToRow=2 }, b);
    }

    [Test] public void T33_FuszarUtiBastyat_c1e2()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  6, 0); // g1
        Place(b, PieceType.Fuszar, true,  2, 0); // c1
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Bastya, false, 4, 1); // e2 vedetlen, c1->e2 huszarlepes
        RunTest(new ChessAITestCase { Description="T33", WhiteToMove=true,
            ExpectedFromCol=2, ExpectedFromRow=0, ExpectedToCol=4, ExpectedToRow=1 }, b);
    }

    [Test] public void T34_FuralyUtiBastyat_d1e2()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  0, 0); // a1
        Place(b, PieceType.Furaly, true,  3, 0); // d1
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Bastya, false, 4, 1); // e2 vedetlen, d1->e2
        RunTest(new ChessAITestCase { Description="T34", WhiteToMove=true,
            ExpectedFromCol=3, ExpectedFromRow=0, ExpectedToCol=4, ExpectedToRow=1 }, b);
    }

    [Test] public void T35_GyaralyUtiBastyat_e4d5()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Gyaraly,true,  4, 3); // e4
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Bastya, false, 3, 4); // d5 vedetlen
        RunTest(new ChessAITestCase { Description="T35", WhiteToMove=true,
            ExpectedFromCol=4, ExpectedFromRow=3, ExpectedToCol=3, ExpectedToRow=4 }, b);
    }

    // T36: Feher kiraly a1-en sakkban (fekete bastya a8), csak b1 szabad.
    // a2 tamadva (h2 bastya), b2 tamadva (h2 bastya).
    [Test] public void T36_KiralyEgyetlen_a1b1()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  0, 0); // a1 sakkban
        Place(b, PieceType.Bastya, false, 0, 7); // a8 tamadja a-oszlopot (sakk)
        Place(b, PieceType.Bastya, false, 7, 1); // h2 tamadja a2,b2
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        RunTest(new ChessAITestCase { Description="T36", WhiteToMove=true,
            ExpectedFromCol=0, ExpectedFromRow=0, ExpectedToCol=1, ExpectedToRow=0 }, b);
    }

    // T37: Feher kiraly h8-on sakkban (fekete bastya a8), csak g7 szabad.
    // a8 bastya: 8. sor -> g8 tamadva, h8 sakk.
    // h1 bastya: h-oszlop -> h7 tamadva.
    // Fekete kiraly a6-on: nem zarjag7-et.
    [Test] public void T37_KiralyEgyetlen_h8g7()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  7, 7); // h8 sakkban
        Place(b, PieceType.Bastya, false, 0, 7); // a8 tamadja 8. sort: g8+h8 sakk
        Place(b, PieceType.Bastya, false, 7, 0); // h1 tamadja h7-et
        Place(b, PieceType.Kiraly, false, 0, 5); // a6 fekete kiraly
        RunTest(new ChessAITestCase { Description="T37", WhiteToMove=true,
            ExpectedFromCol=7, ExpectedFromRow=7, ExpectedToCol=6, ExpectedToRow=6 }, b);
    }

    // T38: Feher kiraly c1-en sakkban (fekete bastya c8), csak b1 szabad.
    [Test] public void T38_KiralyEgyetlen_c1b1()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  2, 0); // c1 sakkban
        Place(b, PieceType.Bastya, false, 2, 7); // c8 tamadja c-oszlopot (sakk)
        Place(b, PieceType.Bastya, false, 3, 7); // d8 tamadja d1-et
        Place(b, PieceType.Bastya, false, 7, 1); // h2 tamadja b2,c2
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        RunTest(new ChessAITestCase { Description="T38", WhiteToMove=true,
            ExpectedFromCol=2, ExpectedFromRow=0, ExpectedToCol=1, ExpectedToRow=0 }, b);
    }

    // T39: Fekete kiraly a8-on sakkban (feher bastya a1), csak b8 szabad.
    // a7 tamadva (a1 bastya), b7 tamadva (c6 kiraly).
    [Test] public void T39_FeketeKiralyEgyetlen_a8b8()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, false, 0, 7); // a8 sakkban
        Place(b, PieceType.Bastya, true,  0, 0); // a1 tamadja a-oszlopot (sakk)
        Place(b, PieceType.Kiraly, true,  2, 5); // c6 tamadja b7-et
        RunTest(new ChessAITestCase { Description="T39", WhiteToMove=false,
            ExpectedFromCol=0, ExpectedFromRow=7, ExpectedToCol=1, ExpectedToRow=7 }, b);
    }

    // T40: Feher kiraly e1-en sakkban, csak d1 szabad.
    // e8 bastya: sakk. f8 bastya: zarjaf1-et. h2 bastya: zarjad2,e2,f2-t.
    [Test] public void T40_KiralyEgyetlen_e1d1()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1 sakkban
        Place(b, PieceType.Bastya, false, 4, 7); // e8 tamadja e-oszlopot (sakk)
        Place(b, PieceType.Bastya, false, 5, 7); // f8 tamadja f-oszlopot
        Place(b, PieceType.Bastya, false, 7, 1); // h2 tamadja a2..g2 sort
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        RunTest(new ChessAITestCase { Description="T40", WhiteToMove=true,
            ExpectedFromCol=4, ExpectedFromRow=0, ExpectedToCol=3, ExpectedToRow=0 }, b);
    }

    [Test] public void T41_GyalogEloleptet_e7e8()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 5); // e6
        Place(b, PieceType.Gyalog, true,  4, 6); // e7
        Place(b, PieceType.Kiraly, false, 6, 7); // g8
        RunTest(new ChessAITestCase { Description="T41", WhiteToMove=true,
            ExpectedFromCol=4, ExpectedFromRow=6, ExpectedToCol=4, ExpectedToRow=7 }, b);
    }

    // T42: Fekete gyalog c2->c1 eloleptet (vezerre).
    // Fekete kiraly e8, feher kiraly e1 (2 oszlop tavolsagra c1-tol).
    [Test] public void T42_FeketeGyalogEloleptet_c2c1()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, false, 4, 7); // e8
        Place(b, PieceType.Gyalog, false, 2, 1); // c2 fekete gyalog
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        RunTest(new ChessAITestCase { Description="T42", WhiteToMove=false,
            ExpectedFromCol=2, ExpectedFromRow=1, ExpectedToCol=2, ExpectedToRow=0 }, b);
    }

    // T43: Feher kiraly a1-en sakkban (fekete bastya h1, 1. sor), csak a2 szabad.
    // h1 bastya: sakk (1. sor) -> b1 tamadva.
    // b8 bastya: b-oszlop -> b2 tamadva.
    // a2 SZABAD: h1 (1. sor) nem latja (a2 a 2. soron van),
    //            b8 (b-oszlop) nem latja (a2 az a-oszlopon van).
    [Test] public void T43_KiralyEgyetlen_a1a2()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  0, 0); // a1 sakkban
        Place(b, PieceType.Bastya, false, 7, 0); // h1 tamadja 1. sort (sakk) -> b1 tamadva
        Place(b, PieceType.Bastya, false, 1, 7); // b8 tamadja b-oszlopot -> b2 tamadva
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        RunTest(new ChessAITestCase { Description="T43", WhiteToMove=true,
            ExpectedFromCol=0, ExpectedFromRow=0, ExpectedToCol=0, ExpectedToRow=1 }, b);
    }

    // T44: Fekete vezer d8->d1 uti a feher vezert (vedetlen).
    [Test] public void T44_FeketeVezerUtiVezert_d8d1()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, false, 4, 7); // e8
        Place(b, PieceType.Vezer,  false, 3, 7); // d8
        Place(b, PieceType.Kiraly, true,  7, 0); // h1
        Place(b, PieceType.Vezer,  true,  3, 0); // d1 vedetlen
        RunTest(new ChessAITestCase { Description="T44", WhiteToMove=false,
            ExpectedFromCol=3, ExpectedFromRow=7, ExpectedToCol=3, ExpectedToRow=0 }, b);
    }

    // T45: Feher kiraly h1-en sakkban (fekete bastya h8), csak g1 szabad.
    // h8 bastya: sakk + zarjah2-t. f3 futo: tamadja g2-t.
    [Test] public void T45_KiralyEgyetlen_h1g1()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  7, 0); // h1 sakkban
        Place(b, PieceType.Bastya, false, 7, 7); // h8 tamadja h-oszlopot (sakk)
        Place(b, PieceType.Futo,   false, 5, 2); // f3 tamadja g2-t
        Place(b, PieceType.Kiraly, false, 5, 7); // f8
        RunTest(new ChessAITestCase { Description="T45", WhiteToMove=true,
            ExpectedFromCol=7, ExpectedFromRow=0, ExpectedToCol=6, ExpectedToRow=0 }, b);
    }

    [Test] public void T46_GyalogEloleptet_d7d8()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 5); // e6
        Place(b, PieceType.Gyalog, true,  3, 6); // d7
        Place(b, PieceType.Kiraly, false, 5, 7); // f8
        RunTest(new ChessAITestCase { Description="T46", WhiteToMove=true,
            ExpectedFromCol=3, ExpectedFromRow=6, ExpectedToCol=3, ExpectedToRow=7 }, b);
    }

    // T47: Fekete kiraly a1-en sakkban (feher bastya a8), csak b1 szabad.
    [Test] public void T47_FeketeKiralyEgyetlen_a1b1()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, false, 0, 0); // a1 sakkban
        Place(b, PieceType.Bastya, true,  0, 7); // a8 tamadja a-oszlopot (sakk)
        Place(b, PieceType.Bastya, true,  7, 1); // h2 tamadja a2,b2
        Place(b, PieceType.Kiraly, true,  7, 7); // h8
        RunTest(new ChessAITestCase { Description="T47", WhiteToMove=false,
            ExpectedFromCol=0, ExpectedFromRow=0, ExpectedToCol=1, ExpectedToRow=0 }, b);
    }

    // T48: Feher kiraly b1-en sakkban (fekete bastya b8), csak a1 szabad.
    [Test] public void T48_KiralyEgyetlen_b1a1()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  1, 0); // b1 sakkban
        Place(b, PieceType.Bastya, false, 1, 7); // b8 tamadja b-oszlopot (sakk)
        Place(b, PieceType.Bastya, false, 2, 7); // c8 tamadja c1-et
        Place(b, PieceType.Bastya, false, 7, 1); // h2 tamadja a2,b2,c2
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        RunTest(new ChessAITestCase { Description="T48", WhiteToMove=true,
            ExpectedFromCol=1, ExpectedFromRow=0, ExpectedToCol=0, ExpectedToRow=0 }, b);
    }

    [Test] public void T49_FeketeGyalogEloleptet_b2b1()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, false, 4, 7); // e8
        Place(b, PieceType.Gyalog, false, 1, 1); // b2
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        RunTest(new ChessAITestCase { Description="T49", WhiteToMove=false,
            ExpectedFromCol=1, ExpectedFromRow=1, ExpectedToCol=1, ExpectedToRow=0 }, b);
    }

    [Test] public void T50_BastyaUtiBastyat_h2h1()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Bastya, true,  7, 1); // h2
        Place(b, PieceType.Kiraly, false, 5, 7); // f8
        Place(b, PieceType.Bastya, false, 7, 0); // h1 vedetlen
        RunTest(new ChessAITestCase { Description="T50", WhiteToMove=true,
            ExpectedFromCol=7, ExpectedFromRow=1, ExpectedToCol=7, ExpectedToRow=0 }, b);
    }

    // T51: Feher vezer e7->a7 matt egy lepesben.
    // Fekete kiraly a8-on, a futó c5-rol vedi a7-et.
    // Matt: vezer a7-rol tamadja a8-at (file), b8-at (atlo), b7-et (sor);
    //       kiraly nem tud b8-ra (vezer) sem b7-re (vezer) sem a7-re (vezer+futo) lepni.
    [Test] public void T51_VezerMatt_e7a7()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  4, 6); // e7
        Place(b, PieceType.Futo,   true,  2, 4); // c5 vedi a7-et
        Place(b, PieceType.Kiraly, false, 0, 7); // a8
        RunTest(new ChessAITestCase { Description="T51", WhiteToMove=true,
            ExpectedFromCol=4, ExpectedFromRow=6, ExpectedToCol=0, ExpectedToRow=6 }, b);
    }

    // T52: Hátsó sor matt: Rd1->d8#.
    // Fekete király g8-on, saját gyalogok f7/g7/h7 blokkolják a 7. sort.
    // Matt: bástya d8-ról sakkot ad a 8. sor mentén, király nem tud szökni:
    //       f8,h8 bástya támadja (8. sor); f7,g7,h7 saját gyalogok.
    [Test] public void T52_BastyaBackRankMatt_d1d8()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  0, 0); // a1
        Place(b, PieceType.Bastya, true,  3, 0); // d1
        Place(b, PieceType.Kiraly, false, 6, 7); // g8
        Place(b, PieceType.Gyalog, false, 5, 6); // f7
        Place(b, PieceType.Gyalog, false, 6, 6); // g7
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T52", WhiteToMove=true,
            ExpectedFromCol=3, ExpectedFromRow=0, ExpectedToCol=3, ExpectedToRow=7 }, b);
    }

    // T53: Vezér matt: Qe6->f7#.
    // Fekete király f8-on, fekete bástya g8-on. Fehér futó c4-en védi f7-et.
    // Matt: vezér f7-re lép, sakkot ad f-oszlopon. Király nem tud szökni:
    //       f7-et Bc4 védi; e8,e7 átló/sor mentén támadott; g7 sor mentén támadott; g8 saját bástya.
    [Test] public void T53_VezerMatt_e6f7()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  0, 0); // a1
        Place(b, PieceType.Vezer,  true,  4, 5); // e6
        Place(b, PieceType.Futo,   true,  2, 3); // c4 - védi f7-et
        Place(b, PieceType.Kiraly, false, 5, 7); // f8
        Place(b, PieceType.Bastya, false, 6, 7); // g8
        RunTest(new ChessAITestCase { Description="T53", WhiteToMove=true,
            ExpectedFromCol=4, ExpectedFromRow=5, ExpectedToCol=5, ExpectedToRow=6 }, b);
    }

    // T54: Arab matt: Ng5->f7#.
    // Fekete király h8, saját bástya g8, saját gyalog h7.
    // Fehér gyalog f6 védi g7-et.
    // Matt: huszár f7-re ugrik, L-lépéssel éri h8-at (+2,+1). Király nem tud szökni:
    //       g8 saját bástya; g7 fehér gyalog f6 támadja; h7 saját gyalog.
    [Test] public void T54_HuszarArabMatt_g5f7()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  0, 0); // a1
        Place(b, PieceType.Huszar, true,  6, 4); // g5
        Place(b, PieceType.Gyalog, true,  5, 5); // f6
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Bastya, false, 6, 7); // g8
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T54", WhiteToMove=true,
            ExpectedFromCol=6, ExpectedFromRow=4, ExpectedToCol=5, ExpectedToRow=6 }, b);
    }

    // T55: Vezér + király matt: Qg6->g7#.
    // Fehér: Kf6, Qg6. Fekete: Kh8, Ph7.
    // Matt: Qg7 átlósan támadja h8-at. Kf6 védi g7-et (átlós szomszéd).
    // Szökési mezők: g8 - Qg7 támadja; h7 - saját gyalog.
    [Test] public void T55_VezerKiralyMatt_g6g7()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  5, 5); // f6
        Place(b, PieceType.Vezer,  true,  6, 5); // g6
        Place(b, PieceType.Kiraly, false, 7, 7); // h8
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T55", WhiteToMove=true,
            ExpectedFromCol=6, ExpectedFromRow=5, ExpectedToCol=6, ExpectedToRow=6 }, b);
    }

    // T56: Lépcső matt (két bástya): Ra2->a8#.
    // Fehér: Kb6, Ra2, Rb7. Fekete: Kc8.
    // Matt: Ra8 sakkot ad a 8. soron. Rb7 zárja a 7. sort. Kb6 védi b7-et és c7-et.
    // Szökési mezők: b8,d8 - Ra8; b7 - Kb6 védi; c7 - Kb6+Rb7; d7 - Rb7.
    [Test] public void T56_LepcsoMatt_a2a8()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  1, 5); // b6
        Place(b, PieceType.Bastya, true,  0, 1); // a2
        Place(b, PieceType.Bastya, true,  1, 6); // b7
        Place(b, PieceType.Kiraly, false, 2, 7); // c8
        RunTest(new ChessAITestCase { Description="T56", WhiteToMove=true,
            ExpectedFromCol=0, ExpectedFromRow=1, ExpectedToCol=0, ExpectedToRow=7 }, b);
    }

    // T57: Bástya + huszár matt: Rd1->d8#.
    // Fehér: Ka1, Rd1, Nf5. Fekete: Kg8, Pf7, Ph7.
    // Matt: Rd8 sakkot ad a 8. sor mentén (d8-e8-f8-g8).
    // Szökési mezők: f8,h8 - Rd8 támadja; g7 - Nf5 (5,4)->(6,6) támadja;
    //       f7,h7 - saját gyalogok.
    [Test] public void T57_BastyaHuszarMatt_d1d8()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  0, 0); // a1
        Place(b, PieceType.Bastya, true,  3, 0); // d1
        Place(b, PieceType.Huszar, true,  5, 4); // f5
        Place(b, PieceType.Kiraly, false, 6, 7); // g8
        Place(b, PieceType.Gyalog, false, 5, 6); // f7
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T57", WhiteToMove=true,
            ExpectedFromCol=3, ExpectedFromRow=0, ExpectedToCol=3, ExpectedToRow=7 }, b);
    }

    // T58: Vezér+Huszár matt: Qd6->f8#.
    // Fehér: Ka2, Qd6, Ng6. Fekete: Ke8, Pd7, Bg5.
    // Matt: vezér átlósan f8-ra lép, sakkot ad.
    // d8: Qf8 soron; f7: Ng6 támadja + Qf8; e7: Qf8 átló; d7: saját gyalog.
    [Test] public void T58_VezerHuszarMatt_d6f8()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  0, 1); // a2
        Place(b, PieceType.Vezer,  true,  3, 5); // d6
        Place(b, PieceType.Huszar, true,  6, 5); // g6
        Place(b, PieceType.Kiraly, false, 4, 7); // e8
        Place(b, PieceType.Gyalog, false, 3, 6); // d7
        Place(b, PieceType.Futo,   false, 6, 4); // g5
        RunTest(new ChessAITestCase { Description="T58", WhiteToMove=true,
            ExpectedFromCol=3, ExpectedFromRow=5, ExpectedToCol=5, ExpectedToRow=7 }, b);
    }

    // T59: Bástya+Futó matt: Rb1->b8#.
    // Fehér: Ka3, Rb1, Bd6. Fekete: Ka8, Pa7.
    // Matt: bástya b8-ra lép, soron sakkot ad. Bd6 védi b8-at (átlón c7-en át).
    // a7: saját gyalog; b7: Rb8 oszlop; Ka8 nem ütheti Rb8-at mert Bd6 védi.
    [Test] public void T59_BastyaFutoMatt_b1b8()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  0, 2); // a3
        Place(b, PieceType.Bastya, true,  1, 0); // b1
        Place(b, PieceType.Futo,   true,  3, 5); // d6
        Place(b, PieceType.Kiraly, false, 0, 7); // a8
        Place(b, PieceType.Gyalog, false, 0, 6); // a7
        RunTest(new ChessAITestCase { Description="T59", WhiteToMove=true,
            ExpectedFromCol=1, ExpectedFromRow=0, ExpectedToCol=1, ExpectedToRow=7 }, b);
    }

    // T60: Damiano matt: Qh6->g7#.
    // Fehér: Ka1, Qh6, Pf6. Fekete: Kg8, Pf7, Ph7.
    // Matt: vezér g7-re lép (átlós, 1 mező), oszlopon sakkot ad.
    // Pf6 védi g7-et. f8: Qg7 átló; h8: Qg7 átló; f7/h7: saját gyalogok.
    [Test] public void T60_DamianoMatt_h6g7()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  0, 0); // a1
        Place(b, PieceType.Vezer,  true,  7, 5); // h6
        Place(b, PieceType.Gyalog, true,  5, 5); // f6
        Place(b, PieceType.Kiraly, false, 6, 7); // g8
        Place(b, PieceType.Gyalog, false, 5, 6); // f7
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T60", WhiteToMove=true,
            ExpectedFromCol=7, ExpectedFromRow=5, ExpectedToCol=6, ExpectedToRow=6 }, b);
    }

    // T61: Komplex állás 27 figurával: Qd1->h5#.
    // Fehér: Ke1, Qd1, Rd5, Bb4, Bf1, Nc3, Pa2,b2,c2,d2,f2.
    // Fekete: Ke8, Qd8, Ra8, Rh8, Nb8, Ng8, Bc8, Bf8, Pa7,b7,c7,d7,e7,f5,g5,h7.
    [Test] public void T61_KomplexAllasMatt_d1h5()
    {
        var b = EmptyBoard();
        // Fehér figurák
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  3, 0); // d1
        Place(b, PieceType.Bastya, true,  3, 4); // d5
        Place(b, PieceType.Futo,   true,  1, 3); // b4
        Place(b, PieceType.Futo,   true,  5, 0); // f1
        Place(b, PieceType.Huszar, true,  2, 2); // c3
        Place(b, PieceType.Gyalog, true,  0, 1); // a2
        Place(b, PieceType.Gyalog, true,  1, 1); // b2
        Place(b, PieceType.Gyalog, true,  2, 1); // c2
        Place(b, PieceType.Gyalog, true,  3, 1); // d2
        Place(b, PieceType.Gyalog, true,  5, 1); // f2
        // Fekete figurák
        Place(b, PieceType.Kiraly, false, 4, 7); // e8
        Place(b, PieceType.Vezer,  false, 3, 7); // d8
        Place(b, PieceType.Bastya, false, 0, 7); // a8
        Place(b, PieceType.Bastya, false, 7, 7); // h8
        Place(b, PieceType.Huszar, false, 1, 7); // b8
        Place(b, PieceType.Huszar, false, 6, 7); // g8
        Place(b, PieceType.Futo,   false, 2, 7); // c8
        Place(b, PieceType.Futo,   false, 5, 7); // f8
        Place(b, PieceType.Gyalog, false, 0, 6); // a7
        Place(b, PieceType.Gyalog, false, 1, 6); // b7
        Place(b, PieceType.Gyalog, false, 2, 6); // c7
        Place(b, PieceType.Gyalog, false, 3, 6); // d7
        Place(b, PieceType.Gyalog, false, 4, 6); // e7
        Place(b, PieceType.Gyalog, false, 5, 4); // f5
        Place(b, PieceType.Gyalog, false, 6, 4); // g5
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T61", WhiteToMove=true,
            ExpectedFromCol=3, ExpectedFromRow=0, ExpectedToCol=7, ExpectedToRow=4 }, b);
    }

    // T62: Komplex állás 27 figurával: Be2->h5#.
    // Fehér: Ke1, Qc4, Rd5, Bb4, Be2, Nc3, Pa2,b2,c2,d2,f2.
    // Fekete: Ke8, Qd8, Ra8, Rh8, Bb6, Nc6, Bf8, Ng8, Pa7,b7,c7,d7,e7,f5,g5,h7.
    [Test] public void T62_KomplexAllasMatt_e2h5()
    {
        var b = EmptyBoard();
        // Fehér figurák
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  2, 3); // c4
        Place(b, PieceType.Bastya, true,  3, 4); // d5
        Place(b, PieceType.Futo,   true,  1, 3); // b4
        Place(b, PieceType.Futo,   true,  4, 1); // e2
        Place(b, PieceType.Huszar, true,  2, 2); // c3
        Place(b, PieceType.Gyalog, true,  0, 1); // a2
        Place(b, PieceType.Gyalog, true,  1, 1); // b2
        Place(b, PieceType.Gyalog, true,  2, 1); // c2
        Place(b, PieceType.Gyalog, true,  3, 1); // d2
        Place(b, PieceType.Gyalog, true,  5, 1); // f2
        // Fekete figurák
        Place(b, PieceType.Kiraly, false, 4, 7); // e8
        Place(b, PieceType.Vezer,  false, 3, 7); // d8
        Place(b, PieceType.Bastya, false, 0, 7); // a8
        Place(b, PieceType.Bastya, false, 7, 7); // h8
        Place(b, PieceType.Futo,   false, 1, 5); // b6
        Place(b, PieceType.Huszar, false, 2, 5); // c6
        Place(b, PieceType.Futo,   false, 5, 7); // f8
        Place(b, PieceType.Huszar, false, 6, 7); // g8
        Place(b, PieceType.Gyalog, false, 0, 6); // a7
        Place(b, PieceType.Gyalog, false, 1, 6); // b7
        Place(b, PieceType.Gyalog, false, 2, 6); // c7
        Place(b, PieceType.Gyalog, false, 3, 6); // d7
        Place(b, PieceType.Gyalog, false, 4, 6); // e7
        Place(b, PieceType.Gyalog, false, 5, 4); // f5
        Place(b, PieceType.Gyalog, false, 6, 4); // g5
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T62", WhiteToMove=true,
            ExpectedFromCol=4, ExpectedFromRow=1, ExpectedToCol=7, ExpectedToRow=4 }, b);
    }

    // T63: Komplex állás 27 figurával: Qc4->c7#.
    // Fehér: Ke1, Qc4, Rd5, Bb4, Ne6, Pa2,b2,c2,d2,e2,f2.
    // Fekete: Kc8, Rd8, Rh8, Bf8, Bf6, Ng8, Ne4, Pa7,b7,c7,d6,e7,f5,g5,h7.
    [Test] public void T63_KomplexAllasMatt_c4c7()
    {
        var b = EmptyBoard();
        // Fehér figurák
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  2, 3); // c4
        Place(b, PieceType.Bastya, true,  3, 4); // d5
        Place(b, PieceType.Futo,   true,  1, 3); // b4
        Place(b, PieceType.Huszar, true,  4, 5); // e6
        Place(b, PieceType.Gyalog, true,  0, 1); // a2
        Place(b, PieceType.Gyalog, true,  1, 1); // b2
        Place(b, PieceType.Gyalog, true,  2, 1); // c2
        Place(b, PieceType.Gyalog, true,  3, 1); // d2
        Place(b, PieceType.Gyalog, true,  4, 1); // e2
        Place(b, PieceType.Gyalog, true,  5, 1); // f2
        // Fekete figurák
        Place(b, PieceType.Kiraly, false, 2, 7); // c8
        Place(b, PieceType.Bastya, false, 3, 7); // d8
        Place(b, PieceType.Bastya, false, 7, 7); // h8
        Place(b, PieceType.Futo,   false, 5, 7); // f8
        Place(b, PieceType.Futo,   false, 5, 5); // f6
        Place(b, PieceType.Huszar, false, 6, 7); // g8
        Place(b, PieceType.Huszar, false, 4, 3); // e4
        Place(b, PieceType.Gyalog, false, 0, 6); // a7
        Place(b, PieceType.Gyalog, false, 1, 6); // b7
        Place(b, PieceType.Gyalog, false, 2, 6); // c7
        Place(b, PieceType.Gyalog, false, 3, 5); // d6
        Place(b, PieceType.Gyalog, false, 4, 6); // e7
        Place(b, PieceType.Gyalog, false, 5, 4); // f5
        Place(b, PieceType.Gyalog, false, 6, 4); // g5
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T63", WhiteToMove=true,
            ExpectedFromCol=2, ExpectedFromRow=3, ExpectedToCol=2, ExpectedToRow=6 }, b);
    }

    // T64: Komplex állás 27 figurával: Rd5->d8#.
    // Fehér: Ke1, Qc4, Rd5, Bb4, Be2, Nc5, Pa2,b2,c2,d2,f2.
    // Fekete: Kb8, Rd8, Rh8, Bf8, Bf6, Ng8, Ne4, Pa7,b7,c6,c7,e7,f5,g5,h7.
    [Test] public void T64_KomplexAllasMatt_d5d8()
    {
        var b = EmptyBoard();
        // Fehér figurák
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  2, 3); // c4
        Place(b, PieceType.Bastya, true,  3, 4); // d5
        Place(b, PieceType.Futo,   true,  1, 3); // b4
        Place(b, PieceType.Futo,   true,  4, 1); // e2
        Place(b, PieceType.Huszar, true,  2, 4); // c5
        Place(b, PieceType.Gyalog, true,  0, 1); // a2
        Place(b, PieceType.Gyalog, true,  1, 1); // b2
        Place(b, PieceType.Gyalog, true,  2, 1); // c2
        Place(b, PieceType.Gyalog, true,  3, 1); // d2
        Place(b, PieceType.Gyalog, true,  5, 1); // f2
        // Fekete figurák
        Place(b, PieceType.Kiraly, false, 1, 7); // b8
        Place(b, PieceType.Bastya, false, 3, 7); // d8
        Place(b, PieceType.Bastya, false, 7, 7); // h8
        Place(b, PieceType.Futo,   false, 5, 7); // f8
        Place(b, PieceType.Futo,   false, 5, 5); // f6
        Place(b, PieceType.Huszar, false, 6, 7); // g8
        Place(b, PieceType.Huszar, false, 4, 3); // e4
        Place(b, PieceType.Gyalog, false, 0, 6); // a7
        Place(b, PieceType.Gyalog, false, 1, 6); // b7
        Place(b, PieceType.Gyalog, false, 2, 5); // c6
        Place(b, PieceType.Gyalog, false, 2, 6); // c7
        Place(b, PieceType.Gyalog, false, 4, 6); // e7
        Place(b, PieceType.Gyalog, false, 5, 4); // f5
        Place(b, PieceType.Gyalog, false, 6, 4); // g5
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T64", WhiteToMove=true,
            ExpectedFromCol=3, ExpectedFromRow=4, ExpectedToCol=3, ExpectedToRow=7 }, b);
    }

    // T65: Komplex állás 26 figurával: Nc5->d7#.
    // Fehér: Ke1, Qc4, Rd5, Bb4, Be2, Nc5, Pa2,b2,c2,d2,f2.
    // Fekete: Kb8, Rc8, Rh8, Ba8, Bf8, Ng8, Ne4, Pa7,b7,c6,c7,e7,f5,g5,h7.
    [Test] public void T65_KomplexAllasMatt_c5d7()
    {
        var b = EmptyBoard();
        // Fehér figurák
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  2, 3); // c4
        Place(b, PieceType.Bastya, true,  3, 4); // d5
        Place(b, PieceType.Futo,   true,  1, 3); // b4
        Place(b, PieceType.Futo,   true,  4, 1); // e2
        Place(b, PieceType.Huszar, true,  2, 4); // c5
        Place(b, PieceType.Gyalog, true,  0, 1); // a2
        Place(b, PieceType.Gyalog, true,  1, 1); // b2
        Place(b, PieceType.Gyalog, true,  2, 1); // c2
        Place(b, PieceType.Gyalog, true,  3, 1); // d2
        Place(b, PieceType.Gyalog, true,  5, 1); // f2
        // Fekete figurák
        Place(b, PieceType.Kiraly, false, 1, 7); // b8
        Place(b, PieceType.Bastya, false, 2, 7); // c8
        Place(b, PieceType.Bastya, false, 7, 7); // h8
        Place(b, PieceType.Futo,   false, 0, 7); // a8
        Place(b, PieceType.Futo,   false, 5, 7); // f8
        Place(b, PieceType.Huszar, false, 6, 7); // g8
        Place(b, PieceType.Huszar, false, 4, 3); // e4
        Place(b, PieceType.Gyalog, false, 0, 6); // a7
        Place(b, PieceType.Gyalog, false, 1, 6); // b7
        Place(b, PieceType.Gyalog, false, 2, 5); // c6
        Place(b, PieceType.Gyalog, false, 2, 6); // c7
        Place(b, PieceType.Gyalog, false, 4, 6); // e7
        Place(b, PieceType.Gyalog, false, 5, 4); // f5
        Place(b, PieceType.Gyalog, false, 6, 4); // g5
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T65", WhiteToMove=true,
            ExpectedFromCol=2, ExpectedFromRow=4, ExpectedToCol=3, ExpectedToRow=6 }, b);
    }

    // T66: Komplex állás 26 figurával: Qe5->c7#.
    // Fehér: Ke1, Qe5, Rc4, Ba5, Be2, Nc5, Pa2,b2,c2,d2,f2.
    // Fekete: Kb8, Rd8, Rh8, Ba8, Bf8, Ng8, Ne4, Pa7,b7,c7,c6,e7,f5,g5,h7.
    [Test] public void T66_KomplexAllasMatt_e5c7()
    {
        var b = EmptyBoard();
        // Fehér figurák
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  4, 4); // e5
        Place(b, PieceType.Bastya, true,  2, 3); // c4
        Place(b, PieceType.Futo,   true,  0, 4); // a5
        Place(b, PieceType.Futo,   true,  4, 1); // e2
        Place(b, PieceType.Huszar, true,  2, 4); // c5
        Place(b, PieceType.Gyalog, true,  0, 1); // a2
        Place(b, PieceType.Gyalog, true,  1, 1); // b2
        Place(b, PieceType.Gyalog, true,  2, 1); // c2
        Place(b, PieceType.Gyalog, true,  3, 1); // d2
        Place(b, PieceType.Gyalog, true,  5, 1); // f2
        // Fekete figurák
        Place(b, PieceType.Kiraly, false, 1, 7); // b8
        Place(b, PieceType.Bastya, false, 3, 7); // d8
        Place(b, PieceType.Bastya, false, 7, 7); // h8
        Place(b, PieceType.Futo,   false, 0, 7); // a8
        Place(b, PieceType.Futo,   false, 5, 7); // f8
        Place(b, PieceType.Huszar, false, 6, 7); // g8
        Place(b, PieceType.Huszar, false, 4, 3); // e4
        Place(b, PieceType.Gyalog, false, 0, 6); // a7
        Place(b, PieceType.Gyalog, false, 1, 6); // b7
        Place(b, PieceType.Gyalog, false, 2, 6); // c7
        Place(b, PieceType.Gyalog, false, 2, 5); // c6
        Place(b, PieceType.Gyalog, false, 4, 6); // e7
        Place(b, PieceType.Gyalog, false, 5, 4); // f5
        Place(b, PieceType.Gyalog, false, 6, 4); // g5
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T66", WhiteToMove=true,
            ExpectedFromCol=4, ExpectedFromRow=4, ExpectedToCol=2, ExpectedToRow=6 }, b);
    }

    // T67: Komplex állás 26 figurával: Rb4->b7#.
    // Fehér: Ke1, Qd5, Rb4, Ba5, Be2, Nc5, Pa2,b2,c2,d2,f2.
    // Fekete: Kb8, Ra8, Rh8, Be8, Bf6, Nc8, Ne6, Pa7,b7,c7,c6,e7,f5,g5,h7.
    [Test] public void T67_KomplexAllasMatt_b4b7()
    {
        var b = EmptyBoard();
        // Fehér figurák
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  3, 4); // d5
        Place(b, PieceType.Bastya, true,  1, 3); // b4
        Place(b, PieceType.Futo,   true,  0, 4); // a5
        Place(b, PieceType.Futo,   true,  4, 1); // e2
        Place(b, PieceType.Huszar, true,  2, 4); // c5
        Place(b, PieceType.Gyalog, true,  0, 1); // a2
        Place(b, PieceType.Gyalog, true,  1, 1); // b2
        Place(b, PieceType.Gyalog, true,  2, 1); // c2
        Place(b, PieceType.Gyalog, true,  3, 1); // d2
        Place(b, PieceType.Gyalog, true,  5, 1); // f2
        // Fekete figurák
        Place(b, PieceType.Kiraly, false, 1, 7); // b8
        Place(b, PieceType.Bastya, false, 0, 7); // a8
        Place(b, PieceType.Bastya, false, 7, 7); // h8
        Place(b, PieceType.Futo,   false, 4, 7); // e8
        Place(b, PieceType.Futo,   false, 5, 5); // f6
        Place(b, PieceType.Huszar, false, 2, 7); // c8
        Place(b, PieceType.Huszar, false, 4, 5); // e6
        Place(b, PieceType.Gyalog, false, 0, 6); // a7
        Place(b, PieceType.Gyalog, false, 1, 6); // b7
        Place(b, PieceType.Gyalog, false, 2, 6); // c7
        Place(b, PieceType.Gyalog, false, 2, 5); // c6
        Place(b, PieceType.Gyalog, false, 4, 6); // e7
        Place(b, PieceType.Gyalog, false, 5, 4); // f5
        Place(b, PieceType.Gyalog, false, 6, 4); // g5
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T67", WhiteToMove=true,
            ExpectedFromCol=1, ExpectedFromRow=3, ExpectedToCol=1, ExpectedToRow=6 }, b);
    }

    // T68: Komplex állás 26 figurával: Nb5->c3#.
    // Fehér: Ke1, Qg3, Rb4, Bd2, Nb5, Pa2,b2,c2,d4,f2.
    // Fekete: Kd5, Ra8, Rh8, Bd8, Bf6, Nc8, Ne6, Pa7,b7,c6,c7,e7,f5,g5,h7.
    [Test] public void T68_KomplexAllasMatt_b5c3()
    {
        var b = EmptyBoard();
        // Fehér figurák
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  6, 2); // g3
        Place(b, PieceType.Bastya, true,  1, 3); // b4
        Place(b, PieceType.Futo,   true,  3, 1); // d2
        Place(b, PieceType.Huszar, true,  1, 4); // b5
        Place(b, PieceType.Gyalog, true,  0, 1); // a2
        Place(b, PieceType.Gyalog, true,  1, 1); // b2
        Place(b, PieceType.Gyalog, true,  2, 1); // c2
        Place(b, PieceType.Gyalog, true,  3, 3); // d4
        Place(b, PieceType.Gyalog, true,  5, 1); // f2
        // Fekete figurák
        Place(b, PieceType.Kiraly, false, 3, 4); // d5
        Place(b, PieceType.Bastya, false, 0, 7); // a8
        Place(b, PieceType.Bastya, false, 7, 7); // h8
        Place(b, PieceType.Futo,   false, 3, 7); // d8
        Place(b, PieceType.Futo,   false, 5, 5); // f6
        Place(b, PieceType.Huszar, false, 2, 7); // c8
        Place(b, PieceType.Huszar, false, 4, 5); // e6
        Place(b, PieceType.Gyalog, false, 0, 6); // a7
        Place(b, PieceType.Gyalog, false, 1, 6); // b7
        Place(b, PieceType.Gyalog, false, 2, 5); // c6
        Place(b, PieceType.Gyalog, false, 2, 6); // c7
        Place(b, PieceType.Gyalog, false, 4, 6); // e7
        Place(b, PieceType.Gyalog, false, 5, 4); // f5
        Place(b, PieceType.Gyalog, false, 6, 4); // g5
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T68", WhiteToMove=true,
            ExpectedFromCol=1, ExpectedFromRow=4, ExpectedToCol=2, ExpectedToRow=2 }, b);
    }

    // T69: Teljes állás 32 figurával: Bd3->c4 vezérnyerés.
    // Fehér: Ke1, Qg3, Ra1, Rh1, Bd3, Bd2, Nb3, Nf3, Pa2,b2,c2,d4,e3,f2,g2,h3.
    // Fekete: Ke8, Qc4, Ra8, Rh8, Bd8, Bf6, Nc8, Ne6, Pa7,b7,c7,d6,e7,f5,g5,h7.
    [Test] public void T69_TeljesAllasMatt_d3c4()
    {
        var b = EmptyBoard();
        // Fehér figurák
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  6, 2); // g3
        Place(b, PieceType.Bastya, true,  0, 0); // a1
        Place(b, PieceType.Bastya, true,  7, 0); // h1
        Place(b, PieceType.Futo,   true,  3, 2); // d3
        Place(b, PieceType.Futo,   true,  3, 1); // d2
        Place(b, PieceType.Huszar, true,  1, 2); // b3
        Place(b, PieceType.Huszar, true,  5, 2); // f3
        Place(b, PieceType.Gyalog, true,  0, 1); // a2
        Place(b, PieceType.Gyalog, true,  1, 1); // b2
        Place(b, PieceType.Gyalog, true,  2, 1); // c2
        Place(b, PieceType.Gyalog, true,  3, 3); // d4
        Place(b, PieceType.Gyalog, true,  4, 2); // e3
        Place(b, PieceType.Gyalog, true,  5, 1); // f2
        Place(b, PieceType.Gyalog, true,  6, 1); // g2
        Place(b, PieceType.Gyalog, true,  7, 2); // h3
        // Fekete figurák
        Place(b, PieceType.Kiraly, false, 4, 7); // e8
        Place(b, PieceType.Vezer,  false, 2, 3); // c4
        Place(b, PieceType.Bastya, false, 0, 7); // a8
        Place(b, PieceType.Bastya, false, 7, 7); // h8
        Place(b, PieceType.Futo,   false, 3, 7); // d8
        Place(b, PieceType.Futo,   false, 5, 5); // f6
        Place(b, PieceType.Huszar, false, 2, 7); // c8
        Place(b, PieceType.Huszar, false, 4, 5); // e6
        Place(b, PieceType.Gyalog, false, 0, 6); // a7
        Place(b, PieceType.Gyalog, false, 1, 6); // b7
        Place(b, PieceType.Gyalog, false, 2, 6); // c7
        Place(b, PieceType.Gyalog, false, 3, 5); // d6
        Place(b, PieceType.Gyalog, false, 4, 6); // e7
        Place(b, PieceType.Gyalog, false, 5, 4); // f5
        Place(b, PieceType.Gyalog, false, 6, 4); // g5
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T69", WhiteToMove=true,
            ExpectedFromCol=3, ExpectedFromRow=2, ExpectedToCol=2, ExpectedToRow=3 }, b);
    }

    // T70: Teljes állás 32 figurával: Nf3->h4 vezérnyerés.
    // Fehér: Ke1, Qe2, Ra1, Rh1, Bc3, Bd2, Nb3, Nf3, Pa2,b2,c2,d4,e3,f2,g2,h3.
    // Fekete: Ke8, Qh4, Ra8, Rh8, Bd8, Bf6, Nc8, Ne6, Pa7,b7,c7,d6,e7,f5,g5,h7.
    [Test] public void T70_TeljesAllasMatt_f3h4()
    {
        var b = EmptyBoard();
        // Fehér figurák
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  4, 1); // e2
        Place(b, PieceType.Bastya, true,  0, 0); // a1
        Place(b, PieceType.Bastya, true,  7, 0); // h1
        Place(b, PieceType.Futo,   true,  2, 2); // c3
        Place(b, PieceType.Futo,   true,  3, 1); // d2
        Place(b, PieceType.Huszar, true,  1, 2); // b3
        Place(b, PieceType.Huszar, true,  5, 2); // f3
        Place(b, PieceType.Gyalog, true,  0, 1); // a2
        Place(b, PieceType.Gyalog, true,  1, 1); // b2
        Place(b, PieceType.Gyalog, true,  2, 1); // c2
        Place(b, PieceType.Gyalog, true,  3, 3); // d4
        Place(b, PieceType.Gyalog, true,  4, 2); // e3
        Place(b, PieceType.Gyalog, true,  5, 1); // f2
        Place(b, PieceType.Gyalog, true,  6, 1); // g2
        Place(b, PieceType.Gyalog, true,  7, 2); // h3
        // Fekete figurák
        Place(b, PieceType.Kiraly, false, 4, 7); // e8
        Place(b, PieceType.Vezer,  false, 7, 3); // h4
        Place(b, PieceType.Bastya, false, 0, 7); // a8
        Place(b, PieceType.Bastya, false, 7, 7); // h8
        Place(b, PieceType.Futo,   false, 3, 7); // d8
        Place(b, PieceType.Futo,   false, 5, 5); // f6
        Place(b, PieceType.Huszar, false, 2, 7); // c8
        Place(b, PieceType.Huszar, false, 4, 5); // e6
        Place(b, PieceType.Gyalog, false, 0, 6); // a7
        Place(b, PieceType.Gyalog, false, 1, 6); // b7
        Place(b, PieceType.Gyalog, false, 2, 6); // c7
        Place(b, PieceType.Gyalog, false, 3, 5); // d6
        Place(b, PieceType.Gyalog, false, 4, 6); // e7
        Place(b, PieceType.Gyalog, false, 5, 4); // f5
        Place(b, PieceType.Gyalog, false, 6, 4); // g5
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T70", WhiteToMove=true,
            ExpectedFromCol=5, ExpectedFromRow=2, ExpectedToCol=7, ExpectedToRow=3 }, b);
    }

    // T71: Teljes állás 32 figurával: Bc3->a5 vezérnyerés.
    // Fehér: Ke1, Qe2, Ra1, Rh1, Bc3, Bd2, Ng3, Nf3, Pa2,b2,c2,d4,e3,f2,g2,h3.
    // Fekete: Ke8, Qa5, Ra8, Rh8, Bf6, Bf7, Nd7, Ne6, Pa7,b7,c7,d6,e7,f5,g5,h7.
    [Test] public void T71_TeljesAllasMatt_c3a5()
    {
        var b = EmptyBoard();
        // Fehér figurák
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  4, 1); // e2
        Place(b, PieceType.Bastya, true,  0, 0); // a1
        Place(b, PieceType.Bastya, true,  7, 0); // h1
        Place(b, PieceType.Futo,   true,  2, 2); // c3
        Place(b, PieceType.Futo,   true,  3, 1); // d2
        Place(b, PieceType.Huszar, true,  6, 2); // g3
        Place(b, PieceType.Huszar, true,  5, 2); // f3
        Place(b, PieceType.Gyalog, true,  0, 1); // a2
        Place(b, PieceType.Gyalog, true,  1, 1); // b2
        Place(b, PieceType.Gyalog, true,  2, 1); // c2
        Place(b, PieceType.Gyalog, true,  3, 3); // d4
        Place(b, PieceType.Gyalog, true,  4, 2); // e3
        Place(b, PieceType.Gyalog, true,  5, 1); // f2
        Place(b, PieceType.Gyalog, true,  6, 1); // g2
        Place(b, PieceType.Gyalog, true,  7, 2); // h3
        // Fekete figurák
        Place(b, PieceType.Kiraly, false, 4, 7); // e8
        Place(b, PieceType.Vezer,  false, 0, 4); // a5
        Place(b, PieceType.Bastya, false, 0, 7); // a8
        Place(b, PieceType.Bastya, false, 7, 7); // h8
        Place(b, PieceType.Futo,   false, 5, 5); // f6
        Place(b, PieceType.Futo,   false, 5, 6); // f7
        Place(b, PieceType.Huszar, false, 3, 6); // d7
        Place(b, PieceType.Huszar, false, 4, 5); // e6
        Place(b, PieceType.Gyalog, false, 0, 6); // a7
        Place(b, PieceType.Gyalog, false, 1, 6); // b7
        Place(b, PieceType.Gyalog, false, 2, 6); // c7
        Place(b, PieceType.Gyalog, false, 3, 5); // d6
        Place(b, PieceType.Gyalog, false, 4, 6); // e7
        Place(b, PieceType.Gyalog, false, 5, 4); // f5
        Place(b, PieceType.Gyalog, false, 6, 4); // g5
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T71", WhiteToMove=true,
            ExpectedFromCol=2, ExpectedFromRow=2, ExpectedToCol=0, ExpectedToRow=4 }, b);
    }

    // T72: Teljes állás 32 figurával: Nd5->c7 vezérnyerés.
    // Fehér: Ke1, Qg3, Ra1, Rh1, Ba4, Bd2, Nb3, Nd5, Pa2,b2,c2,d4,e3,f2,g2,h3.
    // Fekete: Ke8, Qa6, Ra8, Rh8, Bf6, Bf7, Nd7, Ng6, Pa7,b7,c7,e6,e7,f5,g5,h7.
    [Test] public void T72_TeljesAllasMatt_d5c7()
    {
        var b = EmptyBoard();
        // Fehér figurák
        Place(b, PieceType.Kiraly, true,  4, 0); // e1
        Place(b, PieceType.Vezer,  true,  6, 2); // g3
        Place(b, PieceType.Bastya, true,  0, 0); // a1
        Place(b, PieceType.Bastya, true,  7, 0); // h1
        Place(b, PieceType.Futo,   true,  0, 3); // a4
        Place(b, PieceType.Futo,   true,  3, 1); // d2
        Place(b, PieceType.Huszar, true,  1, 2); // b3
        Place(b, PieceType.Huszar, true,  3, 4); // d5
        Place(b, PieceType.Gyalog, true,  0, 1); // a2
        Place(b, PieceType.Gyalog, true,  1, 1); // b2
        Place(b, PieceType.Gyalog, true,  2, 1); // c2
        Place(b, PieceType.Gyalog, true,  3, 3); // d4
        Place(b, PieceType.Gyalog, true,  4, 2); // e3
        Place(b, PieceType.Gyalog, true,  5, 1); // f2
        Place(b, PieceType.Gyalog, true,  6, 1); // g2
        Place(b, PieceType.Gyalog, true,  7, 2); // h3
        // Fekete figurák
        Place(b, PieceType.Kiraly, false, 4, 7); // e8
        Place(b, PieceType.Vezer,  false, 0, 5); // a6
        Place(b, PieceType.Bastya, false, 0, 7); // a8
        Place(b, PieceType.Bastya, false, 7, 7); // h8
        Place(b, PieceType.Futo,   false, 5, 5); // f6
        Place(b, PieceType.Futo,   false, 5, 6); // f7
        Place(b, PieceType.Huszar, false, 3, 6); // d7
        Place(b, PieceType.Huszar, false, 6, 5); // g6
        Place(b, PieceType.Gyalog, false, 0, 6); // a7
        Place(b, PieceType.Gyalog, false, 1, 6); // b7
        Place(b, PieceType.Gyalog, false, 2, 6); // c7
        Place(b, PieceType.Gyalog, false, 4, 5); // e6
        Place(b, PieceType.Gyalog, false, 4, 6); // e7
        Place(b, PieceType.Gyalog, false, 5, 4); // f5
        Place(b, PieceType.Gyalog, false, 6, 4); // g5
        Place(b, PieceType.Gyalog, false, 7, 6); // h7
        RunTest(new ChessAITestCase { Description="T72", WhiteToMove=true,
            ExpectedFromCol=3, ExpectedFromRow=4, ExpectedToCol=2, ExpectedToRow=6 }, b);
    }

    // T73: Gyalog lépés h3->h4.
    // Fehér: Kg8, Pa2, Ph3. Fekete: Ke2, Pa7.
    [Test] public void T73_GyalogLepes_h3h4()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  6, 7); // g8
        Place(b, PieceType.Gyalog, true,  0, 1); // a2
        Place(b, PieceType.Gyalog, true,  7, 2); // h3
        Place(b, PieceType.Kiraly, false, 4, 1); // e2
        Place(b, PieceType.Gyalog, false, 0, 6); // a7
        RunTest(new ChessAITestCase { Description="T73", WhiteToMove=true,
            ExpectedFromCol=7, ExpectedFromRow=2, ExpectedToCol=7, ExpectedToRow=3 }, b);
    }

    // T74: Gyalog lépés a3->a4.
    // Fehér: Kg4, Pa3. Fekete: Kc2, Pf7.
    [Test] public void T74_GyalogLepes_a3a4()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  6, 3); // g4
        Place(b, PieceType.Gyalog, true,  0, 2); // a3
        Place(b, PieceType.Kiraly, false, 2, 1); // c2
        Place(b, PieceType.Gyalog, false, 5, 6); // f7
        RunTest(new ChessAITestCase { Description="T74", WhiteToMove=true,
            ExpectedFromCol=0, ExpectedFromRow=2, ExpectedToCol=0, ExpectedToRow=3 }, b);
    }

    // T75: Király lépés h1->g2.
    // Fehér: Kh1, Pe4, Bf5. Fekete: Ke6.
    [Test] public void T75_KiralyLepes_h1g2()
    {
        var b = EmptyBoard();
        Place(b, PieceType.Kiraly, true,  7, 0); // h1
        Place(b, PieceType.Gyalog, true,  4, 3); // e4
        Place(b, PieceType.Futo,   true,  5, 4); // f5
        Place(b, PieceType.Kiraly, false, 4, 5); // e6
        RunTest(new ChessAITestCase { Description="T75", WhiteToMove=true,
            ExpectedFromCol=7, ExpectedFromRow=0, ExpectedToCol=6, ExpectedToRow=1 }, b);
    }
}
