using System.Collections.Generic;

/// <summary>
/// Egy versenyzo adatmodell – lehet ember vagy gep altal vezerelt.
/// A jatek inditasakor jon letre minden versenyzohöz egy peldany.
/// Design.md: cd-ai (ownedPieces, goldAmount, difficultyLevel)
/// </summary>
[System.Serializable]
public class Competitor
{
    public enum ControlType    { Human, AI }
    public enum DifficultyLevel { Easy = 0, Medium = 1, Hard = 2 }

    // ── Identitas ──────────────────────────────────────────────────────────
    public string      name;
    public int         id;
    public ControlType control;

    // Nehezsegi szint – csak AI versenyzoknel ertelmes
    public DifficultyLevel difficulty = DifficultyLevel.Medium;

    // ── Jatekallpot ───────────────────────────────────────────────────────
    public int                  gold;
    public List<ChessPieceData> ownedPieces = new List<ChessPieceData>();

    // Pontok (verseny fazishoz)
    public int wins;
    public int losses;
    public int draws;
    public int points => wins * 2 + draws; // gyozelem=2pt, dontetlen=1pt

    // ── Konstruktor ───────────────────────────────────────────────────────
    public Competitor(int id, string name, ControlType control,
                      int startingGold = 10,
                      DifficultyLevel difficulty = DifficultyLevel.Medium)
    {
        this.id         = id;
        this.name       = name;
        this.control    = control;
        this.gold       = startingGold;
        this.difficulty = difficulty;
    }

    public bool IsHuman => control == ControlType.Human;
    public bool IsAI    => control == ControlType.AI;

    /// <summary>Visszaadja a Kiraly adatat (minden versenyzo kezdi eggyel).</summary>
    public static ChessPieceData CreateKiraly()
        => new ChessPieceData(PieceType.Kiraly, "Kiraly", 0);
}
