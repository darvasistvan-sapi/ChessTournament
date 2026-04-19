using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Singleton – tárolja az aktuális játékmenet globális állapotát:
/// versenyzők listája, fázis adatok.
/// A játék indításakor (SinglePlayerSettingsPanel.OnStartGameClicked) töltődik fel.
/// </summary>
public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    // ── Beállítások ───────────────────────────────────────────────────────
    public int CollectionPhaseLength  { get; private set; }
    public int TournamentPhaseLength  { get; private set; }
    public int TimeLimitSeconds       { get; private set; }

    // ── Versenyzők ────────────────────────────────────────────────────────
    public IReadOnlyList<Competitor> Competitors => competitors;
    private List<Competitor> competitors = new List<Competitor>();

    // ── Fázis állapot ─────────────────────────────────────────────────────
    public int CurrentRound { get; private set; } = 0;

    // ── Lifecycle ─────────────────────────────────────────────────────────
private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>Instance lekérése – ha még nincs, automatikusan létrehozza.</summary>
    public static GameSession Get()
    {
        if (Instance == null)
        {
            var go = new UnityEngine.GameObject("GameSession");
            go.AddComponent<GameSession>(); // Awake beállítja az Instance-t
        }
        return Instance;
    }

    // ── Init ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Létrehozza a versenyzőket és beállítja a játék paramétereit.
    /// Az első versenyző mindig az emberi játékos, a többi gép.
    /// Minden versenyző kap 1 Királyt és 3 aranyat induláskor.
    /// </summary>
    public void InitSinglePlayer(
        int totalPlayers,
        int collectionPhaseLength,
        int timeLimitSeconds,
        int humanCount = 1)
    {
        CollectionPhaseLength = collectionPhaseLength;
        TimeLimitSeconds      = timeLimitSeconds;
        CurrentRound          = 0;
        competitors.Clear();
        _playedPairs.Clear();
        TournamentPhaseLength = Mathf.Max(1, Mathf.CeilToInt(1.1f * Mathf.Log(Mathf.Max(2, totalPlayers), 2f)));

        for (int i = 0; i < totalPlayers; i++)
        {
            var ctype = (i < humanCount)
                ? Competitor.ControlType.Human
                : Competitor.ControlType.AI;

            string cname = (ctype == Competitor.ControlType.Human)
                ? "Játékos"
                : $"Gép {i}";

            var c = new Competitor(i, cname, ctype, startingGold: 10);

            // Minden versenyző kezd egy Királlyal (e1-szerű középső pozíció)
            var kiraly = Competitor.CreateKiraly();
            kiraly.col = 4;
            kiraly.row = 0;
            c.ownedPieces.Add(kiraly);

            competitors.Add(c);
        }

        Debug.Log($"[GameSession] {totalPlayers} versenyző létrehozva " +
                  $"({humanCount} ember, {totalPlayers - humanCount} gép). " +
                  $"Gyűjtési fázis: {collectionPhaseLength} kör.");
    }

    // ── Arany kezelés ─────────────────────────────────────────────────────

    /// <summary>Arany hozzáadása egy versenyzőhöz (parti jutalom).</summary>
    public void AddGold(int competitorId, int amount)
    {
        var c = GetById(competitorId);
        if (c != null) c.gold += amount;
    }

    /// <summary>Emberi játékos versenyzője (id=0).</summary>
    public Competitor HumanPlayer => competitors.Count > 0 ? competitors[0] : null;

    public Competitor GetById(int id)
    {
        foreach (var c in competitors)
            if (c.id == id) return c;
        return null;
    }

    public List<Competitor> GetAllAI()
    {
        var list = new List<Competitor>();
        foreach (var c in competitors)
            if (c.IsAI) list.Add(c);
        return list;
    }

    // ── Kör kezelés ───────────────────────────────────────────────────────
    public void AdvanceRound() => CurrentRound++;

    // ── Párosítás ─────────────────────────────────────────────────────────

    /// <summary>Az aktuális kör párosításai: (white, black) párok listája.</summary>
    private List<(Competitor white, Competitor black)> _currentPairings
        = new List<(Competitor, Competitor)>();

    /// <summary>Verseny fázisban már lejátszott párok (rematch elkerüléshez).</summary>
    private HashSet<(int, int)> _playedPairs = new HashSet<(int, int)>();

    private static (int, int) PairKey(int a, int b) => a < b ? (a, b) : (b, a);

    /// <summary>
    /// Generál véletlenszerű párosításokat az összes versenyzőből.
    /// Páratlan szám esetén az utolsó versenyzőnek bye (nem játszik).
    /// Gyűjtési fázishoz használatos.
    /// </summary>
    public void GeneratePairings()
    {
        _currentPairings.Clear();

        var shuffled = new List<Competitor>(competitors);
        // Fisher-Yates keverés
        for (int i = shuffled.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            var tmp = shuffled[i]; shuffled[i] = shuffled[j]; shuffled[j] = tmp;
        }

        for (int i = 0; i + 1 < shuffled.Count; i += 2)
            _currentPairings.Add((shuffled[i], shuffled[i + 1]));

        Debug.Log($"[GameSession] {_currentPairings.Count} véletlenszerű páros generálva (kör {CurrentRound}).");
    }

    /// <summary>
    /// Swiss rendszerű párosítás a verseny fázishoz:
    /// pontszám szerint sorrendbe rendezi a versenyzőket, egymáshoz közel lévő
    /// pontszámú versenyzőket párosítja össze, kerüli az ismétléseket.
    /// </summary>
    public void GenerateTournamentPairings()
    {
        _currentPairings.Clear();

        // Véletlenszerű keverés a pontegyenlők véletlenszerű sorrendjéhez
        var sorted = new List<Competitor>(competitors);
        for (int i = sorted.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            var tmp = sorted[i]; sorted[i] = sorted[j]; sorted[j] = tmp;
        }
        // Stabil rendezés pontszám szerint csökkenő sorrendben
        sorted.Sort((a, b) => b.points.CompareTo(a.points));

        var unpaired = new List<Competitor>(sorted);

        while (unpaired.Count >= 2)
        {
            var first = unpaired[0];
            unpaired.RemoveAt(0);

            // Legközelebbi pontszámú ellenfél keresése akit még nem játszott
            int chosenIdx = -1;
            for (int i = 0; i < unpaired.Count; i++)
            {
                if (!_playedPairs.Contains(PairKey(first.id, unpaired[i].id)))
                {
                    chosenIdx = i;
                    break;
                }
            }

            // Ha mindenki ellen már játszott, az első szabad ellenféllel párosítjuk
            if (chosenIdx < 0) chosenIdx = 0;

            var second = unpaired[chosenIdx];
            unpaired.RemoveAt(chosenIdx);

            _currentPairings.Add((first, second));
            _playedPairs.Add(PairKey(first.id, second.id));
        }

        Debug.Log($"[GameSession] {_currentPairings.Count} Swiss páros generálva (kör {CurrentRound}).");
    }

    /// <summary>
    /// Megkeresi az emberi játékos párosítását (ha van).
    /// null ha az embernek bye van (páratlan versenyzőszám).
    /// </summary>
    public Competitor GetHumanOpponent()
    {
        var human = HumanPlayer;
        if (human == null) return null;

        foreach (var (w, b) in _currentPairings)
        {
            if (w == human) return b;
            if (b == human) return w;
        }
        return null; // bye
    }

    /// <summary>
    /// Szimulálja az összes AI vs AI meccset.
    /// Az eredményt a figurák összpontértéke alapján random dönti el.
    /// Aranyat is oszt gyűjtő fázisban.
    /// </summary>
    public void SimulateAIMatches()
    {
        var human = HumanPlayer;
        bool isCollection = CurrentRound < CollectionPhaseLength;

        foreach (var (white, black) in _currentPairings)
        {
            // Emberi játékos meccsét nem szimuláljuk
            if (white == human || black == human) continue;

            int whiteValue = TotalPieceValue(white);
            int blackValue = TotalPieceValue(black);
            int total = whiteValue + blackValue;

            // Döntetlen esélye kb 20%
            float roll = UnityEngine.Random.Range(0f, 1f);
            if (roll < 0.2f)
            {
                // Döntetlen
                white.draws++;
                black.draws++;
                if (isCollection) { white.gold += 2; black.gold += 2; }
                Debug.Log($"[GameSession] AI meccs: {white.name} vs {black.name} → Döntetlen");
            }
            else
            {
                // Győztes: nagyobb figuraérték = nagyobb esély
                float whiteChance = total > 0 ? (float)whiteValue / total : 0.5f;
                bool whiteWins = UnityEngine.Random.Range(0f, 1f) < whiteChance;

                Competitor winner = whiteWins ? white : black;
                Competitor loser  = whiteWins ? black : white;
                winner.wins++;
                loser.losses++;
                if (isCollection) { winner.gold += 3; loser.gold += 1; }
                Debug.Log($"[GameSession] AI meccs: {white.name} vs {black.name} → {winner.name} nyert");
            }
        }
    }

    /// <summary>Egy versenyző figuráinak összpontértéke (ár alapján).</summary>
    private static int TotalPieceValue(Competitor c)
    {
        int total = 0;
        foreach (var p in c.ownedPieces)
            total += p.price;
        return total;
    }
}
