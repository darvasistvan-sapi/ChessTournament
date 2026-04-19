using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Gep altal vezerelt versenyzo vasarlasi logikaja.
/// Design.md: cd-ai – BuyPiecesAutomatically(), ChooseStartingPositions()
///
/// STRATEGIA (nehezsegenként):
///
///   Easy:
///     - Mindig a legolcsobb elerheto figurát veszi (Gyalog).
///     - Nem optimalizal, veletlenszeru kezdo poziciok.
///
///   Medium:
///     - Ertek-per-arany arany alapjan valaszt (legjobb hatekonysagu figura).
///     - A kiralyn kivul barmit megvehet.
///     - Veletlenszeru pozicio kiossztas.
///
///   Hard:
///     - Teljes budzset-optimalizalas: a maximalis materialerteket vásárolja meg.
///     - Greedy knapsack kozelites: legjobb ertekek eloszor.
///     - Poziciok tudatosan allnak be: kiraly hattal, tamado figurak elorehozva.
///
/// UR-BP-7: Minden parti utan az AI automatikusan vasarol es poziciokat valaszt.
/// </summary>
public class AiPurchaseController
{
    private readonly Competitor _competitor;
    private const int MaxBoardSlots = 16; // 2 sor x 8 oszlop

    // Figura ertekek centigyalogban (anyagi ertek / ar arany)
    // Hatekonysagi sorrend Medium AI szamara: legjobb ertek/ar arany
    private static readonly (PieceType type, int value, int price)[] PieceStats =
    {
        // type,             materialValue, price
        (PieceType.Huzer,   1400, 14),  // 100.0 ertek/arany
        (PieceType.Vezer,    900,  9),  // 100.0
        (PieceType.Hustya,   820,  8),  // 102.5 – legjobb hatekonysag
        (PieceType.Fuszar,   640,  6),  // 106.7
        (PieceType.Bastya,   500,  5),  // 100.0
        (PieceType.Furaly,   390,  4),  //  97.5
        (PieceType.Futo,     330,  3),  // 110.0 – magas hatekonysag
        (PieceType.Huszar,   320,  3),  // 106.7
        (PieceType.Gyaraly,  220,  2),  // 110.0
        (PieceType.Gyalog,   100,  1),  // 100.0
    };

    public AiPurchaseController(Competitor competitor)
    {
        _competitor = competitor;
    }

    // ── Fo belepeesi pont ────────────────────────────────────────────────

    /// <summary>
    /// Elvegzi a teljes vasarlasi fazist es pozicio-kiosztast a versenyzo neveben.
    /// UR-BP-7: minden parti utan hivodik az AI versenyzoknel.
    /// </summary>
    public List<ChessPieceData> BuyPieces()
    {
        var bought = new List<ChessPieceData>();
        int availableSlots = MaxBoardSlots - _competitor.ownedPieces.Count;

        if (availableSlots <= 0 || _competitor.gold <= 0)
        {
            ChooseStartingPositions();
            return bought;
        }

        switch (_competitor.difficulty)
        {
            case Competitor.DifficultyLevel.Easy:
                BuyEasy(bought, availableSlots);
                break;
            case Competitor.DifficultyLevel.Medium:
                BuyMedium(bought, availableSlots);
                break;
            case Competitor.DifficultyLevel.Hard:
                BuyHard(bought, availableSlots);
                break;
        }

        ChooseStartingPositions();
        return bought;
    }

    // ── Easy: olcso figurák közül véletlenszerűen ──────────────────────

    private void BuyEasy(List<ChessPieceData> bought, int slots)
    {
        int iterations = 0;
        while (_competitor.gold >= 1 && slots > 0 && iterations++ < 50)
        {
            // Megfizethető olcsó figurák (ár <= 3)
            var affordable = new List<(PieceType type, int value, int price)>();
            foreach (var ps in PieceStats)
                if (ps.price <= _competitor.gold && ps.price <= 3)
                    affordable.Add(ps);
            if (affordable.Count == 0) break;

            var pick = affordable[Random.Range(0, affordable.Count)];
            AddPiece(bought, CreatePiece(pick.type, TypeName(pick.type), pick.price));
            slots--;
        }
    }

    // ── Medium: top megfizethető figurák közül véletlenszerűen ────

    private void BuyMedium(List<ChessPieceData> bought, int slots)
    {
        int iterations = 0;
        while (_competitor.gold > 0 && slots > 0 && iterations++ < 50)
        {
            // Megfizethető figurák hatékonyság szerint rendezve
            var affordable = new List<(PieceType type, int value, int price, float ratio)>();
            foreach (var ps in PieceStats)
                if (ps.price <= _competitor.gold)
                    affordable.Add((ps.type, ps.value, ps.price, (float)ps.value / ps.price));

            // Ha nincs megfizethető, próbáljunk eladni olcsó figurát drágábbért
            if (affordable.Count == 0)
            {
                if (!TrySellForUpgrade(bought, ref slots)) break;
                continue;
            }

            affordable.Sort((a, b) => b.ratio.CompareTo(a.ratio));
            // Top 3 közül véletlenszerűen
            int topN = Mathf.Min(3, affordable.Count);
            var pick = affordable[Random.Range(0, topN)];
            AddPiece(bought, CreatePiece(pick.type, TypeName(pick.type), pick.price));
            slots--;
        }
    }

    // ── Hard: legjobb figurák közül véletlenszerűen ──────────────────────

    private void BuyHard(List<ChessPieceData> bought, int slots)
    {
        int remaining = _competitor.gold;
        int iterations = 0;
        while (remaining > 0 && slots > 0 && iterations++ < 50)
        {
            // Megfizethető figurák érték szerint rendezve
            var affordable = new List<(PieceType type, int value, int price)>();
            foreach (var ps in PieceStats)
                if (ps.price <= remaining)
                    affordable.Add(ps);

            // Ha nincs megfizethető, próbáljunk eladni olcsó figurát drágábbért
            if (affordable.Count == 0)
            {
                if (!TrySellForUpgrade(bought, ref slots)) break;
                remaining = _competitor.gold;
                continue;
            }

            // Top 2 közül véletlenszerűen (a lista már érték-csökkenő)
            int topN = Mathf.Min(2, affordable.Count);
            var pick = affordable[Random.Range(0, topN)];

            var piece = CreatePiece(pick.type, TypeName(pick.type), pick.price);
            _competitor.gold -= pick.price;
            remaining -= pick.price;
            _competitor.ownedPieces.Add(piece);
            bought.Add(piece);
            slots--;
        }

        return;
    }

    // ── Segedek ───────────────────────────────────────────────────────────

    /// <summary>
    /// Megpróbálja eladni a legolcsóbb (nem Király) figurát, hogy drágábbat vehessen.
    /// 30% eséllyel próbálkozik, hogy ne legyen túl agresszív.
    /// Visszaadja, hogy sikerült-e az eladás.
    /// </summary>
    private bool TrySellForUpgrade(List<ChessPieceData> bought, ref int slots)
    {
        // 30% eséllyel próbálkozik eladással
        if (Random.value > 0.3f) return false;

        // Legolcsóbb nem-Király figura keresése
        ChessPieceData cheapest = null;
        int cheapestPrice = int.MaxValue;
        foreach (var p in _competitor.ownedPieces)
        {
            if (p.type == PieceType.Kiraly) continue;
            int price = GetPiecePrice(p.type);
            if (price < cheapestPrice)
            {
                cheapestPrice = price;
                cheapest = p;
            }
        }

        if (cheapest == null) return false;

        // Csak akkor adjuk el, ha az eladás után drágább figurát tudnánk venni
        int goldAfterSell = _competitor.gold + cheapestPrice;
        bool canBuyBetter = false;
        foreach (var ps in PieceStats)
        {
            if (ps.price <= goldAfterSell && ps.value > GetPieceValue(cheapest.type))
            {
                canBuyBetter = true;
                break;
            }
        }
        if (!canBuyBetter) return false;

        // Eladás végrehajtása
        _competitor.ownedPieces.Remove(cheapest);
        _competitor.gold += cheapestPrice;
        slots++; // Felszabadult egy hely
        return true;
    }

    private static int GetPiecePrice(PieceType t)
    {
        foreach (var ps in PieceStats)
            if (ps.type == t) return ps.price;
        return 1;
    }

    private static int GetPieceValue(PieceType t)
    {
        foreach (var ps in PieceStats)
            if (ps.type == t) return ps.value;
        return 100;
    }

    private void AddPiece(List<ChessPieceData> bought, ChessPieceData piece)
    {
        _competitor.gold -= piece.price;
        _competitor.ownedPieces.Add(piece);
        bought.Add(piece);
    }

    private static ChessPieceData CreatePiece(PieceType type, string displayName, int price)
    {
        // Clone a katalogusbol ha letezik, kulonben uj
        foreach (var cat in ChessPieceData.Catalogue)
            if (cat.type == type)
                return cat.Clone();
        return new ChessPieceData(type, displayName, price);
    }

    private static string TypeName(PieceType t) => t switch
    {
        PieceType.Gyalog  => "Gyalog",
        PieceType.Gyaraly => "Gyaraly",
        PieceType.Futo    => "Futo",
        PieceType.Huszar  => "Huszar",
        PieceType.Furaly  => "Furaly",
        PieceType.Bastya  => "Bastya",
        PieceType.Fuszar  => "Fuszar",
        PieceType.Hustya  => "Hustya",
        PieceType.Vezer   => "Vezer",
        PieceType.Huzer   => "Huzer",
        _                 => "Gyalog",
    };

    // ── Kezdo poziciok ────────────────────────────────────────────────────

    /// <summary>
    /// Kiosztja a figurakat az elso ket sorba.
    ///
    ///   Easy / Medium: veletlenszeru sorrendben az ures mezokre.
    ///   Hard:
    ///     - Kiraly kozepre (d1 vagy e1) marad ha ott van, ha nem, meg ott van.
    ///     - Ero-figurak (Vezer, Huzer, Hustya, Fuszar) az 1. sorba kerulnek.
    ///     - Gyalogok / kisebb figurak a 2. sorba.
    ///
    /// Design.md: cd-ai ChooseStartingPositions()
    /// </summary>
    private void ChooseStartingPositions()
    {
        bool[,] occupied = new bool[8, 2];

        // Rogzitjuk a mar pozicionalt figurakat
        foreach (var p in _competitor.ownedPieces)
            if (p.col >= 0 && p.row >= 0 && p.col < 8 && p.row < 2)
                occupied[p.col, p.row] = true;

        // Szabad helyek listaja
        var freeSlots = new List<(int col, int row)>(16);
        for (int row = 0; row < 2; row++)
            for (int col = 0; col < 8; col++)
                if (!occupied[col, row])
                    freeSlots.Add((col, row));

        if (_competitor.difficulty == Competitor.DifficultyLevel.Hard)
        {
            PlaceHard(freeSlots);
        }
        else
        {
            PlaceRandom(freeSlots);
        }
    }

    private void PlaceRandom(List<(int col, int row)> freeSlots)
    {
        // Fisher-Yates kever
        for (int i = freeSlots.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            var tmp = freeSlots[i];
            freeSlots[i] = freeSlots[j];
            freeSlots[j] = tmp;
        }

        int idx = 0;
        foreach (var p in _competitor.ownedPieces)
        {
            if (p.col >= 0 && p.row >= 0) continue;
            if (idx >= freeSlots.Count) break;
            p.col = freeSlots[idx].col;
            p.row = freeSlots[idx].row;
            idx++;
        }
    }

    private void PlaceHard(List<(int col, int row)> freeSlots)
    {
        // Ero-figurak: elso sorba (row=0), gyalogfele figurak masodik sorba (row=1)
        var row0 = new List<(int col, int row)>();
        var row1 = new List<(int col, int row)>();
        foreach (var s in freeSlots)
            if (s.row == 0) row0.Add(s);
            else            row1.Add(s);

        // Rendezetlen figurak ket kategoriaba: ero es gyenge
        var strong = new List<ChessPieceData>();
        var weak   = new List<ChessPieceData>();
        foreach (var p in _competitor.ownedPieces)
        {
            if (p.col >= 0 && p.row >= 0) continue; // mar pozicionalt
            bool isStrong = p.type == PieceType.Vezer  || p.type == PieceType.Huzer
                         || p.type == PieceType.Hustya || p.type == PieceType.Fuszar
                         || p.type == PieceType.Bastya  || p.type == PieceType.Furaly;
            if (isStrong) strong.Add(p);
            else          weak.Add(p);
        }

        // Ero figurak -> row0, gyengek -> row1 (ha elfogy az egyik sor, atcsusztatjuk)
        void Place(List<ChessPieceData> pieces, List<(int col, int row)> preferred,
                   List<(int col, int row)> fallback)
        {
            int pi = 0, fi = 0;
            foreach (var p in pieces)
            {
                if (pi < preferred.Count)
                {
                    p.col = preferred[pi].col;
                    p.row = preferred[pi].row;
                    pi++;
                }
                else if (fi < fallback.Count)
                {
                    p.col = fallback[fi].col;
                    p.row = fallback[fi].row;
                    fi++;
                }
            }
        }

        Place(strong, row0, row1);
        Place(weak,   row1, row0);
    }
}
