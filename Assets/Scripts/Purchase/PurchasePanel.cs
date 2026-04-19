using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Vásárlás panel főscript.
/// UR-B-APT, UR-B-AG, UR-B-PL, UR-B-RB teljes implementációja.
/// Az Init(collectionPhaseLength, completedPurchases, gold) hívással indítható.
/// </summary>
public class PurchasePanel : MonoBehaviour
{
    // ── Runtime state ──────────────────────────────────────────────────────
    private int goldAmount;
    private int completedPurchases;
    private int maxPurchases;  // figura gyűjtő fázis hossza
    private List<ChessPieceData> ownedPieces = new List<ChessPieceData>();

    // ── UI References (script-generated) ──────────────────────────────────
    private PurchaseBoardUI boardUI;
    private TextMeshProUGUI goldLabel;
    private Transform marketListContent;
    private Button readyButton;
    private TextMeshProUGUI readyButtonLabel;
    private List<Button> buyButtons = new List<Button>();

    // ── Lifecycle ──────────────────────────────────────────────────────────

private void Awake() { /* UI a PurchasePanelBuilder editor tool által épül fel, ne itt */ }

    private void OnEnable()
    {
        RefreshGoldLabel();
        RefreshMarketButtons();
    }

    // ── Init ───────────────────────────────────────────────────────────────

    /// <summary>Hívd meg a figura gyűjtő fázis indításakor.</summary>
public void Init(int collectionPhaseLength, int completedPurchasesCount, int startingGold,
        System.Collections.Generic.List<ChessPieceData> startingPieces = null)
    {
        maxPurchases       = collectionPhaseLength;
        completedPurchases = completedPurchasesCount;
        goldAmount         = startingGold;
        ownedPieces.Clear();

        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);
        buyButtons.Clear();
        goldLabel         = null;
        marketListContent = null;
        readyButton       = null;
        readyButtonLabel  = null;

        BuildUI();

        // Kezdő figurák feltérképezése a táblára
        if (startingPieces != null)
        {
            foreach (var p in startingPieces)
            {
                ownedPieces.Add(p);
                if (p.col >= 0 && p.col < 8 && p.row >= 0 && p.row < 8)
                    boardUI?.PlacePiece(p, p.col, p.row);
                else
                    boardUI?.PlacePieceAtFirstEmpty(p);
            }
        }

        StartCoroutine(LateRefresh());
    }

    private System.Collections.IEnumerator LateRefresh()
    {
        // Var egy frame-et hogy a Layout rendszer kiszamolja a meretet
        yield return null;
        RefreshGoldLabel();
        RefreshMarketButtons();
        RefreshReadyButton();
        // Layout ujraszamolas a ScrollRect tartalmara
        if (marketListContent != null)
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(
                marketListContent.GetComponent<RectTransform>());
    }

    // ── UI Build ───────────────────────────────────────────────────────────

private void BuildUI()
    {
        var rt = GetComponent<RectTransform>();
        if (rt == null) rt = gameObject.AddComponent<RectTransform>();

        // Háttérszín (megegyezik a többi panel színével)
        var bg = GetComponent<Image>() ?? gameObject.AddComponent<Image>();
        bg.color = new Color(0.09f, 0.09f, 0.12f, 1f);

        // ── Left: Board area (58% szélesség) ──
        var boardAreaGO = new GameObject("BoardArea", typeof(RectTransform));
        boardAreaGO.transform.SetParent(transform, false);
        var boardAreaRT = boardAreaGO.GetComponent<RectTransform>();
        boardAreaRT.anchorMin = new Vector2(0, 0);
        boardAreaRT.anchorMax = new Vector2(0.58f, 1);
        boardAreaRT.offsetMin = new Vector2(15, 15);
        boardAreaRT.offsetMax = new Vector2(-8, -15);

        // Board grid container
        var boardGridGO = new GameObject("BoardGrid", typeof(RectTransform));
        boardGridGO.transform.SetParent(boardAreaGO.transform, false);
        var boardGridRT = boardGridGO.GetComponent<RectTransform>();
        boardGridRT.anchorMin = new Vector2(0, 0);
        boardGridRT.anchorMax = new Vector2(1, 1);
        boardGridRT.offsetMin = Vector2.zero;
        boardGridRT.offsetMax = Vector2.zero;
        var arf = boardGridGO.AddComponent<AspectRatioFitter>();
        arf.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        arf.aspectRatio = 1f;

        boardUI = boardGridGO.AddComponent<PurchaseBoardUI>();
        boardUI.Init(boardGridRT);

        // ── Right: Side panel (42% szélesség) ──
        var rightPanelGO = new GameObject("RightPanel", typeof(RectTransform));
        rightPanelGO.transform.SetParent(transform, false);
        var rightPanelRT = rightPanelGO.GetComponent<RectTransform>();
        rightPanelRT.anchorMin = new Vector2(0.58f, 0);
        rightPanelRT.anchorMax = new Vector2(1, 1);
        rightPanelRT.offsetMin = new Vector2(8, 15);
        rightPanelRT.offsetMax = new Vector2(-15, -15);

        BuildRightPanel(rightPanelGO.transform, rightPanelRT);

        // Eladási zóna beállítása: a jobb oldali panel a sell target
        if (boardUI != null && rightPanelRT != null)
            boardUI.SetSellZone(rightPanelRT, SellPiece);
    }

private void BuildRightPanel(Transform parent, RectTransform parentRT)
    {
        // ── Gold display (top 8%) ──
        var goldAreaGO = new GameObject("GoldArea", typeof(RectTransform), typeof(CanvasRenderer));
        goldAreaGO.transform.SetParent(parent, false);
        var goldAreaRT = goldAreaGO.GetComponent<RectTransform>();
        goldAreaRT.anchorMin = new Vector2(0, 0.92f);
        goldAreaRT.anchorMax = new Vector2(1, 1f);
        goldAreaRT.offsetMin = Vector2.zero;
        goldAreaRT.offsetMax = Vector2.zero;
        goldAreaGO.AddComponent<Image>().color = new Color(0.18f, 0.15f, 0.05f, 1f);

        var goldRowGO = new GameObject("GoldRow", typeof(RectTransform));
        goldRowGO.transform.SetParent(goldAreaGO.transform, false);
        var goldRowRT = goldRowGO.GetComponent<RectTransform>();
        goldRowRT.anchorMin = new Vector2(0.04f, 0.05f);
        goldRowRT.anchorMax = new Vector2(0.96f, 0.95f);
        goldRowRT.offsetMin = Vector2.zero;
        goldRowRT.offsetMax = Vector2.zero;
        var goldHLG = goldRowGO.AddComponent<HorizontalLayoutGroup>();
        goldHLG.spacing = 6f;
        goldHLG.childAlignment = TextAnchor.MiddleLeft;
        goldHLG.childForceExpandWidth  = false;
        goldHLG.childForceExpandHeight = true;
        goldHLG.childControlWidth  = true;
        goldHLG.childControlHeight = true;

        var goldNumGO = new GameObject("GoldLabel", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        goldNumGO.transform.SetParent(goldRowGO.transform, false);
        goldLabel = goldNumGO.GetComponent<TextMeshProUGUI>();
        goldLabel.text = "0";
        goldLabel.enableAutoSizing = true;
        goldLabel.fontSizeMin = 10;
        goldLabel.fontSizeMax = 72;
        goldLabel.color = new Color(1f, 0.85f, 0.2f);
        goldLabel.alignment = TextAlignmentOptions.MidlineLeft;
        var goldNumLE = goldNumGO.AddComponent<LayoutElement>();
        goldNumLE.flexibleWidth = 0;
        goldNumLE.preferredWidth = -1;

        var coinHudGO = new GameObject("GoldCoinIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        coinHudGO.transform.SetParent(goldRowGO.transform, false);
        var coinHudImg = coinHudGO.GetComponent<Image>();
        coinHudImg.sprite = GoldCoinTexture.Create();
        coinHudImg.preserveAspect = true;
        var coinHudLE = coinHudGO.AddComponent<LayoutElement>();
        coinHudLE.preferredWidth  = 26f;
        coinHudLE.preferredHeight = 26f;

        // ── Scroll area (27% → 92%) ──
        const float itemH   = 120f;
        const float spacing = 6f;
        const float padV    = 8f;
        int   count  = ChessPieceData.Catalogue.Length;
        float totalH = padV + count * itemH + (count - 1) * spacing + padV;

        var scrollGO = new GameObject("MarketScroll", typeof(RectTransform), typeof(CanvasRenderer));
        scrollGO.transform.SetParent(parent, false);
        var scrollRT = scrollGO.GetComponent<RectTransform>();
        scrollRT.anchorMin = new Vector2(0, 0.27f);
        scrollRT.anchorMax = new Vector2(1, 0.92f);
        scrollRT.offsetMin = Vector2.zero;
        scrollRT.offsetMax = Vector2.zero;
        scrollGO.AddComponent<Image>().color = new Color(0.08f, 0.08f, 0.11f, 1f);
        var scrollRect = scrollGO.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.scrollSensitivity = 20;

        var viewportGO = new GameObject("Viewport", typeof(RectTransform), typeof(CanvasRenderer));
        viewportGO.transform.SetParent(scrollGO.transform, false);
        var viewportRT = viewportGO.GetComponent<RectTransform>();
        viewportRT.anchorMin = Vector2.zero;
        viewportRT.anchorMax = Vector2.one;
        viewportRT.offsetMin = Vector2.zero;
        viewportRT.offsetMax = Vector2.zero;
        viewportGO.AddComponent<Image>().color = new Color(0.08f, 0.08f, 0.11f, 1f);
        viewportGO.AddComponent<Mask>().showMaskGraphic = false;

        var contentGO = new GameObject("Content", typeof(RectTransform));
        contentGO.transform.SetParent(viewportGO.transform, false);
        var contentRT = contentGO.GetComponent<RectTransform>();
        contentRT.anchorMin        = new Vector2(0, 1);
        contentRT.anchorMax        = new Vector2(1, 1);
        contentRT.pivot            = new Vector2(0.5f, 1);
        contentRT.anchoredPosition = Vector2.zero;
        contentRT.sizeDelta        = new Vector2(0, totalH);

        scrollRect.viewport = viewportRT;
        scrollRect.content  = contentRT;
        marketListContent   = contentGO.transform;

        BuildMarketItems(itemH, spacing, padV);

        // ── Versenyzők gomb (14% → 26%) ──
        var competitorsBtnGO = new GameObject("CompetitorsButton", typeof(RectTransform), typeof(CanvasRenderer));
        competitorsBtnGO.transform.SetParent(parent, false);
        var competitorsBtnRT = competitorsBtnGO.GetComponent<RectTransform>();
        competitorsBtnRT.anchorMin = new Vector2(0, 0.14f);
        competitorsBtnRT.anchorMax = new Vector2(1, 0.26f);
        competitorsBtnRT.offsetMin = new Vector2(0, 4);
        competitorsBtnRT.offsetMax = new Vector2(0, -4);
        competitorsBtnGO.AddComponent<Image>().color = new Color(0.15f, 0.35f, 0.60f);
        var competitorsBtn = competitorsBtnGO.AddComponent<Button>();
        competitorsBtn.onClick.AddListener(OnCompetitorsClicked);
        var compLabelGO = CreateLabel(competitorsBtnGO.transform, "CompetitorsBtnLabel", "Versenyz\u0151k",
            Vector2.zero, Vector2.one, 36, TextAlignmentOptions.Center);
        var compTMP = compLabelGO.GetComponent<TextMeshProUGUI>();
        compTMP.enableAutoSizing = true;
        compTMP.fontSizeMin = 10;
        compTMP.fontSizeMax = 72;
        compTMP.fontStyle = FontStyles.Bold;

        // ── Ready button (1% → 13%) ──
        var readyGO = new GameObject("ReadyButton", typeof(RectTransform), typeof(CanvasRenderer));
        readyGO.transform.SetParent(parent, false);
        var readyRT = readyGO.GetComponent<RectTransform>();
        readyRT.anchorMin = new Vector2(0, 0.00f);
        readyRT.anchorMax = new Vector2(1, 0.12f);
        readyRT.offsetMin = new Vector2(0, 4);
        readyRT.offsetMax = new Vector2(0, -4);
        readyGO.AddComponent<Image>().color = new Color(0.15f, 0.55f, 0.2f);
        readyButton = readyGO.AddComponent<Button>();
        var rc = readyButton.colors;
        rc.disabledColor = new Color(0.3f, 0.3f, 0.3f);
        readyButton.colors = rc;
        readyButton.onClick.AddListener(OnReadyClicked);
        var readyLabelGO = CreateLabel(readyGO.transform, "ReadyLabel", "Kész",
            Vector2.zero, Vector2.one, 36, TextAlignmentOptions.Center);
        readyButtonLabel = readyLabelGO.GetComponent<TextMeshProUGUI>();
        readyButtonLabel.enableAutoSizing = true;
        readyButtonLabel.fontSizeMin = 10;
        readyButtonLabel.fontSizeMax = 72;
        readyButtonLabel.fontStyle = FontStyles.Bold;
    }

private void BuildMarketItems(float itemH = 70f, float spacing = 6f, float padV = 8f)
    {
        buyButtons.Clear();
        float yOffset = -padV;

        foreach (var piece in ChessPieceData.Catalogue)
        {
            var p = piece;

            var rowGO = new GameObject($"MarketItem_{p.type}", typeof(RectTransform), typeof(CanvasRenderer));
            rowGO.transform.SetParent(marketListContent, false);
            var rowRT = rowGO.GetComponent<RectTransform>();
            rowRT.anchorMin        = new Vector2(0, 1);
            rowRT.anchorMax        = new Vector2(1, 1);
            rowRT.pivot            = new Vector2(0.5f, 1);
            rowRT.anchoredPosition = new Vector2(0, yOffset);
            rowRT.sizeDelta        = new Vector2(0, itemH);
            yOffset -= (itemH + spacing);
            rowGO.AddComponent<Image>().color = new Color(0.18f, 0.18f, 0.22f);

            // Figura ikon
            var iconGO = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            iconGO.transform.SetParent(rowGO.transform, false);
            var iconRT = iconGO.GetComponent<RectTransform>();
            iconRT.anchorMin = new Vector2(0f, 0f);
            iconRT.anchorMax = new Vector2(0.16f, 1f);
            iconRT.offsetMin = new Vector2(6, 20);
            iconRT.offsetMax = new Vector2(-2, -20);
            var iconImg = iconGO.GetComponent<Image>();
            iconImg.sprite = PieceSprites.Get(p.type);
            iconImg.preserveAspect = true;
            iconImg.color = Color.white;

            // Nev (felső fele)
            var nameGO = CreateLabel(rowGO.transform, "NameLabel", p.displayName,
                new Vector2(0.18f, 0.50f), new Vector2(0.62f, 1f), 22, TextAlignmentOptions.MidlineLeft);
            var nameTMP = nameGO.GetComponent<TextMeshProUGUI>();
            nameTMP.enableAutoSizing = true;
            nameTMP.fontSizeMin = 10;
            nameTMP.fontSizeMax = 36;

            // Ar: szam + erme ikon (alsó fele)
            var priceRowGO = new GameObject("PriceRow", typeof(RectTransform));
            priceRowGO.transform.SetParent(rowGO.transform, false);
            var priceRowRT = priceRowGO.GetComponent<RectTransform>();
            priceRowRT.anchorMin = new Vector2(0.18f, 0f);
            priceRowRT.anchorMax = new Vector2(0.62f, 0.50f);
            priceRowRT.offsetMin = new Vector2(0, 20);
            priceRowRT.offsetMax = new Vector2(0, 0);
            var priceHLG = priceRowGO.AddComponent<HorizontalLayoutGroup>();
            priceHLG.spacing               = 4f;
            priceHLG.childAlignment        = TextAnchor.MiddleLeft;
            priceHLG.childForceExpandWidth  = false;
            priceHLG.childForceExpandHeight = true;
            priceHLG.childControlWidth      = true;
            priceHLG.childControlHeight     = true;

            var priceNumGO = new GameObject("PriceLabel", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            priceNumGO.transform.SetParent(priceRowGO.transform, false);
            var priceTMP = priceNumGO.GetComponent<TextMeshProUGUI>();
            priceTMP.text = $"{p.price}";
            priceTMP.enableAutoSizing = true;
            priceTMP.fontSizeMin = 10;
            priceTMP.fontSizeMax = 36;
            priceTMP.color = new Color(1f, 0.85f, 0.2f);
            priceTMP.alignment = TextAlignmentOptions.MidlineLeft;
            var priceLE = priceNumGO.AddComponent<LayoutElement>();
            priceLE.flexibleWidth  = 0;
            priceLE.preferredWidth = -1;

            var pCoinGO = new GameObject("CoinIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            pCoinGO.transform.SetParent(priceRowGO.transform, false);
            var pCoinImg = pCoinGO.GetComponent<Image>();
            pCoinImg.sprite = GoldCoinTexture.Create();
            pCoinImg.preserveAspect = true;
            var pCoinLE = pCoinGO.AddComponent<LayoutElement>();
            pCoinLE.preferredWidth  = 18f;
            pCoinLE.preferredHeight = 18f;

            // Vásárlás gomb
            var btnGO = new GameObject("BuyButton", typeof(RectTransform), typeof(CanvasRenderer));
            btnGO.transform.SetParent(rowGO.transform, false);
            var btnRT = btnGO.GetComponent<RectTransform>();
            btnRT.anchorMin = new Vector2(0.63f, 0f);
            btnRT.anchorMax = new Vector2(0.99f, 1f);
            btnRT.offsetMin = new Vector2(0, 20);
            btnRT.offsetMax = new Vector2(-4, -20);
            btnGO.AddComponent<Image>().color = new Color(0.15f, 0.45f, 0.7f);
            var btn = btnGO.AddComponent<Button>();
            var bc = btn.colors;
            bc.disabledColor = new Color(0.25f, 0.25f, 0.25f);
            btn.colors = bc;
            var pCopy = p;
            btn.onClick.AddListener(() => OnBuyClicked(pCopy));
            var btnLabelGO = CreateLabel(btnGO.transform, "BtnLabel", "Vásárlás",
                Vector2.zero, Vector2.one, 20, TextAlignmentOptions.Center);
            var btnTMP = btnLabelGO.GetComponent<TextMeshProUGUI>();
            btnTMP.enableAutoSizing = true;
            btnTMP.fontSizeMin = 10;
            btnTMP.fontSizeMax = 36;

            buyButtons.Add(btn);
        }
    }

    // ── Logic ──────────────────────────────────────────────────────────────

    /// <summary>UR-B-PL-5, UR-B-PL-6: vásárlás gomb aktív-e</summary>
    public bool CanBuyPiece(ChessPieceData piece)
    {
        if (goldAmount < piece.price) return false;          // UR-B-PL-5
        if (boardUI != null && boardUI.IsFirstTwoRowsFull()) return false;  // UR-B-PL-6
        return true;
    }

    /// <summary>UR-B-PL-7, UR-B-PL-8</summary>
    public void BuyPiece(ChessPieceData piece)
    {
        if (!CanBuyPiece(piece)) return;

        goldAmount -= piece.price;                  // UR-B-PL-8
        var newPiece = piece.Clone();
        ownedPieces.Add(newPiece);
        boardUI?.PlacePieceAtFirstEmpty(newPiece);  // UR-B-PL-7

        RefreshGoldLabel();
        RefreshMarketButtons();
        RefreshReadyButton();
    }

    /// <summary>Eladja a figurát a megadott pozícióról. Kiraly nem adható el.</summary>
    public void SellPiece(int col, int row)
    {
        var piece = boardUI?.GetPieceAt(col, row);
        if (piece == null) return;
        if (piece.type == PieceType.Kiraly) return; // Király nem adható el

        boardUI.RemovePiece(col, row);
        ownedPieces.Remove(piece);
        goldAmount += piece.price;

        RefreshGoldLabel();
        RefreshMarketButtons();
        RefreshReadyButton();
    }

    private void OnCompetitorsClicked()
    {
        PanelManager.Instance.GoToCompetitorList();
    }

    
private void OnBuyClicked(ChessPieceData piece) => BuyPiece(piece);

    /// <summary>UR-B-RB-1..3</summary>
    public void OnReadyClicked()
    {
        // A versenyző saját figuráit frissítjük a táblán lévő aktuális pozíciókkal
        var human = GameSession.Instance?.HumanPlayer;
        if (human != null)
        {
            human.ownedPieces.Clear();
            foreach (var p in ownedPieces)
                human.ownedPieces.Add(p);
            human.gold = goldAmount;
        }

        completedPurchases++;
        Debug.Log($"[PurchasePanel] Kész gomb megnyomva. Befejezett vásárlások: {completedPurchases}/{maxPurchases}");

        var session = GameSession.Instance;
        if (session == null)
        {
            PanelManager.Instance.GoToMainMenu();
            return;
        }

        // Párosítás generálása és AI vs AI meccsek szimulálása
        session.GeneratePairings();
        session.SimulateAIMatches();

        // AI vásárlás minden AI versenyzőnél
        foreach (var ai in session.GetAllAI())
        {
            var aiCtrl = new AiPurchaseController(ai);
            aiCtrl.BuyPieces();
        }

        // Emberi játékos ellenfele
        Competitor white = human;
        Competitor black = session.GetHumanOpponent();

        // Ha nincs ellenfél (bye), hozzunk létre egy ideiglenes AI versenyzőt
        if (black == null)
        {
            black = new Competitor(99, "Gép", Competitor.ControlType.AI, startingGold: 0);
            var kiraly = Competitor.CreateKiraly();
            kiraly.col = 4; kiraly.row = 0;
            black.ownedPieces.Add(kiraly);
        }

        int timeLimit = session.TimeLimitSeconds;
        PanelManager.Instance.GoToGamePanel(white, black, timeLimit);

        RefreshReadyButton();
    }

    // ── UI Refresh ─────────────────────────────────────────────────────────

private void RefreshGoldLabel()
    {
        if (goldLabel != null)
            goldLabel.text = $"{goldAmount}";
    }

    private void RefreshMarketButtons()
    {
        for (int i = 0; i < buyButtons.Count; i++)
        {
            if (i < ChessPieceData.Catalogue.Length)
                buyButtons[i].interactable = CanBuyPiece(ChessPieceData.Catalogue[i]);
        }
    }

private void RefreshReadyButton()
    {
        if (readyButton == null) return;
        readyButton.interactable = true;
        if (readyButtonLabel != null)
        {
            readyButtonLabel.text = (completedPurchases >= maxPurchases - 1 && maxPurchases > 0)
                ? "Verseny fázis"
                : "Kész";
        }
    }

    // ── Getters (figura gyűjtő fázis számára) ──────────────────────────────

    public int GetGold() => goldAmount;
    public void SetGold(int amount) { goldAmount = amount; RefreshGoldLabel(); RefreshMarketButtons(); }
    public List<ChessPieceData> GetOwnedPieces() => ownedPieces;

    // ── Helpers ────────────────────────────────────────────────────────────

    private static GameObject CreateLabel(Transform parent, string name, string text,
        Vector2 anchorMin, Vector2 anchorMax, float fontSize, TextAlignmentOptions align)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = Color.white;
        tmp.alignment = align;
        return go;
    }
}
