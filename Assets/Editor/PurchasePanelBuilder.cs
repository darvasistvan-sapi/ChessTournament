#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

/// <summary>
/// Editor utility: Tools > Build Purchase Panel
/// Törli a meglévő PurchasePanel-t (ha van) és felépíti a teljes UI hierarchiát.
/// </summary>
public static class PurchasePanelBuilder
{
    [MenuItem("Tools/Build Purchase Panel")]
    public static void Build()
    {
        // ── 0. Régi panel törlése ──────────────────────────────────────────
        var canvas = GameObject.Find("Canvas");
        if (canvas == null) { Debug.LogError("[Builder] Canvas nem található!"); return; }

        var oldPanel = canvas.transform.Find("PurchasePanel");
        if (oldPanel != null)
        {
            Undo.DestroyObjectImmediate(oldPanel.gameObject);
            Debug.Log("[Builder] Régi PurchasePanel törölve.");
        }

        // ── 1. Panel root ──────────────────────────────────────────────────
        var panelGO = CreateUIObject("PurchasePanel", canvas.transform);
        Stretch(panelGO);
        SetColor(panelGO, new Color(0.08f, 0.08f, 0.12f));
        panelGO.AddComponent<PurchasePanel>();

        // ── 2. Cím ────────────────────────────────────────────────────────
        var title = CreateUIObject("TitleBar", panelGO.transform);
        AnchorTopStrip(title, 50f);
        SetColor(title, new Color(0.05f, 0.05f, 0.1f));
        var titleTMP = AddTMP(title, "VÁSÁRLÁS", 32, Color.white, TextAlignmentOptions.Center, bold: true);
        titleTMP.color = new Color(1f, 0.85f, 0.3f);

        // ── 3. Vissza gomb (bal felső) ────────────────────────────────────
        var backBtn = CreateUIObject("BackButton", panelGO.transform);
        SetAnchors(backBtn, 0, 1, 0.12f, 1, offsetMin: new Vector2(10, -44), offsetMax: new Vector2(0, -6));
        SetColor(backBtn, new Color(0.4f, 0.4f, 0.45f));
        backBtn.AddComponent<Button>();
        AddTMP(backBtn, "Vissza a menübe", 16, Color.white, TextAlignmentOptions.Center);

        // ── 4. Arany HUD (jobb felső) ─────────────────────────────────────
        var goldBar = CreateUIObject("GoldBar", panelGO.transform);
        SetAnchors(goldBar, 0.75f, 1, 0.88f, 1, offsetMin: new Vector2(0, -44), offsetMax: new Vector2(-10, -6));
        SetColor(goldBar, new Color(0.12f, 0.1f, 0.05f));
        AddTMP(goldBar, "Arany: 0", 22, new Color(1f, 0.85f, 0.3f), TextAlignmentOptions.Center, bold: true);

        // ── 5. Bal panel: Sakktábla ────────────────────────────────────────
        var boardArea = CreateUIObject("BoardArea", panelGO.transform);
        SetAnchors(boardArea, 0, 0.55f, 0, 0.88f, offsetMin: new Vector2(16, 12), offsetMax: new Vector2(-8, -4));
        SetColor(boardArea, new Color(0.1f, 0.1f, 0.15f));

        // Tábla cím
        var boardLabel = CreateUIObject("BoardLabel", boardArea.transform);
        AnchorTopStrip(boardLabel, 28f);
        var boardLabelTMP = AddTMP(boardLabel, "Aktuális figurák táblája", 17, new Color(0.85f, 0.85f, 0.9f), TextAlignmentOptions.Center);

        // BoardGrid – GridLayoutGroup 8x8
        var boardGrid = CreateUIObject("BoardGrid", boardArea.transform);
        // Négyzetben, középre, a cím alatt
        SetAnchors(boardGrid, 0.5f, 0.5f, 0.5f, 0.5f,
                   offsetMin: new Vector2(-200, -200), offsetMax: new Vector2(200, 200));
        // eltolás lefelé a cím miatt
        var gridRT = boardGrid.GetComponent<RectTransform>();
        gridRT.anchoredPosition = new Vector2(0, -18);
        SetColor(boardGrid, new Color(0.18f, 0.18f, 0.22f));

        var glg = boardGrid.AddComponent<GridLayoutGroup>();
        glg.cellSize       = new Vector2(50, 50);
        glg.spacing        = Vector2.zero;
        glg.constraint     = GridLayoutGroup.Constraint.FixedColumnCount;
        glg.constraintCount = 8;
        glg.startCorner    = GridLayoutGroup.Corner.UpperLeft;
        glg.startAxis      = GridLayoutGroup.Axis.Horizontal;
        glg.padding        = new RectOffset(0, 0, 0, 0);

        // 64 cella létrehozása: index = (7-row)*8 + col  (UpperLeft → row 7 lesz legalul)
        // A PurchasePanel cellSlots[row*8+col] konvencióhoz igazítva:
        // index i → gridSlot(i) ahol i=0 bal felső → de PurchasePanel row=0 az ALSÓ sor
        // Megoldás: a grid UpperLeft-ről tölt, row 7→0 sorrendben
        // Ezért cellSlots[row*8+col] = gridChild[(7-row)*8+col]
        // Ezt a PurchasePanelRuntime kezeli a grid transform.GetChild sorrendjéből
        var cellList = new List<Transform>();
        for (int gridRow = 7; gridRow >= 0; gridRow--)  // 7-től 0-ig → legalul row=0
        {
            for (int col = 0; col < 8; col++)
            {
                bool isLight = (col + gridRow) % 2 != 0; // vizuális sakktábla minta
                var cell = CreateUIObject($"Cell_{col}_{gridRow}", boardGrid.transform);
                var cellImg = cell.AddComponent<Image>();
                cellImg.color = isLight
                    ? new Color(0.85f, 0.78f, 0.65f)
                    : new Color(0.35f, 0.25f, 0.16f);
                // cellSlots sorrendben: [0]=col0 row0, [1]=col1 row0 … [63]=col7 row7
                // Mivel a grid UpperLeft-et tölt és gridRow megy 7→0,
                // az i-edik cella: gridRow = 7 - i/8, col = i%8 → row = 7-gridRow
                cellList.Add(cell.transform);
            }
        }
        // cellList[i] → gridRow=7-i/8, col=i%8
        // PurchasePanel.cellSlots[row*8+col] ahol row=0 alsó sor
        // row = 7 - gridRow → cellSlots[row*8+col] = cellList[(7-row)*8+col]
        // A PurchasePanelRuntime ezt tudja; felfordítjuk a listát hogy row=0 legyen az első:
        var sortedCells = new List<Transform>();
        for (int row = 0; row < 8; row++)
            for (int col = 0; col < 8; col++)
                sortedCells.Add(cellList[(7 - row) * 8 + col]);

        // ── 6. Jobb panel: Piac ────────────────────────────────────────────
        var shopArea = CreateUIObject("ShopArea", panelGO.transform);
        SetAnchors(shopArea, 0.55f, 1f, 0, 0.88f, offsetMin: new Vector2(8, 12), offsetMax: new Vector2(-16, -4));
        SetColor(shopArea, new Color(0.09f, 0.09f, 0.13f));

        // Piac cím
        var shopLabel = CreateUIObject("ShopLabel", shopArea.transform);
        AnchorTopStrip(shopLabel, 32f);
        var shopLabelTMP = AddTMP(shopLabel, "Piac", 22, new Color(1f, 0.85f, 0.3f), TextAlignmentOptions.Center, bold: true);

        // ScrollView
        var scrollView = CreateUIObject("ShopScrollView", shopArea.transform);
        SetAnchors(scrollView, 0, 1, 0, 1, offsetMin: new Vector2(6, 6), offsetMax: new Vector2(-6, -36));
        scrollView.AddComponent<Image>().color = new Color(0, 0, 0, 0);
        var sr = scrollView.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical   = true;

        // Viewport
        var viewport = CreateUIObject("Viewport", scrollView.transform);
        Stretch(viewport);
        viewport.AddComponent<Image>().color = new Color(0, 0, 0, 0);
        viewport.AddComponent<Mask>().showMaskGraphic = false;
        sr.viewport = viewport.GetComponent<RectTransform>();

        // Content
        var content = CreateUIObject("ShopContent", viewport.transform);
        var contentRT = content.GetComponent<RectTransform>();
        contentRT.anchorMin = new Vector2(0, 1);
        contentRT.anchorMax = new Vector2(1, 1);
        contentRT.pivot     = new Vector2(0.5f, 1);
        contentRT.anchoredPosition = Vector2.zero;
        contentRT.sizeDelta = new Vector2(0, 520);
        content.AddComponent<Image>().color = new Color(0, 0, 0, 0);
        var csf = content.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var vlg = content.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 4;
        vlg.padding = new RectOffset(4, 4, 4, 4);
        vlg.childControlHeight  = false;
        vlg.childControlWidth   = true;
        vlg.childForceExpandHeight = false;
        vlg.childForceExpandWidth  = true;
        sr.content = contentRT;

        // Figurák a piacban (UR-B-PL-2: király kivéve)
                foreach (var pd in ChessPieceData.Catalogue)
            BuildShopItem(content.transform, pd);

        // ── 7. Alsó HUD sáv: Készlet gomb ─────────────────────────────────
        var hudBar = CreateUIObject("HUDBar", panelGO.transform);
        SetAnchors(hudBar, 0, 1, 0, 0.12f, offsetMin: new Vector2(16, 8), offsetMax: new Vector2(-16, -4));
        SetColor(hudBar, new Color(0.07f, 0.07f, 0.1f));

        // Kész gomb
        var readyBtn = CreateUIObject("ReadyButton", hudBar.transform);
        SetAnchors(readyBtn, 0.5f, 1f, 0, 1, offsetMin: new Vector2(8, 6), offsetMax: new Vector2(-8, -6));
        SetColor(readyBtn, new Color(0.15f, 0.5f, 0.15f));
        readyBtn.AddComponent<Button>();
        AddTMP(readyBtn, "Kész →", 20, Color.white, TextAlignmentOptions.Center, bold: true);

                // PurchasePanel maga kezeli a runtime felépítést (Awake-ben)

        // ── 9. PanelManager referencia bekötés ────────────────────────────
        var pm = canvas.GetComponentInChildren<PanelManager>(true);
        if (pm != null)
        {
            pm.purchasePanel = panelGO;
            EditorUtility.SetDirty(pm.gameObject);
        }

        // ── 10. Panel inaktív alapból ─────────────────────────────────────
        panelGO.SetActive(false);

        EditorUtility.SetDirty(canvas);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[Builder] PurchasePanel sikeresen létrehozva!");
    }

    // ── Shop item builder ──────────────────────────────────────────────────
        private static void BuildShopItem(Transform parent, ChessPieceData pd)
    {
        var row = CreateUIObject(pd.displayName + "_Row", parent);
        var rowLE = row.AddComponent<LayoutElement>();
        rowLE.preferredHeight = 52;
        rowLE.flexibleWidth   = 1;
        SetColor(row, new Color(0.14f, 0.14f, 0.19f));

        // Ikon
        var icon = CreateUIObject("Icon", row.transform);
        SetAnchors(icon, 0, 0, 0, 1, offsetMin: new Vector2(6, 6), offsetMax: new Vector2(46, -6));
        icon.AddComponent<Image>().color = PieceColorFor(pd.type);
        AddTMP(icon, PieceAbbrevFor(pd.type), 15, Color.white, TextAlignmentOptions.Center, bold: true);

        // Név + ár
        var nameLabel = CreateUIObject("NameLabel", row.transform);
        SetAnchors(nameLabel, 0, 0.62f, 0, 1, offsetMin: new Vector2(52, 4), offsetMax: new Vector2(0, -4));
        var ntmp = AddTMP(nameLabel, $"{pd.displayName}", 16, new Color(0.9f, 0.9f, 0.9f), TextAlignmentOptions.MidlineLeft);
        ntmp.text = $"{pd.displayName}\n<size=13><color=#FFD700>{pd.price} arany</color></size>";

        // Vásárlás gomb
        var btn = CreateUIObject("BuyButton_" + pd.type, row.transform);
        SetAnchors(btn, 0.63f, 1f, 0, 1, offsetMin: new Vector2(4, 7), offsetMax: new Vector2(-6, -7));
        SetColor(btn, new Color(0.18f, 0.52f, 0.18f));
        btn.AddComponent<Button>();
        AddTMP(btn, "Vásárlás", 14, Color.white, TextAlignmentOptions.Center);
    }

    // ── Helpers ────────────────────────────────────────────────────────────
    private static GameObject CreateUIObject(string name, Transform parent)
    {
        var go = new GameObject(name);
        go.AddComponent<RectTransform>();
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void Stretch(GameObject go)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
    }

    private static void AnchorTopStrip(GameObject go, float height)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(1, 1);
        rt.pivot     = new Vector2(0.5f, 1);
        rt.anchoredPosition = new Vector2(0, -2);
        rt.sizeDelta = new Vector2(0, height);
    }

    private static void SetAnchors(GameObject go,
        float xMin, float xMax, float yMin, float yMax,
        Vector2 offsetMin = default, Vector2 offsetMax = default)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(xMin, yMin);
        rt.anchorMax = new Vector2(xMax, yMax);
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;
    }

    private static void SetColor(GameObject go, Color c)
    {
        var img = go.GetComponent<Image>() ?? go.AddComponent<Image>();
        img.color = c;
    }

    private static TextMeshProUGUI AddTMP(GameObject go, string text, float size,
        Color color, TextAlignmentOptions align, bool bold = false)
    {
        var tmp = go.GetComponent<TextMeshProUGUI>() ?? go.AddComponent<TextMeshProUGUI>();
        tmp.text      = text;
        tmp.fontSize  = size;
        tmp.color     = color;
        tmp.alignment = align;
        if (bold) tmp.fontStyle = FontStyles.Bold;
        return tmp;
    }

    private static Color PieceColorFor(PieceType t) => t switch
    {
        PieceType.Gyalog  => new Color(0.55f, 0.55f, 0.60f),
        PieceType.Gyaraly => new Color(0.30f, 0.65f, 0.35f),
        PieceType.Futo    => new Color(0.25f, 0.50f, 0.80f),
        PieceType.Furaly  => new Color(0.15f, 0.65f, 0.65f),
        PieceType.Huszar  => new Color(0.75f, 0.48f, 0.18f),
        PieceType.Fuszar  => new Color(0.78f, 0.62f, 0.08f),
        PieceType.Bastya  => new Color(0.62f, 0.28f, 0.18f),
        PieceType.Hustya  => new Color(0.78f, 0.18f, 0.28f),
        PieceType.Vezer   => new Color(0.68f, 0.28f, 0.72f),
                PieceType.Huzer   => new Color(0.90f, 0.58f, 0.08f),
        _                 => Color.gray
    };

    private static string PieceAbbrevFor(PieceType t) => t switch
    {
        PieceType.Gyalog  => "Gy",
        PieceType.Gyaraly => "Gr",
        PieceType.Futo    => "F",
        PieceType.Furaly  => "Fr",
        PieceType.Huszar  => "H",
        PieceType.Fuszar  => "Fs",
        PieceType.Bastya  => "B",
        PieceType.Hustya  => "Hs",
        PieceType.Vezer   => "V",
                PieceType.Huzer   => "Hz",
        _                 => "?"
    };
}
#endif
