using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Több játékos játék beállítások panel.
/// Validációs logika az összes UR-MP-* és UR-MP-SB-* követelmény alapján.
/// </summary>
public class MultiplayerSettingsPanel : MonoBehaviour
{
    [Header("Inputs")]
    public TMP_InputField gameNameInput;
    public TMP_InputField playerCountInput;
    public TMP_InputField collectionPhaseLengthInput;
    public TMP_InputField timeLimitHoursInput;
    public TMP_InputField timeLimitMinutesInput;
    public TMP_InputField timeLimitSecondsInput;

    [Header("UI")]
    public Transform playerListContainer;
    public Button startGameButton;

    // Parsed values
    private string gameName = "";
    private int playerCount;
    private int collectionPhaseLength;
    private int timeLimitHours;
    private int timeLimitMinutes;
    private int timeLimitSeconds;
    private List<string> connectedPlayers = new List<string>();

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
        if (gameNameInput             != null) gameNameInput.text             = "";
        // UR-MP-PC-3: alapértelmezett 20
        if (playerCountInput          != null) playerCountInput.text          = "20";
        // UR-MP-BPL-3: alapértelmezett 20
        if (collectionPhaseLengthInput!= null) collectionPhaseLengthInput.text= "20";
        // UR-MP-TL-4: alapértelmezett 0ó 15p 0mp
        if (timeLimitHoursInput       != null) timeLimitHoursInput.text       = "0";
        if (timeLimitMinutesInput     != null) timeLimitMinutesInput.text     = "15";
        if (timeLimitSecondsInput     != null) timeLimitSecondsInput.text     = "0";

        gameName                = "";
        playerCount             = 20;
        collectionPhaseLength   = 20;
        timeLimitHours          = 0;
        timeLimitMinutes        = 15;
        timeLimitSeconds        = 0;
    }

    private void SubscribeEvents()
    {
        if (gameNameInput             != null) gameNameInput.onEndEdit.AddListener(OnGameNameEndEdit);
        if (playerCountInput          != null) playerCountInput.onEndEdit.AddListener(OnPlayerCountEndEdit);
        if (collectionPhaseLengthInput!= null) collectionPhaseLengthInput.onEndEdit.AddListener(OnCollectionPhaseLengthEndEdit);
        if (timeLimitHoursInput       != null) timeLimitHoursInput.onEndEdit.AddListener(OnTimeLimitEndEdit);
        if (timeLimitMinutesInput     != null) timeLimitMinutesInput.onEndEdit.AddListener(OnTimeLimitEndEdit);
        if (timeLimitSecondsInput     != null) timeLimitSecondsInput.onEndEdit.AddListener(OnTimeLimitEndEdit);
    }

    private void UnsubscribeEvents()
    {
        if (gameNameInput             != null) gameNameInput.onEndEdit.RemoveListener(OnGameNameEndEdit);
        if (playerCountInput          != null) playerCountInput.onEndEdit.RemoveListener(OnPlayerCountEndEdit);
        if (collectionPhaseLengthInput!= null) collectionPhaseLengthInput.onEndEdit.RemoveListener(OnCollectionPhaseLengthEndEdit);
        if (timeLimitHoursInput       != null) timeLimitHoursInput.onEndEdit.RemoveListener(OnTimeLimitEndEdit);
        if (timeLimitMinutesInput     != null) timeLimitMinutesInput.onEndEdit.RemoveListener(OnTimeLimitEndEdit);
        if (timeLimitSecondsInput     != null) timeLimitSecondsInput.onEndEdit.RemoveListener(OnTimeLimitEndEdit);
    }

    // ── Validation callbacks ───────────────────────────────────────────────

    public void ValidateGameName()        => OnGameNameEndEdit(gameNameInput?.text ?? "");
    public void ValidatePlayerLimit()     => OnPlayerCountEndEdit(playerCountInput?.text ?? "");
    public void ValidateCollectionPhaseLength() => OnCollectionPhaseLengthEndEdit(collectionPhaseLengthInput?.text ?? "");
    public void ValidateTimeLimit()       => OnTimeLimitEndEdit("");

    private void OnGameNameEndEdit(string value)
    {
        // UR-MP-GN-2: max 50 karakter levágása
        gameName = value.Length > 50 ? value.Substring(0, 50) : value;
        if (gameNameInput != null) gameNameInput.text = gameName;
        UpdateStartButtonState();
    }

    private void OnPlayerCountEndEdit(string value)
    {
        // UR-MP-PC-2: csak szám
        if (!int.TryParse(value, out playerCount))
        {
            playerCount = 20;
            if (playerCountInput != null) playerCountInput.text = playerCount.ToString();
            UpdateStartButtonState();
            return;
        }

        // UR-MP-PC-5: 0 → 2
        if (playerCount <= 0)
            playerCount = 2;

        // UR-MP-PC-6: > 200 → 200
        if (playerCount > 200)
            playerCount = 200;

        // UR-MP-PC-4: páratlan → +1
        if (playerCount % 2 != 0)
            playerCount += 1;

        if (playerCountInput != null) playerCountInput.text = playerCount.ToString();
        UpdateStartButtonState();
    }

    private void OnCollectionPhaseLengthEndEdit(string value)
    {
        // UR-MP-BPL-2: csak szám
        if (!int.TryParse(value, out collectionPhaseLength))
        {
            collectionPhaseLength = 20;
            if (collectionPhaseLengthInput != null) collectionPhaseLengthInput.text = collectionPhaseLength.ToString();
            UpdateStartButtonState();
            return;
        }

        // UR-MP-BPL-4: 0 → 1
        if (collectionPhaseLength <= 0)
            collectionPhaseLength = 1;

        // UR-MP-BPL-5: > 40 → 40
        if (collectionPhaseLength > 40)
            collectionPhaseLength = 40;

        if (collectionPhaseLengthInput != null) collectionPhaseLengthInput.text = collectionPhaseLength.ToString();
        UpdateStartButtonState();
    }

    private void OnTimeLimitEndEdit(string _)
    {
        // UR-MP-TL-3 + UR-MP-TL-6
        if (!int.TryParse(timeLimitHoursInput?.text   ?? "0", out timeLimitHours))   timeLimitHours   = 0;
        if (!int.TryParse(timeLimitMinutesInput?.text ?? "0", out timeLimitMinutes)) timeLimitMinutes = 0;
        if (!int.TryParse(timeLimitSecondsInput?.text ?? "0", out timeLimitSeconds)) timeLimitSeconds = 0;

        timeLimitHours   = Mathf.Clamp(timeLimitHours,   0, 59);
        timeLimitMinutes = Mathf.Clamp(timeLimitMinutes, 0, 59);
        timeLimitSeconds = Mathf.Clamp(timeLimitSeconds, 0, 59);

        // UR-MP-TL-5: mindhárom 0 → perc = 1
        if (timeLimitHours == 0 && timeLimitMinutes == 0 && timeLimitSeconds == 0)
            timeLimitMinutes = 1;

        if (timeLimitHoursInput   != null) timeLimitHoursInput.text   = timeLimitHours.ToString();
        if (timeLimitMinutesInput != null) timeLimitMinutesInput.text = timeLimitMinutes.ToString();
        if (timeLimitSecondsInput != null) timeLimitSecondsInput.text = timeLimitSeconds.ToString();

        UpdateStartButtonState();
    }

    // ── Start button state ─────────────────────────────────────────────────

    public void UpdateStartButtonState()
    {
        if (startGameButton == null) return;

        bool valid = IsGameNameValid()
                  && IsPlayerCountValid()
                  && IsCollectionPhaseLengthValid()
                  && IsTimeLimitValid();

        startGameButton.interactable = valid;
    }

    private bool IsGameNameValid()
    {
        string name = gameNameInput?.text ?? "";
        if (name.Length == 0)   return false; // SB-18
        if (name.Length > 255)  return false; // SB-19
        return true;
    }

    private bool IsPlayerCountValid()
    {
        if (!int.TryParse(playerCountInput?.text ?? "", out int v)) return false; // SB-2
        if (v % 2 != 0) return false; // SB-3
        if (v <= 0)      return false; // SB-4
        if (v > 200)     return false; // SB-5
        return true;
    }

    private bool IsCollectionPhaseLengthValid()
    {
        if (!int.TryParse(collectionPhaseLengthInput?.text ?? "", out int v)) return false; // SB-6
        if (v <= 0) return false; // SB-7
        if (v > 40) return false; // SB-8
        return true;
    }

    private bool IsTimeLimitValid()
    {
        if (!int.TryParse(timeLimitHoursInput?.text   ?? "", out int h)) return false; // SB-9
        if (!int.TryParse(timeLimitMinutesInput?.text ?? "", out int m)) return false; // SB-12
        if (!int.TryParse(timeLimitSecondsInput?.text ?? "", out int s)) return false; // SB-15
        if (h < 0 || h >= 60) return false; // SB-10, SB-11
        if (m < 0 || m >= 60) return false; // SB-13, SB-14
        if (s < 0 || s >= 60) return false; // SB-16, SB-17
        return true;
    }

    // ── Public API ─────────────────────────────────────────────────────────

    public void SyncLobbyData()
    {
        Debug.Log("[MultiplayerSettings] Lobbyadatok szinkronizálása...");
        // TODO: hálózati szinkronizáció
    }

    public void UpdatePlayerList(List<string> players)
    {
        connectedPlayers = players;
        UpdateStartButtonState();
    }

    // ── Actions ────────────────────────────────────────────────────────────

    public void OnStartGameClicked()
    {
        Debug.Log($"[MultiplayerSettings] Játék indítása: '{gameName}', " +
                  $"versenyzők={playerCount}, gyűjtési fázis={collectionPhaseLength} kör, " +
                  $"időlimit={timeLimitHours}ó {timeLimitMinutes}p {timeLimitSeconds}mp");
        // TODO: figura gyűjtő fázis indítása (UR-MP-SB-20)
    }

    public void OnBackToMenu()
    {
        PanelManager.Instance.GoToMainMenu();
    }
}
