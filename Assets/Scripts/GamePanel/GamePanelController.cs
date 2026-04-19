using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Parti panel vezérlő – egy sakkjátszmát jelenít meg két versenyző között.
/// Megjelenít: sakktáblát, játékos neveket, visszaszámláló órákat, lépéstörténetet.
/// A játék véget ér ha valamelyik versenyző mattot kap vagy lejár az ideje.
/// </summary>
public class GamePanelController : MonoBehaviour
{
    // ── Kötések (Inspector) ─────────────────────────────────────────────

    [Header("Játékos info – fehér (saját)")]
    public TextMeshProUGUI whiteNameLabel;
    public TextMeshProUGUI whiteTimerLabel;

    [Header("Játékos info – fekete (ellenfél)")]
    public TextMeshProUGUI blackNameLabel;
    public TextMeshProUGUI blackTimerLabel;

    [Header("Tábla")]
    public GameBoardUI boardUI;

    [Header("Állapot")]
    public TextMeshProUGUI statusLabel;

    [Header("Gombok")]
    public Button drawOfferButton;
    public Button resignButton;
    public Button backToMenuButton;
    public Button nextRoundButton;
    public Button competitorListButton;

    // ── Belső állapot ───────────────────────────────────────────────────

    public enum GameState { WhiteTurn, BlackTurn, Ended }
    private GameState _state = GameState.WhiteTurn;

    private float _whiteTimeLeft;
    private float _blackTimeLeft;
    private bool _timerRunning = false;

    // ── AI motor ─────────────────────────────────────────────────────────
    private ChessAI _chessAI;

    private Competitor _whitePlayer;
    private Competitor _blackPlayer;

    private volatile string _pendingVariantText = null;

    // ── Lépéstörténet ────────────────────────────────────────────────────
    private List<(string white, string black)> _moveHistory = new List<(string, string)>();
    private string _pendingWhiteMove = null;
    private RectTransform _historyContent;
    private ScrollRect _historyScroll;

    private const float ROW_H  = 48f;
    private const float ROW_PAD = 2f;

    // ── Dinamikus layout ──────────────────────────────────────────────────
    private RectTransform _sidePanelRT;
    private RectTransform _boardAreaRT;
    private RectTransform _rightPanelRT;

    // ── Public API ──────────────────────────────────────────────────────

    public void Init(Competitor white, Competitor black, int timeLimitSeconds)
    {
        BuildUI();

        _whitePlayer = white;
        _blackPlayer = black;
        _whiteTimeLeft = timeLimitSeconds;
        _blackTimeLeft = timeLimitSeconds;

        whiteNameLabel.text = white.name;
        blackNameLabel.text = black.name;

        UpdateTimerLabels();
        SetStatus("Fehér lép");

        _moveHistory.Clear();
        _pendingWhiteMove = null;

        bool vsAI = white.IsAI || black.IsAI;
        if (vsAI && drawOfferButton != null)
        {
            Destroy(drawOfferButton.gameObject);
            drawOfferButton = null;
        }

        if (drawOfferButton != null)
            drawOfferButton.onClick.AddListener(OnDrawOfferClicked);
        resignButton.onClick.AddListener(OnResignClicked);
        competitorListButton.onClick.AddListener(OnCompetitorListClicked);
        backToMenuButton.onClick.AddListener(OnBackToMenu);

        if (nextRoundButton == null && drawOfferButton != null)
        {
            var go = Instantiate(drawOfferButton.gameObject, drawOfferButton.transform.parent);
            go.name = "NextRoundButton";
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = drawOfferButton.GetComponent<RectTransform>().anchorMin;
            rt.anchorMax = drawOfferButton.GetComponent<RectTransform>().anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = go.GetComponent<UnityEngine.UI.Image>();
            if (img != null) img.color = new Color(0.1f, 0.5f, 0.1f, 1f);
            var lbl = go.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            if (lbl != null) lbl.text = "Következő forduló";
            nextRoundButton = go.GetComponent<Button>();
        }
        if (nextRoundButton != null)
        {
            nextRoundButton.onClick.AddListener(OnNextRoundClicked);
            nextRoundButton.gameObject.SetActive(false);
        }

        boardUI.Init(white.ownedPieces, black.ownedPieces, OnMoveMade);

        _chessAI = gameObject.GetComponent<ChessAI>();
        if (_chessAI == null)
            _chessAI = gameObject.AddComponent<ChessAI>();

        _state = GameState.WhiteTurn;
        _timerRunning = true;

        TriggerAIIfNeeded();
    }

    // ── UI Build ────────────────────────────────────────────────────────

    private void BuildUI()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        var bg = GetComponent<Image>() ?? gameObject.AddComponent<Image>();
        bg.color = new Color(0.09f, 0.09f, 0.12f, 1f);

        // ── Bal oldalsáv ──
        var sideGO = new GameObject("SidePanel", typeof(RectTransform));
        sideGO.transform.SetParent(transform, false);
        _sidePanelRT = sideGO.GetComponent<RectTransform>();
        BuildSidePanel(sideGO.transform);

        // ── Tábla középen ──
        var boardAreaGO = new GameObject("BoardArea", typeof(RectTransform));
        boardAreaGO.transform.SetParent(transform, false);
        _boardAreaRT = boardAreaGO.GetComponent<RectTransform>();
        BuildBoardArea(boardAreaGO.transform);

        // ── Jobb panel ──
        var rightGO = new GameObject("RightPanel", typeof(RectTransform));
        rightGO.transform.SetParent(transform, false);
        _rightPanelRT = rightGO.GetComponent<RectTransform>();
        BuildRightPanel(rightGO.transform);

        ApplyBoardLayout();
    }

    private void BuildSidePanel(Transform parent)
    {
        // ── Fekete (ellenfél) – legfelül ──
        var bkName = MakeColorBox(parent, "BlackName", 0.94f, 1.00f, new Color(0.13f, 0.13f, 0.18f));
        blackNameLabel = MakeTMP(bkName.transform, "BlackNameLbl", "Fekete",
            Vector2.zero, Vector2.one, 18f);
        blackNameLabel.fontStyle = FontStyles.Bold;
        blackNameLabel.alignment = TextAlignmentOptions.Center;

        var bkTimer = MakeColorBox(parent, "BlackTimer", 0.86f, 0.94f, new Color(0.18f, 0.18f, 0.24f));
        blackTimerLabel = MakeTMP(bkTimer.transform, "BlackTimerLbl", "10:00",
            Vector2.zero, Vector2.one, 30f);
        blackTimerLabel.fontStyle = FontStyles.Bold;
        blackTimerLabel.alignment = TextAlignmentOptions.Center;

        // ── Fehér (játékos) – legalul ──
        var whTimer = MakeColorBox(parent, "WhiteTimer", 0.06f, 0.14f, new Color(0.18f, 0.18f, 0.24f));
        whiteTimerLabel = MakeTMP(whTimer.transform, "WhiteTimerLbl", "10:00",
            Vector2.zero, Vector2.one, 30f);
        whiteTimerLabel.fontStyle = FontStyles.Bold;
        whiteTimerLabel.alignment = TextAlignmentOptions.Center;

        var whName = MakeColorBox(parent, "WhiteName", 0.00f, 0.06f, new Color(0.13f, 0.13f, 0.18f));
        whiteNameLabel = MakeTMP(whName.transform, "WhiteNameLbl", "Fehér",
            Vector2.zero, Vector2.one, 18f);
        whiteNameLabel.fontStyle = FontStyles.Bold;
        whiteNameLabel.alignment = TextAlignmentOptions.Center;
    }

    private void BuildBoardArea(Transform parent)
    {
        var boardGridGO = new GameObject("BoardGrid", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        boardGridGO.transform.SetParent(parent, false);
        var rt = boardGridGO.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        boardGridGO.GetComponent<Image>().color = Color.black;
        boardUI = boardGridGO.AddComponent<GameBoardUI>();
    }

    private void BuildRightPanel(Transform parent)
    {
        // Lépések fejléc (94%→100%)
        BuildHistoryHeader(parent, 0.94f, 1.00f);

        // Lépéstörténet táblázat (22%→94%)
        BuildHistoryTable(parent, 0.22f, 0.94f);

        // Állapot sáv (12%→22%)
        var statusGO = MakeColorBox(parent, "StatusArea", 0.12f, 0.22f,
            new Color(0.16f, 0.16f, 0.22f));
        statusLabel = MakeTMP(statusGO.transform, "StatusLabel", "Fehér lép",
            Vector2.zero, Vector2.one, 24f);
        statusLabel.alignment = TextAlignmentOptions.Center;

        // Gombok (0%→12%)
        BuildButtons(parent, 0f, 0.12f);
    }

    private void BuildHistoryHeader(Transform parent, float yMin, float yMax)
    {
        var hdr = MakeColorBox(parent, "HistoryHeader", yMin, yMax, new Color(0.18f, 0.18f, 0.26f));
        HistCol(hdr.transform, "H_Num",   "#",      0.00f, 0.12f, new Color(0.70f, 0.70f, 0.82f));
        HistCol(hdr.transform, "H_White", "Fehér",  0.12f, 0.56f, new Color(0.70f, 0.70f, 0.82f));
        HistCol(hdr.transform, "H_Black", "Fekete", 0.56f, 1.00f, new Color(0.70f, 0.70f, 0.82f));
    }

    private void BuildHistoryTable(Transform parent, float yMin, float yMax)
    {
        // Scroll container
        var scrollGO = new GameObject("HistoryScroll",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        scrollGO.transform.SetParent(parent, false);
        var scrollRT = scrollGO.GetComponent<RectTransform>();
        scrollRT.anchorMin = new Vector2(0f, yMin);
        scrollRT.anchorMax = new Vector2(1f, yMax);
        scrollRT.offsetMin = new Vector2(0f, 1f);
        scrollRT.offsetMax = new Vector2(0f, -1f);
        scrollGO.GetComponent<Image>().color = new Color(0.06f, 0.06f, 0.09f);

        _historyScroll = scrollGO.AddComponent<ScrollRect>();
        _historyScroll.horizontal = false;
        _historyScroll.vertical   = true;
        _historyScroll.scrollSensitivity = 25f;

        // Viewport
        var vpGO = new GameObject("Viewport",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Mask));
        vpGO.transform.SetParent(scrollGO.transform, false);
        var vpRT = vpGO.GetComponent<RectTransform>();
        vpRT.anchorMin = Vector2.zero;
        vpRT.anchorMax = Vector2.one;
        vpRT.offsetMin = vpRT.offsetMax = Vector2.zero;
        vpGO.GetComponent<Image>().color = new Color(0.06f, 0.06f, 0.09f);
        vpGO.GetComponent<Mask>().showMaskGraphic = false;
        _historyScroll.viewport = vpRT;

        // Content
        var ctGO = new GameObject("Content", typeof(RectTransform));
        ctGO.transform.SetParent(vpGO.transform, false);
        _historyContent = ctGO.GetComponent<RectTransform>();
        _historyContent.anchorMin        = new Vector2(0f, 1f);
        _historyContent.anchorMax        = new Vector2(1f, 1f);
        _historyContent.pivot            = new Vector2(0.5f, 1f);
        _historyContent.anchoredPosition = Vector2.zero;
        _historyContent.sizeDelta        = Vector2.zero;
        _historyScroll.content = _historyContent;
    }

    private void BuildButtons(Transform parent, float yMin, float yMax)
    {
        var buttonsGO = new GameObject("Buttons", typeof(RectTransform));
        buttonsGO.transform.SetParent(parent, false);
        var bRT = buttonsGO.GetComponent<RectTransform>();
        bRT.anchorMin = new Vector2(0f, yMin);
        bRT.anchorMax = new Vector2(1f, yMax);
        bRT.offsetMin = new Vector2(0f, 2f);
        bRT.offsetMax = new Vector2(0f, -2f);
        var hlg = buttonsGO.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 4f;
        hlg.childForceExpandWidth  = true;
        hlg.childForceExpandHeight = true;
        hlg.childControlWidth  = true;
        hlg.childControlHeight = true;

        drawOfferButton      = MakeButton(buttonsGO.transform, "DrawOfferBtn",       "Döntetlen",  new Color(0.20f, 0.40f, 0.60f));
        resignButton         = MakeButton(buttonsGO.transform, "ResignBtn",          "Feladás",    new Color(0.60f, 0.15f, 0.15f));
        competitorListButton = MakeButton(buttonsGO.transform, "CompetitorListBtn",  "Verseny",    new Color(0.20f, 0.55f, 0.80f));
        backToMenuButton     = MakeButton(buttonsGO.transform, "BackBtn",            "Menü",       new Color(0.25f, 0.25f, 0.30f));
        nextRoundButton      = MakeButton(buttonsGO.transform, "NextRoundBtn",       "Következő",  new Color(0.10f, 0.50f, 0.10f));
        nextRoundButton.gameObject.SetActive(false);
    }

    // ── Lépéstörténet sor hozzáadása ─────────────────────────────────────

    private void AddMoveToHistory(string whiteMov, string blackMov)
    {
        _moveHistory.Add((whiteMov, blackMov));
        if (_historyContent == null) return;

        int idx = _moveHistory.Count;
        float y = -(ROW_PAD + (idx - 1) * (ROW_H + ROW_PAD));

        // Sor háttér
        var rowGO = new GameObject($"Row_{idx}",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        rowGO.transform.SetParent(_historyContent, false);
        var rowRT = rowGO.GetComponent<RectTransform>();
        rowRT.anchorMin        = new Vector2(0f, 1f);
        rowRT.anchorMax        = new Vector2(1f, 1f);
        rowRT.pivot            = new Vector2(0.5f, 1f);
        rowRT.anchoredPosition = new Vector2(0f, y);
        rowRT.sizeDelta        = new Vector2(0f, ROW_H);
        rowGO.GetComponent<Image>().color = (idx % 2 == 0)
            ? new Color(0.13f, 0.13f, 0.17f)
            : new Color(0.16f, 0.16f, 0.21f);

        // Oszlopok: anchor-alapú, mint a CompetitorListPanel
        HistCol(rowGO.transform, "Num",   $"{idx}.", 0.00f, 0.12f, new Color(0.55f, 0.55f, 0.65f));
        HistCol(rowGO.transform, "White", whiteMov,  0.12f, 0.56f, Color.white);
        HistCol(rowGO.transform, "Black", blackMov,  0.56f, 1.00f, new Color(0.75f, 0.85f, 1.00f));

        // Content magasság frissítése
        float totalH = ROW_PAD + idx * (ROW_H + ROW_PAD);
        _historyContent.sizeDelta = new Vector2(0f, totalH);

        // Görgetés az utolsó sorra
        Canvas.ForceUpdateCanvases();
        _historyScroll.verticalNormalizedPosition = 0f;
    }

    // ── Build helpers ─────────────────────────────────────────────────────

    private static void HistCol(Transform parent, string name, string text,
        float xMin, float xMax, Color color)
    {
        var go = new GameObject(name,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(xMin, 0f);
        rt.anchorMax = new Vector2(xMax, 1f);
        rt.offsetMin = new Vector2(10f,  10f);
        rt.offsetMax = new Vector2(-10f, -10f);
        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text             = text;
        tmp.color            = color;
        tmp.alignment        = TextAlignmentOptions.MidlineLeft;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin      = 10f;
        tmp.fontSizeMax      = 72f;
    }

    private static void SetAnchors(GameObject go,
        float ax, float ay, float bx, float by,
        float ox1, float oy1, float ox2, float oy2)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(ax, ay);
        rt.anchorMax = new Vector2(bx, by);
        rt.offsetMin = new Vector2(ox1, oy1);
        rt.offsetMax = new Vector2(ox2, oy2);
    }

    private static GameObject MakeColorBox(Transform parent, string name,
        float yMin, float yMax, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, yMin);
        rt.anchorMax = new Vector2(1f, yMax);
        rt.offsetMin = new Vector2(0f,  2f);
        rt.offsetMax = new Vector2(0f, -2f);
        go.AddComponent<Image>().color = color;
        return go;
    }

    private static Button MakeButton(Transform parent, string name, string label, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
        go.transform.SetParent(parent, false);
        go.AddComponent<Image>().color = color;
        var btn = go.AddComponent<Button>();
        var lGO = new GameObject(name + "Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        lGO.transform.SetParent(go.transform, false);
        var lRT = lGO.GetComponent<RectTransform>();
        lRT.anchorMin = Vector2.zero;
        lRT.anchorMax = Vector2.one;
        lRT.offsetMin = new Vector2(2f, 0f);
        lRT.offsetMax = new Vector2(-2f, 0f);
        var tmp = lGO.GetComponent<TextMeshProUGUI>();
        tmp.text             = label;
        tmp.color            = Color.white;
        tmp.alignment        = TextAlignmentOptions.Center;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin      = 10f;
        tmp.fontSizeMax      = 72f;
        return btn;
    }

    private static TextMeshProUGUI MakeTMP(Transform parent, string name, string text,
        Vector2 anchorMin, Vector2 anchorMax, float fontSize)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = new Vector2(4f, 0f);
        rt.offsetMax = new Vector2(-4f, 0f);
        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text             = text;
        tmp.color            = Color.white;
        tmp.alignment        = TextAlignmentOptions.MidlineLeft;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin      = 10f;
        tmp.fontSizeMax      = 72f;
        return tmp;
    }

    // ── Unity Lifecycle ─────────────────────────────────────────────────

    /// <summary>
    /// Dinamikusan méretezi a három panelt: a tábla kap teljes magasságot (négyzet),
    /// a bal és jobb oldalsáv egyenlően osztozik a maradék szélességen.
    /// </summary>
    private void ApplyBoardLayout()
    {
        if (_sidePanelRT == null || _boardAreaRT == null || _rightPanelRT == null) return;
        var rootRT = GetComponent<RectTransform>();
        if (rootRT == null) return;

        float totalW = rootRT.rect.width;
        float totalH = rootRT.rect.height;
        if (totalW <= 0f || totalH <= 0f) return;

        float boardW    = Mathf.Min(totalH, totalW);   // négyzet: max annyi lehet amennyi a magasság
        float remaining = totalW - boardW;
        float leftW     = remaining * 0.25f;
        float sideFrac  = leftW   / totalW;
        float boardFrac = boardW  / totalW;

        float pad = 6f;

        SetAnchors(_sidePanelRT.gameObject,  0f,              0f, sideFrac,              1f,  pad, pad, -pad, -pad);
        SetAnchors(_boardAreaRT.gameObject,  sideFrac,        0f, sideFrac + boardFrac,  1f,  pad, pad, -pad, -pad);
        SetAnchors(_rightPanelRT.gameObject, sideFrac + boardFrac, 0f, 1f,               1f,  pad, pad, -pad, -pad);
    }

    private void Update()
    {
        ApplyBoardLayout();

        if (!_timerRunning || _state == GameState.Ended) return;

        float dt = Time.deltaTime;

        if (_state == GameState.WhiteTurn)
        {
            _whiteTimeLeft -= dt;
            if (_whiteTimeLeft <= 0f)
            {
                _whiteTimeLeft = 0f;
                EndGame(winner: _blackPlayer, reason: "Fehér ideje lejárt");
                return;
            }
        }
        else if (_state == GameState.BlackTurn)
        {
            _blackTimeLeft -= dt;
            if (_blackTimeLeft <= 0f)
            {
                _blackTimeLeft = 0f;
                EndGame(winner: _whitePlayer, reason: "Fekete ideje lejárt");
                return;
            }
        }

        UpdateTimerLabels();

        string v = _pendingVariantText;
        if (v != null)
        {
            _pendingVariantText = null;
            SetStatus("Gondolkodik: " + v);
        }
    }

    // ── Lépés kezelés ──────────────────────────────────────────────────

    public void OnMoveMade(string notation, bool isWhite)
    {
        if (_state == GameState.Ended) return;

        if (isWhite)
        {
            _pendingWhiteMove = notation;
            SwitchTurn();
        }
        else
        {
            string w = _pendingWhiteMove ?? "...";
            _pendingWhiteMove = null;
            AddMoveToHistory(w, notation);
            SwitchTurn();
        }
    }

    private void SwitchTurn()
    {
        if (_state == GameState.WhiteTurn)
        {
            _state = GameState.BlackTurn;
            SetStatus("Fekete lép");
        }
        else
        {
            _state = GameState.WhiteTurn;
            SetStatus("Fehér lép");
        }

        TriggerAIIfNeeded();
    }

    // ── Sakk / Matt ellenőrzés ────────────────────────────────────────────

    public void NotifyCheckmate(bool whiteWon)
    {
        Competitor winner = whiteWon ? _whitePlayer : _blackPlayer;
        EndGame(winner, "Matt");
    }

    public void NotifyStalemate()
    {
        EndGame(null, "Döntetlen (Patt)");
    }

    public void NotifyDrawByRepetition()
    {
        EndGame(null, "Háromszori ismétlés – döntetlen");
    }

    // ── Játék vége ──────────────────────────────────────────────────────

    private void EndGame(Competitor winner, string reason)
    {
        _state = GameState.Ended;
        _timerRunning = false;

        var session = GameSession.Instance;
        bool isCollectionPhase = session != null && session.CurrentRound < session.CollectionPhaseLength;

        if (winner != null)
        {
            SetStatus($"{winner.name} nyert! ({reason})");
            winner.wins++;
            Competitor loser = (winner == _whitePlayer) ? _blackPlayer : _whitePlayer;
            loser.losses++;

            if (isCollectionPhase)
            {
                winner.gold += 3;
                loser.gold  += 1;
            }
        }
        else
        {
            SetStatus($"Döntetlen! ({reason})");
            _whitePlayer.draws++;
            _blackPlayer.draws++;

            if (isCollectionPhase)
            {
                _whitePlayer.gold += 2;
                _blackPlayer.gold += 2;
            }
        }

        resignButton.gameObject.SetActive(false);
        if (drawOfferButton != null) drawOfferButton.gameObject.SetActive(false);
        if (nextRoundButton != null)
            nextRoundButton.gameObject.SetActive(true);

        boardUI.LockBoard();

        Debug.Log($"[GamePanel] Játék vége: {reason}. Győztes: {winner?.name ?? "nincs"}");
    }

    // ── AI trigger ────────────────────────────────────────────────────────

    private void TriggerAIIfNeeded()
    {
        if (_state == GameState.Ended) return;
        if (_chessAI == null) { Debug.LogError("[TriggerAI] _chessAI is null!"); return; }

        bool whiteToMove = (_state == GameState.WhiteTurn);
        Competitor currentPlayer = whiteToMove ? _whitePlayer : _blackPlayer;

        if (!currentPlayer.IsAI) return;
        if (_chessAI.IsThinking) return;

        _chessAI.OnVariantUpding = (variant) => { _pendingVariantText = variant; };

        float timeLeft = whiteToMove ? _whiteTimeLeft : _blackTimeLeft;
        int diff = (int)currentPlayer.difficulty;

        _chessAI.RequestMove(
            boardUI.Board,
            whiteToMove,
            (fc, fr, tc, tr) =>
            {
                if (_state == GameState.Ended) return;
                boardUI.ExecuteMoveAI(fc, fr, tc, tr);
            },
            diff,
            timeLeft
        );
    }

    // ── Gombok ──────────────────────────────────────────────────────────

    private void OnResignClicked()
    {
        if (_state == GameState.Ended) return;
        Competitor winner = (_state == GameState.WhiteTurn) ? _blackPlayer : _whitePlayer;
        EndGame(winner, "Feladás");
    }

    private void OnNextRoundClicked()
    {
        Debug.Log("[GamePanel] Következő forduló.");

        var session = GameSession.Instance;
        if (session == null)
        {
            PanelManager.Instance.GoToMainMenu();
            return;
        }

        session.AdvanceRound();

        if (session.CurrentRound < session.CollectionPhaseLength - 1)
        {
            var human = session.HumanPlayer;
            PanelManager.Instance.GoToPurchasePanel(
                gold: human.gold,
                completedPurchases: session.CurrentRound,
                targetPurchases: session.CollectionPhaseLength,
                startingPieces: human.ownedPieces
            );
        }
        else
        {
            int tournamentRound = session.CurrentRound - (session.CollectionPhaseLength - 1);
            if (tournamentRound >= session.TournamentPhaseLength)
            {
                Debug.Log("[GamePanel] Verseny fázis véget ért.");
                PanelManager.Instance.GoToResultsPanel();
                return;
            }

            session.GenerateTournamentPairings();
            session.SimulateAIMatches();

            foreach (var ai in session.GetAllAI())
            {
                var aiCtrl = new AiPurchaseController(ai);
                aiCtrl.BuyPieces();
            }

            var human = session.HumanPlayer;
            Competitor opponent = session.GetHumanOpponent();

            if (opponent == null)
            {
                PanelManager.Instance.GoToMainMenu();
                return;
            }

            PanelManager.Instance.GoToGamePanel(human, opponent, session.TimeLimitSeconds);
        }
    }

    private void OnDrawOfferClicked()
    {
        if (_state == GameState.Ended) return;
        EndGame(null, "Döntetlen ajánlat elfogadva");
    }

    private void OnCompetitorListClicked()
    {
        _timerRunning = false;
        PanelManager.Instance.GoToCompetitorList();
    }

    private void OnBackToMenu()
    {
        _timerRunning = false;
        Debug.Log("[GamePanel] Vissza a menübe.");
        PanelManager.Instance.GoToMainMenu();
    }

    // ── Segédfüggvények ─────────────────────────────────────────────────

    private void UpdateTimerLabels()
    {
        whiteTimerLabel.text = FormatTime(_whiteTimeLeft);
        blackTimerLabel.text = FormatTime(_blackTimeLeft);
        whiteTimerLabel.color = (_whiteTimeLeft < 60f) ? Color.red : Color.white;
        blackTimerLabel.color = (_blackTimeLeft < 60f) ? Color.red : Color.white;
    }

    private static string FormatTime(float seconds)
    {
        int s = Mathf.Max(0, Mathf.CeilToInt(seconds));
        return $"{s / 60:D2}:{s % 60:D2}";
    }

    private void SetStatus(string text)
    {
        if (statusLabel != null)
            statusLabel.text = text;
    }

    // ── Dispose ──────────────────────────────────────────────────────────

    private void OnDestroy()
    {
        resignButton?.onClick.RemoveListener(OnResignClicked);
        drawOfferButton?.onClick.RemoveListener(OnDrawOfferClicked);
        competitorListButton?.onClick.RemoveListener(OnCompetitorListClicked);
        backToMenuButton?.onClick.RemoveListener(OnBackToMenu);
        nextRoundButton?.onClick.RemoveListener(OnNextRoundClicked);
    }
}
