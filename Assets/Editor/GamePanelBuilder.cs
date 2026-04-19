#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

/// <summary>
/// Editor utility: Tools > Build Game Panel
/// Törli a meglévő GamePanel-t (ha van) és felépíti a teljes UI hierarchiát.
/// Design.md: cd-game – board, currentPlayer, playerTime, opponentTime, moveHistory, gameState
/// v2: Fixed AddTMP Image conflict
/// </summary>
public static class GamePanelBuilder
{
    [MenuItem("Tools/Build Game Panel")]
    public static void Build()
    {
        // ── 0. Régi panel törlése ──────────────────────────────────────
        var canvas = GameObject.Find("Canvas");
        if (canvas == null) { Debug.LogError("[Builder] Canvas nem található!"); return; }

        var oldPanel = canvas.transform.Find("GamePanel");
        if (oldPanel != null)
        {
            Undo.DestroyObjectImmediate(oldPanel.gameObject);
            Debug.Log("[Builder] Régi GamePanel törölve.");
        }

        // ── 1. Panel root ──────────────────────────────────────────────
        var panelGO = CreateUIObject("GamePanel", canvas.transform);
        Stretch(panelGO);
        SetColor(panelGO, new Color(0.07f, 0.07f, 0.10f));
        var controller = panelGO.AddComponent<GamePanelController>();

        // ── 2. Fejléc sáv ─────────────────────────────────────────────
        var header = CreateUIObject("Header", panelGO.transform);
        AnchorTopStrip(header, 48f);
        SetColor(header, new Color(0.05f, 0.05f, 0.08f));

        // Fázis cím (bal)
        var phaseLabel = CreateUIObject("PhaseLabel", header.transform);
        SetAnchors(phaseLabel, 0, 0.35f, 0, 1,
            offsetMin: new Vector2(16, 4), offsetMax: new Vector2(0, -4));
        var phaseTMP = AddTMP(phaseLabel, "Figura Gyűjtő Fázis", 14,
            new Color(0.7f, 0.65f, 0.45f), TextAlignmentOptions.MidlineLeft);

        // Kör jelvény (középen)
        var roundBadge = CreateUIObject("RoundBadge", header.transform);
        SetAnchors(roundBadge, 0.35f, 0.65f, 0, 1,
            offsetMin: new Vector2(0, 8), offsetMax: new Vector2(0, -8));
        SetColor(roundBadge, new Color(0.15f, 0.13f, 0.07f));
        AddTMP(roundBadge, "3. Kör · 1. Meccs", 14,
            new Color(0.90f, 0.78f, 0.42f), TextAlignmentOptions.Center);

        // Vissza gomb (jobb)
        var backBtn = CreateUIObject("BackButton", header.transform);
        SetAnchors(backBtn, 0.75f, 1f, 0, 1,
            offsetMin: new Vector2(0, 8), offsetMax: new Vector2(-16, -8));
        SetColor(backBtn, new Color(0.20f, 0.20f, 0.25f));
        var backBtnComp = backBtn.AddComponent<Button>();
        AddTMP(backBtn, "Vissza a Menübe", 12,
            new Color(0.75f, 0.75f, 0.80f), TextAlignmentOptions.Center);

        // ── 3. Fehér játékos panel (bal) ───────────────────────────────
        var leftPanel = CreateUIObject("WhitePlayerPanel", panelGO.transform);
        SetAnchors(leftPanel, 0f, 0.18f, 0f, 1f,
            offsetMin: new Vector2(10, 10), offsetMax: new Vector2(-4, -56));
        SetColor(leftPanel, new Color(0.10f, 0.10f, 0.15f));

        // Fehér név
        var whiteName = CreateUIObject("WhiteName", leftPanel.transform);
        AnchorTopStrip(whiteName, 38f);
        SetColor(whiteName, new Color(0.13f, 0.13f, 0.20f));
        var whiteNameTMP = AddTMP(whiteName, "Fehér Játékos", 15,
            Color.white, TextAlignmentOptions.Center, bold: true);

        // Fehér cimke
        var whiteLabel = CreateUIObject("WhiteLabel", leftPanel.transform);
        SetAnchors(whiteLabel, 0, 1, 1, 1,
            offsetMin: new Vector2(0, -72), offsetMax: new Vector2(0, -40));
        AddTMP(whiteLabel, "Fehér · Emberi játékos", 10,
            new Color(0.65f, 0.65f, 0.75f), TextAlignmentOptions.Center);

        // Fehér timer blokk
        var whiteTimerBlock = CreateUIObject("WhiteTimerBlock", leftPanel.transform);
        SetAnchors(whiteTimerBlock, 0, 1, 1, 1,
            offsetMin: new Vector2(4, -150), offsetMax: new Vector2(-4, -76));
        SetColor(whiteTimerBlock, new Color(0.08f, 0.08f, 0.12f));

        var whiteTimerLabel = CreateUIObject("WhiteTimerLabel", whiteTimerBlock.transform);
        AnchorTopStrip(whiteTimerLabel, 22f);
        AddTMP(whiteTimerLabel, "IDŐ", 9,
            new Color(0.60f, 0.60f, 0.70f), TextAlignmentOptions.Center);

        var whiteTimer = CreateUIObject("WhiteTimer", whiteTimerBlock.transform);
        Stretch(whiteTimer);
        var whiteTimerTMP = AddTMP(whiteTimer, "10:00", 36,
            new Color(0.90f, 0.78f, 0.42f), TextAlignmentOptions.Center, bold: true);
        var whiteTimerRT = whiteTimer.GetComponent<RectTransform>();
        whiteTimerRT.offsetMin = new Vector2(0, 0);
        whiteTimerRT.offsetMax = new Vector2(0, -24);

        // Fehér statiszikák
        var whiteStats = CreateUIObject("WhiteStats", leftPanel.transform);
        SetAnchors(whiteStats, 0, 1, 1, 1,
            offsetMin: new Vector2(4, -240), offsetMax: new Vector2(-4, -154));
        SetColor(whiteStats, new Color(0.09f, 0.09f, 0.13f));
        var statsVLG = whiteStats.AddComponent<VerticalLayoutGroup>();
        statsVLG.spacing = 2;
        statsVLG.padding = new RectOffset(8, 8, 6, 6);
        statsVLG.childControlHeight = false;
        statsVLG.childForceExpandHeight = false;
        statsVLG.childControlWidth = true;
        AddStatRow(whiteStats.transform, "Pontszám", "0.0");
        AddStatRow(whiteStats.transform, "Arany", "10 ◆");

        // ── 4. Jobb játékos panel (jobb) ───────────────────────────────
        var rightPanel = CreateUIObject("BlackPlayerPanel", panelGO.transform);
        SetAnchors(rightPanel, 0.82f, 1f, 0f, 1f,
            offsetMin: new Vector2(4, 10), offsetMax: new Vector2(-10, -56));
        SetColor(rightPanel, new Color(0.10f, 0.10f, 0.15f));

        // Fekete név
        var blackName = CreateUIObject("BlackName", rightPanel.transform);
        AnchorTopStrip(blackName, 38f);
        SetColor(blackName, new Color(0.13f, 0.13f, 0.20f));
        var blackNameTMP = AddTMP(blackName, "Számítógép", 15,
            Color.white, TextAlignmentOptions.Center, bold: true);

        // Fekete cimke
        var blackLabel = CreateUIObject("BlackLabel", rightPanel.transform);
        SetAnchors(blackLabel, 0, 1, 1, 1,
            offsetMin: new Vector2(0, -72), offsetMax: new Vector2(0, -40));
        AddTMP(blackLabel, "Fekete · Gépi ellenfél", 10,
            new Color(0.65f, 0.65f, 0.75f), TextAlignmentOptions.Center);

        // Fekete timer
        var blackTimerBlock = CreateUIObject("BlackTimerBlock", rightPanel.transform);
        SetAnchors(blackTimerBlock, 0, 1, 1, 1,
            offsetMin: new Vector2(4, -150), offsetMax: new Vector2(-4, -76));
        SetColor(blackTimerBlock, new Color(0.08f, 0.08f, 0.12f));

        var blackTimerLabel = CreateUIObject("BlackTimerLabel", blackTimerBlock.transform);
        AnchorTopStrip(blackTimerLabel, 22f);
        AddTMP(blackTimerLabel, "IDŐ", 9,
            new Color(0.60f, 0.60f, 0.70f), TextAlignmentOptions.Center);

        var blackTimer = CreateUIObject("BlackTimer", blackTimerBlock.transform);
        Stretch(blackTimer);
        var blackTimerTMP = AddTMP(blackTimer, "10:00", 36,
            new Color(0.55f, 0.55f, 0.65f), TextAlignmentOptions.Center, bold: true);
        var blackTimerRT = blackTimer.GetComponent<RectTransform>();
        blackTimerRT.offsetMin = new Vector2(0, 0);
        blackTimerRT.offsetMax = new Vector2(0, -24);

        // Fekete statisztikák
        var blackStats = CreateUIObject("BlackStats", rightPanel.transform);
        SetAnchors(blackStats, 0, 1, 1, 1,
            offsetMin: new Vector2(4, -240), offsetMax: new Vector2(-4, -154));
        SetColor(blackStats, new Color(0.09f, 0.09f, 0.13f));
        var bStatsVLG = blackStats.AddComponent<VerticalLayoutGroup>();
        bStatsVLG.spacing = 2;
        bStatsVLG.padding = new RectOffset(8, 8, 6, 6);
        bStatsVLG.childControlHeight = false;
        bStatsVLG.childForceExpandHeight = false;
        bStatsVLG.childControlWidth = true;
        AddStatRow(blackStats.transform, "Pontszám", "0.0");
        AddStatRow(blackStats.transform, "Arany", "10 ◆");


        // ── 5. Sakktábla (középen) ─────────────────────────────────────
        var boardContainer = CreateUIObject("BoardContainer", panelGO.transform);
        SetAnchors(boardContainer, 0.18f, 0.82f, 0f, 1f,
            offsetMin: new Vector2(8, 10), offsetMax: new Vector2(-8, -56));
        boardContainer.AddComponent<Image>().color = new Color(0, 0, 0, 0);

        // Koordináta felső (a–h)
        var coordTop = CreateUIObject("CoordTop", boardContainer.transform);
        SetAnchors(coordTop, 0.04f, 1f, 1f, 1f,
            offsetMin: new Vector2(0, -20), offsetMax: new Vector2(-20, 0));
        var coordTopHLG = coordTop.AddComponent<HorizontalLayoutGroup>();
        coordTopHLG.childControlWidth = true;
        coordTopHLG.childForceExpandWidth = true;
        coordTopHLG.childControlHeight = true;
        string[] colNames = { "a", "b", "c", "d", "e", "f", "g", "h" };
        foreach (var cn in colNames)
        {
            var cgo = CreateUIObject($"Coord_{cn}", coordTop.transform);
            AddTMP(cgo, cn, 10, new Color(0.55f, 0.55f, 0.60f), TextAlignmentOptions.Center);
        }

        // Koordináta bal (8–1)
        var coordLeft = CreateUIObject("CoordLeft", boardContainer.transform);
        SetAnchors(coordLeft, 0f, 0.04f, 0f, 1f,
            offsetMin: new Vector2(0, 20), offsetMax: new Vector2(0, -20));
        var coordLeftVLG = coordLeft.AddComponent<VerticalLayoutGroup>();
        coordLeftVLG.childControlHeight = true;
        coordLeftVLG.childForceExpandHeight = true;
        coordLeftVLG.childControlWidth = true;
        for (int r = 8; r >= 1; r--)
        {
            var rgo = CreateUIObject($"Coord_{r}", coordLeft.transform);
            AddTMP(rgo, r.ToString(), 10, new Color(0.55f, 0.55f, 0.60f), TextAlignmentOptions.Center);
        }

        // Tábla grid (8×8)
        var boardGrid = CreateUIObject("BoardGrid", boardContainer.transform);
        SetAnchors(boardGrid, 0.04f, 1f, 0f, 1f,
            offsetMin: new Vector2(0, 20), offsetMax: new Vector2(-20, -20));
        boardGrid.AddComponent<Image>().color = new Color(0.15f, 0.12f, 0.09f);
        var boardUIComp = boardGrid.AddComponent<GameBoardUI>();

        var glg = boardGrid.AddComponent<GridLayoutGroup>();
        glg.constraint      = GridLayoutGroup.Constraint.FixedColumnCount;
        glg.constraintCount = 8;
        glg.startCorner     = GridLayoutGroup.Corner.UpperLeft;
        glg.startAxis       = GridLayoutGroup.Axis.Horizontal;
        glg.spacing         = Vector2.zero;
        glg.padding         = new RectOffset(0, 0, 0, 0);
        // A cellméret a tábla méretéhez igazodik – futásidőben a GameBoardUI.BuildSquares() kezeli

        // ── 6. Alsó státusz sáv ────────────────────────────────────────
        var statusBar = CreateUIObject("StatusBar", panelGO.transform);
        SetAnchors(statusBar, 0f, 1f, 0f, 0f,
            offsetMin: new Vector2(10, 4), offsetMax: new Vector2(-10, 44));
        SetColor(statusBar, new Color(0.05f, 0.05f, 0.08f));

        // Állapot label
        var statusLabel = CreateUIObject("StatusLabel", statusBar.transform);
        SetAnchors(statusLabel, 0f, 0.35f, 0f, 1f,
            offsetMin: new Vector2(16, 0), offsetMax: Vector2.zero);
        var statusTMP = AddTMP(statusLabel, "● Fehér lép", 14,
            new Color(0.90f, 0.78f, 0.42f), TextAlignmentOptions.MidlineLeft);

        // Turn info (középen)
        var turnInfo = CreateUIObject("TurnInfo", statusBar.transform);
        SetAnchors(turnInfo, 0.35f, 0.65f, 0f, 1f, Vector2.zero, Vector2.zero);
        AddTMP(turnInfo, "Fehér gondolkodik...", 12,
            new Color(0.75f, 0.75f, 0.80f), TextAlignmentOptions.Center);

        // Akció gombok (jobb)
        var actionButtons = CreateUIObject("ActionButtons", statusBar.transform);
        SetAnchors(actionButtons, 0.65f, 1f, 0f, 1f,
            offsetMin: new Vector2(0, 4), offsetMax: new Vector2(-10, -4));
        var actHLG = actionButtons.AddComponent<HorizontalLayoutGroup>();
        actHLG.spacing = 8;
        actHLG.childControlWidth = false;
        actHLG.childForceExpandWidth = false;
        actHLG.childControlHeight = true;
        actHLG.childForceExpandHeight = true;
        actHLG.childAlignment = TextAnchor.MiddleRight;
        actHLG.padding = new RectOffset(0, 0, 0, 0);

        // Döntetlen gomb
        var drawBtn = CreateUIObject("DrawButton", actionButtons.transform);
        drawBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(140, 0);
        SetColor(drawBtn, new Color(0.18f, 0.18f, 0.22f));
        var drawBtnComp = drawBtn.AddComponent<Button>();
        AddTMP(drawBtn, "Döntetlen ajánlat", 11,
            new Color(0.80f, 0.80f, 0.85f), TextAlignmentOptions.Center);

        // Feladás gomb
        var resignBtn = CreateUIObject("ResignButton", actionButtons.transform);
        resignBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(100, 0);
        SetColor(resignBtn, new Color(0.22f, 0.08f, 0.08f));
        var resignBtnComp = resignBtn.AddComponent<Button>();
        AddTMP(resignBtn, "Feladás", 11,
            new Color(0.90f, 0.35f, 0.35f), TextAlignmentOptions.Center);

        // ── 7. Controller referencia kötések ──────────────────────────
        controller.whiteNameLabel      = whiteNameTMP;
        controller.whiteTimerLabel     = whiteTimerTMP;
        controller.blackNameLabel      = blackNameTMP;
        controller.blackTimerLabel     = blackTimerTMP;
        controller.boardUI             = boardUIComp;
        controller.statusLabel         = statusTMP;

        controller.resignButton        = resignBtnComp;
        controller.drawOfferButton     = drawBtnComp;
        controller.backToMenuButton    = backBtnComp;

        // Panelt kezdetben kikapcsoljuk
        panelGO.SetActive(false);

        Undo.RegisterCreatedObjectUndo(panelGO, "Build Game Panel");
        Selection.activeGameObject = panelGO;
        Debug.Log("[Builder] GamePanel sikeresen felépítve!");
    }

    // ── Segéd: stat sor ───────────────────────────────────────────────
    private static void AddStatRow(Transform parent, string label, string value)
    {
        var row = CreateUIObject($"Stat_{label}", parent);
        var rt = row.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(0, 22);
        var le = row.AddComponent<LayoutElement>();
        le.preferredHeight = 22;
        le.flexibleHeight  = 0;
        row.AddComponent<Image>().color = new Color(0, 0, 0, 0);
        var hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.childControlWidth = true;
        hlg.childForceExpandWidth = true;
        hlg.spacing = 4;
        hlg.padding = new RectOffset(2, 2, 1, 1);

        var lGO = CreateUIObject("Label", row.transform);
        AddTMP(lGO, label, 11, new Color(0.65f, 0.65f, 0.75f), TextAlignmentOptions.MidlineLeft);

        var vGO = CreateUIObject("Value", row.transform);
        AddTMP(vGO, value, 11, Color.white, TextAlignmentOptions.MidlineRight);
    }

    // ── UI factory helpers ─────────────────────────────────────────────

    static GameObject CreateUIObject(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        GameObjectUtility.SetParentAndAlign(go, parent.gameObject);
        Undo.RegisterCreatedObjectUndo(go, $"Create {name}");
        return go;
    }

    static void Stretch(GameObject go)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static void AnchorTopStrip(GameObject go, float height)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(1, 1);
        rt.offsetMin = new Vector2(0, -height);
        rt.offsetMax = Vector2.zero;
    }

    static void SetAnchors(GameObject go,
        float minX, float maxX, float minY, float maxY,
        Vector2 offsetMin = default, Vector2 offsetMax = default)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(minX, minY);
        rt.anchorMax = new Vector2(maxX, maxY);
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
    }

    static void SetColor(GameObject go, Color c)
    {
        var img = go.GetComponent<Image>() ?? go.AddComponent<Image>();
        img.color = c;
    }

    static TextMeshProUGUI AddTMP(GameObject go, string text, float size,
        Color color, TextAlignmentOptions align, bool bold = false)
    {
        // Ha már van Image, távolítsuk el (szöveghez nem kell)
        var existingImage = go.GetComponent<Image>();
        if (existingImage != null)
            UnityEngine.Object.DestroyImmediate(existingImage);
        
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text      = text;
        tmp.fontSize  = size;
        tmp.color     = color;
        tmp.alignment = align;
        if (bold) tmp.fontStyle = FontStyles.Bold;
        return tmp;
    }
}
#endif
