using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// Versenyzők listája panel.
/// Felsorolja az összes versenyzőt. Egér ráhúzásakor sakktábla tooltip jelenik meg.
/// </summary>
public class CompetitorListPanel : MonoBehaviour
{
    private RectTransform tooltipRT;
    private TooltipBoardUI tooltipBoard;
    private GameObject tooltipGO;

    // ── Lifecycle ─────────────────────────────────────────────────────────

private void OnEnable()
    {
        // Panel gyerekek törlése
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        // Canvas-szintű tooltip törlése (ha még létezik előző példányból)
        if (tooltipGO != null) { Destroy(tooltipGO); tooltipGO = null; }
        tooltipBoard = null;
        tooltipRT    = null;

        BuildUI();
    }

    // ── UI BUILD ──────────────────────────────────────────────────────────

    private void BuildUI()
    {
        // Sötét háttér
        var bg = gameObject.GetComponent<Image>() ?? gameObject.AddComponent<Image>();
        bg.color = new Color(0.09f, 0.09f, 0.12f, 1f);

        // ── Fázis / forduló felirat ──
        var session = GameSession.Get();
        string phaseText = "";
        if (ShowPhaseLabel && session != null && session.Competitors.Count > 0)
        {
            int collectionGames = session.CollectionPhaseLength - 1;
            bool isCollection = session.CurrentRound < collectionGames;
            if (isCollection)
            {
                int roundDisplay = session.CurrentRound + 1;
                phaseText = $"Gyűjtési fázis ({collectionGames} forduló) - {roundDisplay}. forduló";
            }
            else
            {
                int tRound = session.CurrentRound - collectionGames + 1;
                phaseText = $"Verseny fázis ({session.TournamentPhaseLength} forduló) - {tRound}. forduló";
            }
        }
        var phaseGO = NewLabel(transform, "PhaseLabel", phaseText,
            new Vector2(0.01f, 0.93f), new Vector2(0.99f, 1f), 20, TextAlignmentOptions.Center);
        phaseGO.GetComponent<TextMeshProUGUI>().color = new Color(0.95f, 0.85f, 0.4f);
        phaseGO.GetComponent<TextMeshProUGUI>().fontStyle = FontStyles.Bold;

        // ── Vissza gomb ──
        NewButton(transform, "BackBtn", "Vissza",
            new Vector2(0.01f, 0.01f), new Vector2(0.15f, 0.07f),
            new Color(0.22f, 0.22f, 0.28f), OnBackClicked);

        // ── Fejléc ──
        BuildHeader();

        // ── Versenyzők görgetős listája ──
        BuildScrollList();

        // ── Tooltip (alapból rejtett) ──
        BuildTooltip();
    }

    private void BuildHeader()
    {
        var go = new GameObject("Header", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(transform, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.01f, 0.83f);
        rt.anchorMax = new Vector2(0.99f, 0.88f);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = new Color(0.18f, 0.18f, 0.24f);

        // oszlopfejlécek
        Col(go.transform, "H_Id",    "#",        0.00f, 0.06f, 13);
        Col(go.transform, "H_Name",  "Név",      0.07f, 0.45f, 13, TextAlignmentOptions.MidlineLeft);
        Col(go.transform, "H_Type",  "Típus",    0.46f, 0.62f, 13);
        Col(go.transform, "H_Pts",   "Pontok",   0.63f, 0.80f, 13);
        Col(go.transform, "H_Piece", "Figurák",  0.81f, 1.00f, 13);
    }

private void BuildScrollList()
    {
        var scrollGO = new GameObject("Scroll", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        scrollGO.transform.SetParent(transform, false);
        var scrollRT = scrollGO.GetComponent<RectTransform>();
        scrollRT.anchorMin = new Vector2(0.01f, 0.09f);
        scrollRT.anchorMax = new Vector2(0.99f, 0.83f);
        scrollRT.offsetMin = scrollRT.offsetMax = Vector2.zero;
        scrollGO.GetComponent<Image>().color = new Color(0.06f, 0.06f, 0.09f);

        var sr = scrollGO.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical   = true;
        sr.scrollSensitivity = 25;

        var vpGO = new GameObject("Viewport", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Mask));
        vpGO.transform.SetParent(scrollGO.transform, false);
        var vpRT = vpGO.GetComponent<RectTransform>();
        vpRT.anchorMin = Vector2.zero; vpRT.anchorMax = Vector2.one;
        vpRT.offsetMin = vpRT.offsetMax = Vector2.zero;
        vpGO.GetComponent<Image>().color = new Color(0.06f, 0.06f, 0.09f);
        vpGO.GetComponent<Mask>().showMaskGraphic = false;
        sr.viewport = vpRT;

        var competitors = GameSession.Get()?.Competitors;
        int count = competitors?.Count ?? 0;
        const float ROW_H = 150f, PAD = 3f;
        float totalH = count * (ROW_H + PAD) + PAD;

        var ctGO = new GameObject("Content", typeof(RectTransform));
        ctGO.transform.SetParent(vpGO.transform, false);
        var ctRT = ctGO.GetComponent<RectTransform>();
        ctRT.anchorMin = new Vector2(0f, 1f);
        ctRT.anchorMax = new Vector2(1f, 1f);
        ctRT.pivot     = new Vector2(0.5f, 1f);
        ctRT.anchoredPosition = Vector2.zero;
        ctRT.sizeDelta = new Vector2(0, Mathf.Max(totalH, 100f));
        sr.content = ctRT;

        if (competitors == null) return;

        float y = -PAD;
        for (int i = 0; i < competitors.Count; i++)
        {
            BuildRow(ctGO.transform, competitors[i], i, y, ROW_H, sr);
            y -= ROW_H + PAD;
        }
    }

private void BuildRow(Transform parent, Competitor c, int idx, float y, float rowH, ScrollRect sr)
    {
        var rowGO = new GameObject($"Row_{c.id}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        rowGO.transform.SetParent(parent, false);
        var rowRT = rowGO.GetComponent<RectTransform>();
        rowRT.anchorMin = new Vector2(0f, 1f);
        rowRT.anchorMax = new Vector2(1f, 1f);
        rowRT.pivot     = new Vector2(0.5f, 1f);
        rowRT.anchoredPosition = new Vector2(0, y);
        rowRT.sizeDelta = new Vector2(0, rowH);
        var rowImg = rowGO.GetComponent<Image>();
        rowImg.color = (idx % 2 == 0)
            ? new Color(0.13f, 0.13f, 0.17f)
            : new Color(0.16f, 0.16f, 0.21f);
        rowImg.raycastTarget = true;

        if (c.IsHuman)
        {
            var strip = new GameObject("Strip", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            strip.transform.SetParent(rowGO.transform, false);
            var sRT = strip.GetComponent<RectTransform>();
            sRT.anchorMin = new Vector2(0f, 0f);
            sRT.anchorMax = new Vector2(0.004f, 1f);
            sRT.offsetMin = sRT.offsetMax = Vector2.zero;
            strip.GetComponent<Image>().color = new Color(0.25f, 0.85f, 0.35f);
        }

        Color nameColor = c.IsHuman ? new Color(0.4f, 1f, 0.5f) : Color.white;
        Color typeColor = c.IsHuman ? new Color(0.4f, 1f, 0.5f) : new Color(0.55f, 0.78f, 1f);

        RowLabel(rowGO.transform, "IdLbl",    $"{c.id + 1}",
            0.00f, 0.06f, 13, TextAlignmentOptions.Center, Color.white);
        RowLabel(rowGO.transform, "NameLbl",  c.name,
            0.07f, 0.45f, 14, TextAlignmentOptions.MidlineLeft, nameColor);
        RowLabel(rowGO.transform, "TypeLbl",  c.IsHuman ? "Ember" : "Gép",
            0.46f, 0.62f, 13, TextAlignmentOptions.Center, typeColor);
        RowLabel(rowGO.transform, "PtsLbl",   $"{c.points}",
            0.63f, 0.80f, 13, TextAlignmentOptions.Center, Color.white);
        RowLabel(rowGO.transform, "PieceLbl", $"{c.ownedPieces.Count}",
            0.81f, 1.00f, 13, TextAlignmentOptions.Center, Color.white);

        // RowHoverTrigger: Pointer Enter/Exit + Scroll továbbítás
        var hover = rowGO.AddComponent<RowHoverTrigger>();
        hover.Init(c, this, sr);
    }

    // ── TOOLTIP ──────────────────────────────────────────────────────────

private void BuildTooltip()
    {
        var canvas = GetComponentInParent<Canvas>();
        var tooltipParent = canvas != null ? canvas.transform : transform;

        tooltipGO = new GameObject("CompetitorTooltip",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        tooltipGO.transform.SetParent(tooltipParent, false);

        tooltipRT = tooltipGO.GetComponent<RectTransform>();
        tooltipRT.anchorMin = new Vector2(0.5f, 0.5f);
        tooltipRT.anchorMax = new Vector2(0.5f, 0.5f);
        tooltipRT.pivot     = new Vector2(0f, 1f);
        tooltipRT.sizeDelta = new Vector2(280f, 280f);

        tooltipGO.GetComponent<Image>().color = new Color(0.07f, 0.07f, 0.11f, 0.97f);
        AddOutline(tooltipGO);

        var boardGO = new GameObject("TT_Board", typeof(RectTransform));
        boardGO.transform.SetParent(tooltipGO.transform, false);
        var boardRT = boardGO.GetComponent<RectTransform>();
        boardRT.anchorMin = new Vector2(0.03f, 0.03f);
        boardRT.anchorMax = new Vector2(0.97f, 0.97f);
        boardRT.offsetMin = boardRT.offsetMax = Vector2.zero;
        var arf = boardGO.AddComponent<AspectRatioFitter>();
        arf.aspectMode  = AspectRatioFitter.AspectMode.FitInParent;
        arf.aspectRatio = 1f;

        tooltipBoard = boardGO.AddComponent<TooltipBoardUI>();
        tooltipBoard.Init(boardRT);

        tooltipGO.SetActive(false);
        tooltipGO.transform.SetAsLastSibling();
    }

    private static void AddOutline(GameObject go)
    {
        var outline = new GameObject("Outline", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        outline.transform.SetParent(go.transform, false);
        var oRT = outline.GetComponent<RectTransform>();
        oRT.anchorMin = Vector2.zero; oRT.anchorMax = Vector2.one;
        oRT.offsetMin = new Vector2(-2f, -2f);
        oRT.offsetMax = new Vector2(2f, 2f);
        outline.GetComponent<Image>().color = new Color(0.4f, 0.4f, 0.6f, 0.8f);
        outline.transform.SetAsFirstSibling();
    }

public void ShowTooltip(Competitor c, Vector2 screenPos)
    {
        if (tooltipGO == null || tooltipRT == null) return;

        var canvas = GetComponentInParent<Canvas>();
        if (canvas == null) return;
        Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        // Tooltip mérete képernyő pixelekben (Canvas scale figyelembevételével)
        float scaleFactor = canvas.scaleFactor > 0 ? canvas.scaleFactor : 1f;
        float tw = tooltipRT.sizeDelta.x * scaleFactor;
        float th = tooltipRT.sizeDelta.y * scaleFactor;
        float ox = 12f;
        float oy = 0f;

        // Képernyő határellenőrzés pixelekben
        if (screenPos.x + ox + tw > Screen.width  - 8f) ox = -(tw + 12f);
        if (screenPos.y + oy - th < 8f)               oy = th - screenPos.y + 8f;

        // Screen pozició → world pozició (Overlay canvas-nál z=0)
        Vector3 worldPos;
        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            worldPos = new Vector3(screenPos.x + ox, screenPos.y + oy, 0f);
        }
        else
        {
            worldPos = cam.ScreenToWorldPoint(
                new Vector3(screenPos.x + ox, screenPos.y + oy,
                    Vector3.Distance(cam.transform.position, canvas.transform.position)));
        }

        tooltipRT.position = worldPos;
        tooltipBoard.ShowPieces(c.ownedPieces);
        tooltipGO.SetActive(true);
        tooltipGO.transform.SetAsLastSibling();
    }

public void HideTooltip()
    {
        if (tooltipGO != null) tooltipGO.SetActive(false);
    }

    // ── Navigáció ─────────────────────────────────────────────────────────

    protected virtual bool ShowPhaseLabel => true;

public virtual void OnBackClicked()
    {
        PanelManager.Instance.GoBack();
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private static GameObject NewLabel(Transform parent, string name, string text,
        Vector2 aMin, Vector2 aMax, float fs, TextAlignmentOptions align)
    {
        var go = new GameObject(name,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text; tmp.fontSize = fs;
        tmp.color = Color.white; tmp.alignment = align;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 10;
        tmp.fontSizeMax = 72;
        return go;
    }

    // Header oszlop segédmetódus
    private static void Col(Transform parent, string name, string text,
        float xMin, float xMax, float fs,
        TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        NewLabel(parent, name, text,
            new Vector2(xMin, 0f), new Vector2(xMax, 1f), fs, align)
            .GetComponent<TextMeshProUGUI>().color = new Color(0.7f, 0.7f, 0.8f);
    }

    // Sor oszlop segédmetódus
    private static void RowGoldCell(Transform parent, int gold, float xMin, float xMax, Color color)
    {
        var go = new GameObject("GoldLbl", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(xMin, 0f);
        rt.anchorMax = new Vector2(xMax, 1f);
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        var hlg = go.AddComponent<UnityEngine.UI.HorizontalLayoutGroup>();
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.spacing = 3f;
        hlg.childForceExpandWidth  = false;
        hlg.childForceExpandHeight = false;
        hlg.childControlWidth  = false;
        hlg.childControlHeight = false;

        // Ikon
        var iconGO = new GameObject("Icon", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(UnityEngine.UI.Image));
        iconGO.transform.SetParent(go.transform, false);
        var iconRT = iconGO.GetComponent<RectTransform>();
        iconRT.sizeDelta = new Vector2(16f, 16f);
        var iconImg = iconGO.GetComponent<UnityEngine.UI.Image>();
        iconImg.sprite = GoldCoinTexture.Create();
        iconImg.preserveAspect = true;
        var iconLE = iconGO.AddComponent<UnityEngine.UI.LayoutElement>();
        iconLE.preferredWidth  = 16f;
        iconLE.preferredHeight = 16f;

        // Szám
        var numGO = new GameObject("Num", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(TMPro.TextMeshProUGUI));
        numGO.transform.SetParent(go.transform, false);
        var numRT = numGO.GetComponent<RectTransform>();
        numRT.sizeDelta = new Vector2(32f, 20f);
        var tmp = numGO.GetComponent<TMPro.TextMeshProUGUI>();
        tmp.text      = $"{gold}";
        tmp.fontSize  = 13;
        tmp.color     = color;
        tmp.alignment = TMPro.TextAlignmentOptions.MidlineLeft;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 10;
        tmp.fontSizeMax = 72;
        var numLE = numGO.AddComponent<UnityEngine.UI.LayoutElement>();
        numLE.preferredWidth  = 32f;
        numLE.preferredHeight = 20f;
    }

    
private static void RowLabel(Transform parent, string name, string text,
        float xMin, float xMax, float fs, TextAlignmentOptions align, Color color)
    {
        var go = NewLabel(parent, name, text,
            new Vector2(xMin, 0f), new Vector2(xMax, 1f), fs, align);
        go.GetComponent<TextMeshProUGUI>().color = color;
    }

    private static void NewButton(Transform parent, string name, string text,
        Vector2 aMin, Vector2 aMax, Color bg, UnityEngine.Events.UnityAction onClick)
    {
        var go = new GameObject(name,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax;
        rt.offsetMin = new Vector2(5, 4);
        rt.offsetMax = new Vector2(-5, -4);
        go.GetComponent<Image>().color = bg;
        go.GetComponent<Button>().onClick.AddListener(onClick);
        NewLabel(go.transform, "Lbl", text,
            Vector2.zero, Vector2.one, 36, TextAlignmentOptions.Center);
    }
}

// ── Scroll-továbbító EventTrigger – ScrollRect-en belül is működik ──────────────────

/// <summary>
/// ScrollRect-en belüli row-hoz. Pointer Enter/Exit eseményeket kezel,
/// de a Scroll eseményeket továbbítja a szülő ScrollRect-nek.
/// </summary>
public class RowHoverTrigger : MonoBehaviour,
    UnityEngine.EventSystems.IPointerEnterHandler,
    UnityEngine.EventSystems.IPointerExitHandler,
    UnityEngine.EventSystems.IScrollHandler
{
    private Competitor          competitor;
    private CompetitorListPanel panel;
    private ScrollRect          parentScroll;

    public void Init(Competitor c, CompetitorListPanel p, ScrollRect sr)
    {
        competitor   = c;
        panel        = p;
        parentScroll = sr;
    }

    public void OnPointerEnter(UnityEngine.EventSystems.PointerEventData e)
        => panel.ShowTooltip(competitor, e.position);

    public void OnPointerExit(UnityEngine.EventSystems.PointerEventData e)
        => panel.HideTooltip();

    public void OnScroll(UnityEngine.EventSystems.PointerEventData e)
    {
        if (parentScroll != null)
            UnityEngine.EventSystems.ExecuteEvents.Execute(
                parentScroll.gameObject,
                e,
                UnityEngine.EventSystems.ExecuteEvents.scrollHandler);
    }
}

// ── Tooltip sakktábla ──────────────────────────────────────────────────────────

/// <summary>
/// Read-only 8x8 sakktábla a tooltip-hez. Figurákat megjelenít, drag nincs.
/// </summary>
public class TooltipBoardUI : MonoBehaviour
{
    private static readonly Color LightCell = new Color(0.93f, 0.85f, 0.70f);
    private static readonly Color DarkCell  = new Color(0.46f, 0.29f, 0.16f);

    private readonly GameObject[,] cells  = new GameObject[8, 8];
    private readonly GameObject[,] tokens = new GameObject[8, 8];

    public void Init(RectTransform parent)
    {
        var rt = GetComponent<RectTransform>() ?? gameObject.AddComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        BuildGrid();
    }

    private void BuildGrid()
    {
        for (int row = 0; row < 8; row++)
        for (int col = 0; col < 8; col++)
        {
            var cell = new GameObject($"C{col}{row}",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            cell.transform.SetParent(transform, false);
            var cRT = cell.GetComponent<RectTransform>();
            cRT.anchorMin = new Vector2(col / 8f,       row / 8f);
            cRT.anchorMax = new Vector2((col + 1) / 8f, (row + 1) / 8f);
            cRT.offsetMin = cRT.offsetMax = Vector2.zero;
            cell.GetComponent<Image>().color =
                ((col + row) % 2 == 0) ? DarkCell : LightCell;
            cells[col, row] = cell;
        }
    }

    public void ShowPieces(List<ChessPieceData> pieces)
    {
        // Korábbi tokenek törlése
        for (int r = 0; r < 8; r++)
        for (int c = 0; c < 8; c++)
        {
            if (tokens[c, r] == null) continue;
            Destroy(tokens[c, r]);
            tokens[c, r] = null;
        }

        if (pieces == null) return;

        foreach (var p in pieces)
        {
            int col = p.col, row = p.row;
            if (col < 0 || col > 7 || row < 0 || row > 7) continue;

            var token = new GameObject("Tok",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            token.transform.SetParent(cells[col, row].transform, false);
            var tRT = token.GetComponent<RectTransform>();
            tRT.anchorMin = new Vector2(0.05f, 0.05f);
            tRT.anchorMax = new Vector2(0.95f, 0.95f);
            tRT.offsetMin = tRT.offsetMax = Vector2.zero;
            var img = token.GetComponent<Image>();
            img.sprite = PieceSprites.Get(p.type);
            img.preserveAspect = true;
            img.color = Color.white;
            tokens[col, row] = token;
        }
    }
}
