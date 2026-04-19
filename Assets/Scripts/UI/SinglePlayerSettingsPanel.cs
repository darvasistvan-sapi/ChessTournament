using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Egy játékos játék beállítások panel.
/// Validációs logika az összes UR-SP-* és UR-SP-SB-* követelmény alapján.
/// </summary>
public class SinglePlayerSettingsPanel : MonoBehaviour
{
    [Header("Inputs")]
    public TMP_InputField playerCountInput;
    public TMP_InputField collectionPhaseLengthInput;
    public TMP_InputField timeLimitHoursInput;
    public TMP_InputField timeLimitMinutesInput;
    public TMP_InputField timeLimitSecondsInput;

    [Header("UI")]
    public Button startGameButton;

    private int playerCount;
    private int collectionPhaseLength;
    private int timeLimitHours;
    private int timeLimitMinutes;
    private int timeLimitSeconds;

    // ── Lifecycle ──────────────────────────────────────────────────────────

    private void OnEnable()
    {
        SetDefaults();
        SubscribeEvents();
        UpdateStartButtonState();
    }

    private void OnDisable() => UnsubscribeEvents();

    // ── Setup ──────────────────────────────────────────────────────────────

    private void SetDefaults()
    {
        if (playerCountInput           != null) playerCountInput.text           = "20";
        if (collectionPhaseLengthInput != null) collectionPhaseLengthInput.text = "20";
        if (timeLimitHoursInput        != null) timeLimitHoursInput.text        = "0";
        if (timeLimitMinutesInput      != null) timeLimitMinutesInput.text      = "15";
        if (timeLimitSecondsInput      != null) timeLimitSecondsInput.text      = "0";

        playerCount           = 20;
        collectionPhaseLength = 20;
        timeLimitHours        = 0;
        timeLimitMinutes      = 15;
        timeLimitSeconds      = 0;
    }

    private void SubscribeEvents()
    {
        if (playerCountInput           != null) playerCountInput.onEndEdit.AddListener(OnPlayerCountEndEdit);
        if (collectionPhaseLengthInput != null) collectionPhaseLengthInput.onEndEdit.AddListener(OnCollectionPhaseLengthEndEdit);
        if (timeLimitHoursInput        != null) timeLimitHoursInput.onEndEdit.AddListener(OnTimeLimitEndEdit);
        if (timeLimitMinutesInput      != null) timeLimitMinutesInput.onEndEdit.AddListener(OnTimeLimitEndEdit);
        if (timeLimitSecondsInput      != null) timeLimitSecondsInput.onEndEdit.AddListener(OnTimeLimitEndEdit);
    }

    private void UnsubscribeEvents()
    {
        if (playerCountInput           != null) playerCountInput.onEndEdit.RemoveListener(OnPlayerCountEndEdit);
        if (collectionPhaseLengthInput != null) collectionPhaseLengthInput.onEndEdit.RemoveListener(OnCollectionPhaseLengthEndEdit);
        if (timeLimitHoursInput        != null) timeLimitHoursInput.onEndEdit.RemoveListener(OnTimeLimitEndEdit);
        if (timeLimitMinutesInput      != null) timeLimitMinutesInput.onEndEdit.RemoveListener(OnTimeLimitEndEdit);
        if (timeLimitSecondsInput      != null) timeLimitSecondsInput.onEndEdit.RemoveListener(OnTimeLimitEndEdit);
    }

    // ── Validáció ──────────────────────────────────────────────────────────

    private void OnPlayerCountEndEdit(string value)
    {
        if (!int.TryParse(value, out playerCount)) { playerCount = 20; }
        if (playerCount <= 0)   playerCount = 2;
        if (playerCount > 200)  playerCount = 200;
        if (playerCount % 2 != 0) playerCount += 1;
        if (playerCountInput != null) playerCountInput.text = playerCount.ToString();
        UpdateStartButtonState();
    }

    private void OnCollectionPhaseLengthEndEdit(string value)
    {
        if (!int.TryParse(value, out collectionPhaseLength)) { collectionPhaseLength = 20; }
        if (collectionPhaseLength <= 0) collectionPhaseLength = 1;
        if (collectionPhaseLength > 40) collectionPhaseLength = 40;
        if (collectionPhaseLengthInput != null) collectionPhaseLengthInput.text = collectionPhaseLength.ToString();
        UpdateStartButtonState();
    }

    private void OnTimeLimitEndEdit(string _)
    {
        if (!int.TryParse(timeLimitHoursInput?.text   ?? "0", out timeLimitHours))   timeLimitHours   = 0;
        if (!int.TryParse(timeLimitMinutesInput?.text ?? "0", out timeLimitMinutes)) timeLimitMinutes = 0;
        if (!int.TryParse(timeLimitSecondsInput?.text ?? "0", out timeLimitSeconds)) timeLimitSeconds = 0;

        timeLimitHours   = Mathf.Clamp(timeLimitHours,   0, 59);
        timeLimitMinutes = Mathf.Clamp(timeLimitMinutes, 0, 59);
        timeLimitSeconds = Mathf.Clamp(timeLimitSeconds, 0, 59);

        if (timeLimitHours == 0 && timeLimitMinutes == 0 && timeLimitSeconds == 0)
            timeLimitMinutes = 1;

        if (timeLimitHoursInput   != null) timeLimitHoursInput.text   = timeLimitHours.ToString();
        if (timeLimitMinutesInput != null) timeLimitMinutesInput.text = timeLimitMinutes.ToString();
        if (timeLimitSecondsInput != null) timeLimitSecondsInput.text = timeLimitSeconds.ToString();

        UpdateStartButtonState();
    }

    public void UpdateStartButtonState()
    {
        if (startGameButton == null) return;
        startGameButton.interactable = IsPlayerCountValid()
                                    && IsCollectionPhaseLengthValid()
                                    && IsTimeLimitValid();
    }

    private bool IsPlayerCountValid()
    {
        if (!int.TryParse(playerCountInput?.text ?? "", out int v)) return false;
        return v > 0 && v <= 200 && v % 2 == 0;
    }

    private bool IsCollectionPhaseLengthValid()
    {
        if (!int.TryParse(collectionPhaseLengthInput?.text ?? "", out int v)) return false;
        return v > 0 && v <= 40;
    }

    private bool IsTimeLimitValid()
    {
        if (!int.TryParse(timeLimitHoursInput?.text   ?? "", out int h)) return false;
        if (!int.TryParse(timeLimitMinutesInput?.text ?? "", out int m)) return false;
        if (!int.TryParse(timeLimitSecondsInput?.text ?? "", out int s)) return false;
        return h >= 0 && h <= 60 && m >= 0 && m <= 60 && s >= 0 && s <= 60;
    }

    // ── Akciók ─────────────────────────────────────────────────────────────

public void OnStartGameClicked()
    {
        Debug.Log($"[SinglePlayerSettings] Játék indul: versenyzők={playerCount}, " +
                  $"gyűjtési fázis={collectionPhaseLength}, időlimit={timeLimitHours}:{timeLimitMinutes:D2}:{timeLimitSeconds:D2}");

        int totalTimeSec = timeLimitHours * 3600 + timeLimitMinutes * 60 + timeLimitSeconds;

        // GameSession biztosan létezik
        if (GameSession.Instance == null)
        {
            var go = new GameObject("GameSession");
            go.AddComponent<GameSession>();
            DontDestroyOnLoad(go);
        }
        var session = GameSession.Instance;
        if (session == null)
        {
            Debug.LogError("[SinglePlayerSettings] GameSession.Instance még mindig null!");
            return;
        }

        session.InitSinglePlayer(
            totalPlayers: playerCount,
            collectionPhaseLength: collectionPhaseLength,
            timeLimitSeconds: totalTimeSec,
            humanCount: 1
        );

        foreach (var ai in session.GetAllAI())
        {
            var aiCtrl = new AiPurchaseController(ai);
            aiCtrl.BuyPieces();
        }

        var human = session.HumanPlayer;
        PanelManager.Instance.GoToPurchasePanel(
            gold: human.gold,
            completedPurchases: 0,
            targetPurchases: collectionPhaseLength,
            startingPieces: human.ownedPieces
        );
    }

    public void OnBackToMenu() => PanelManager.Instance.GoToMainMenu();
}
