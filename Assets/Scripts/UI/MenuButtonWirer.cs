using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Wires all menu buttons AND fixes TMP_InputField child structure at runtime.
/// TMP_InputField requires: [TextArea child] -> [Text child] + [Placeholder child]
/// </summary>
public class MenuButtonWirer : MonoBehaviour
{
    private void Awake()
    {
        FixAllInputFields();
        WireMainMenu();
        WireSinglePlayerSettings();
        WireMultiplayerLobby();
        WireMultiplayerSettings();
        WireMultiplayerWaitingRoom();
        ScaleMenuFontSizes();
    }

    // ── Font size scaling ───────────────────────────────────────────────────
    private static readonly string[] MenuPanelNames = {
        "MainMenuPanel", "SinglePlayerSettingsPanel", "MultiplayerLobbyPanel",
        "MultiplayerSettingsPanel", "MultiplayerWaitingRoomPanel"
    };

private void ScaleMenuFontSizes()
    {
        // Legacy Text - Best Fit, Overflow TILTVA hogy ne csússzanak egymásra
        foreach (var t in Resources.FindObjectsOfTypeAll<UnityEngine.UI.Text>())
        {
            if (!IsUnderMenuPanel(t.transform)) continue;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 10;
            t.resizeTextMaxSize = 72;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
        }
        // TMP - auto sizing, Overflow TILTVA
        foreach (var tmp in Resources.FindObjectsOfTypeAll<TMPro.TextMeshProUGUI>())
        {
            if (!IsUnderMenuPanel(tmp.transform)) continue;
            if (tmp.transform.parent != null && tmp.transform.parent.name == "Text Area") continue;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 10f;
            tmp.fontSizeMax = 72f;
            tmp.overflowMode = TMPro.TextOverflowModes.Truncate;
        }
    }

    private static bool IsUnderMenuPanel(Transform t)
    {
        var cur = t;
        while (cur != null)
        {
            foreach (var name in MenuPanelNames)
                if (cur.name == name) return true;
            cur = cur.parent;
        }
        return false;
    }

    // ── Fix TMP InputFields ────────────────────────────────────────────────
private void FixAllInputFields()
    {
        // FindObjectsByType nem talal inaktiv objektumokat,
        // Resources.FindObjectsOfTypeAll igen
        var fields = Resources.FindObjectsOfTypeAll<TMP_InputField>();
        foreach (var field in fields)
        {
            // Csak scene-beli objektumok (ne prefab asset-ek)
            if (field.gameObject.scene.name == null) continue;
            SetupTMPInputField(field);
        }
    }

private static void SetupTMPInputField(TMP_InputField field)
    {
        if (field.transform.Find("Text Area") != null) return;

        for (int i = field.transform.childCount - 1; i >= 0; i--)
        {
            var child = field.transform.GetChild(i);
            if (child.name == "Text" || child.name == "Placeholder")
                DestroyImmediate(child.gameObject);
        }

        var textAreaGO = new GameObject("Text Area", typeof(RectTransform), typeof(RectMask2D));
        textAreaGO.transform.SetParent(field.transform, false);
        var taRT = textAreaGO.GetComponent<RectTransform>();
        taRT.anchorMin = Vector2.zero;
        taRT.anchorMax = Vector2.one;
        taRT.offsetMin = new Vector2(32, 2);
        taRT.offsetMax = new Vector2(-4, -2);

        var placeholderGO = new GameObject("Placeholder", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        placeholderGO.transform.SetParent(textAreaGO.transform, false);
        var phRT = placeholderGO.GetComponent<RectTransform>();
        phRT.anchorMin = Vector2.zero;
        phRT.anchorMax = Vector2.one;
        phRT.offsetMin = Vector2.zero;
        phRT.offsetMax = Vector2.zero;
        var phTMP = placeholderGO.GetComponent<TextMeshProUGUI>();
        phTMP.text = "0";
        phTMP.enableAutoSizing = true;
        phTMP.fontSizeMin = 10f;
        phTMP.fontSizeMax = 72f;
        phTMP.color = new Color(0.6f, 0.6f, 0.6f, 1f);
        phTMP.alignment = TextAlignmentOptions.MidlineLeft;

        var textGO = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textGO.transform.SetParent(textAreaGO.transform, false);
        var tRT = textGO.GetComponent<RectTransform>();
        tRT.anchorMin = Vector2.zero;
        tRT.anchorMax = Vector2.one;
        tRT.offsetMin = Vector2.zero;
        tRT.offsetMax = Vector2.zero;
        var tTMP = textGO.GetComponent<TextMeshProUGUI>();
        tTMP.enableAutoSizing = true;
        tTMP.fontSizeMin = 10f;
        tTMP.fontSizeMax = 72f;
        tTMP.color = Color.white;
        tTMP.alignment = TextAlignmentOptions.MidlineLeft;

        field.textComponent = tTMP;
        field.placeholder = phTMP;
        field.textViewport = taRT;
        field.contentType = TMP_InputField.ContentType.IntegerNumber;

        Debug.Log($"[MenuButtonWirer] Fixed TMP_InputField: {field.name}");
    }

    // ── Main Menu ──────────────────────────────────────────────────────────
private void WireMainMenu()
    {
        var panel = FindPanel<MainMenuPanel>("MainMenuPanel");
        if (panel == null) return;
        WireButton("Canvas/MainMenuPanel/SinglePlayerButton", panel.OnOnePlayerClicked);
        WireButton("Canvas/MainMenuPanel/MultiplayerButton",  panel.OnMultiPlayerClicked);
        WireButton("Canvas/MainMenuPanel/ExitButton",         panel.OnExitClicked);
    }

    // ── Single Player Settings ─────────────────────────────────────────────
    private void WireSinglePlayerSettings()
    {
        var panel = FindPanel<SinglePlayerSettingsPanel>("SinglePlayerSettingsPanel");
        if (panel == null) return;

        panel.playerCountInput           = GetTMPInput("Canvas/SinglePlayerSettingsPanel/PlayerCountInput");
        panel.collectionPhaseLengthInput = GetTMPInput("Canvas/SinglePlayerSettingsPanel/CollectionPhaseLengthInput");
        panel.timeLimitHoursInput        = GetTMPInput("Canvas/SinglePlayerSettingsPanel/TimeLimitHoursInput");
        panel.timeLimitMinutesInput      = GetTMPInput("Canvas/SinglePlayerSettingsPanel/TimeLimitMinutesInput");
        panel.timeLimitSecondsInput      = GetTMPInput("Canvas/SinglePlayerSettingsPanel/TimeLimitSecondsInput");

        WireButton("Canvas/SinglePlayerSettingsPanel/StartGameButton", panel.OnStartGameClicked);
        WireButton("Canvas/SinglePlayerSettingsPanel/BackButton",      panel.OnBackToMenu);
    }

    // ── Multiplayer Lobby ──────────────────────────────────────────────────
    private void WireMultiplayerLobby()
    {
        var panel = FindPanel<MultiplayerLobbyPanel>("MultiplayerLobbyPanel");
        if (panel == null) return;
        WireButton("Canvas/MultiplayerLobbyPanel/CreateGameButton", panel.OnCreateGameClicked);
        WireButton("Canvas/MultiplayerLobbyPanel/JoinGameButton",   panel.OnJoinGameClicked);
        WireButton("Canvas/MultiplayerLobbyPanel/BackButton",       panel.OnBackToMenu);
    }

    // ── Multiplayer Settings ───────────────────────────────────────────────
    private void WireMultiplayerSettings()
    {
        var panel = FindPanel<MultiplayerSettingsPanel>("MultiplayerSettingsPanel");
        if (panel == null) return;

        panel.gameNameInput              = GetTMPInput("Canvas/MultiplayerSettingsPanel/GameNameInput");
        panel.playerCountInput           = GetTMPInput("Canvas/MultiplayerSettingsPanel/PlayerLimitInput");
        panel.collectionPhaseLengthInput = GetTMPInput("Canvas/MultiplayerSettingsPanel/CollectionPhaseLengthInput");
        panel.timeLimitHoursInput        = GetTMPInput("Canvas/MultiplayerSettingsPanel/TimeLimitHoursInput");
        panel.timeLimitMinutesInput      = GetTMPInput("Canvas/MultiplayerSettingsPanel/TimeLimitMinutesInput");
        panel.timeLimitSecondsInput      = GetTMPInput("Canvas/MultiplayerSettingsPanel/TimeLimitSecondsInput");

        // Játék neve szöveg típusú, nem szám
        if (panel.gameNameInput != null)
            panel.gameNameInput.contentType = TMP_InputField.ContentType.Standard;

        WireButton("Canvas/MultiplayerSettingsPanel/StartGameButton", panel.OnStartGameClicked);
        WireButton("Canvas/MultiplayerSettingsPanel/BackButton",      panel.OnBackToMenu);
    }

    // ── Multiplayer Waiting Room ───────────────────────────────────────────
    private void WireMultiplayerWaitingRoom()
    {
        var panel = FindPanel<MultiplayerWaitingRoomPanel>("MultiplayerWaitingRoomPanel");
        if (panel == null) return;
        WireButton("Canvas/MultiplayerWaitingRoomPanel/BackButton", panel.OnBackToMenu);
    }

    // ── Helpers ────────────────────────────────────────────────────────────
private static T FindPanel<T>(string name) where T : MonoBehaviour
    {
        // GameObject.Find nem talal inaktiv objektumokat,
        // ezert Resources.FindObjectsOfTypeAll-t hasznalunk
        var all = Resources.FindObjectsOfTypeAll<T>();
        foreach (var c in all)
            if (c.gameObject.name == name) return c;
        Debug.LogWarning($"[MenuButtonWirer] Not found: {name}");
        return null;
    }

private static void WireButton(string path, UnityEngine.Events.UnityAction action)
    {
        var go = FindInactiveByPath(path);
        if (go == null) { Debug.LogWarning($"[MenuButtonWirer] Button not found: {path}"); return; }
        var btn = go.GetComponent<Button>();
        if (btn == null) return;
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(action);
    }

private static TMP_InputField GetTMPInput(string path)
    {
        var go = FindInactiveByPath(path);
        if (go == null) { Debug.LogWarning($"[MenuButtonWirer] InputField not found: {path}"); return null; }
        return go.GetComponent<TMP_InputField>();
    }


private static GameObject FindInactiveByPath(string path)
    {
        // Eloszor probaljuk a sima Find-ot (aktiv objektumokra)
        var go = GameObject.Find(path);
        if (go != null) return go;

        // Ha nem talalta, vegigmegyunk az osszes betoltott objektumon
        var parts = path.Split('/');
        var all = Resources.FindObjectsOfTypeAll<GameObject>();
        foreach (var obj in all)
        {
            if (obj.name != parts[parts.Length - 1]) continue;
            // Ellenorizzuk a teljes uthosszt
            bool match = true;
            var current = obj.transform;
            for (int i = parts.Length - 1; i >= 0; i--)
            {
                if (current == null || current.name != parts[i]) { match = false; break; }
                current = current.parent;
            }
            if (match) return obj;
        }
        return null;
    }
}
