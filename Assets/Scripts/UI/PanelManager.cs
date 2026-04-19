using UnityEngine;

/// <summary>
/// Central panel manager - controls which panel is visible.
/// </summary>
public class PanelManager : MonoBehaviour
{
    public static PanelManager Instance { get; private set; }

    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject singlePlayerSettingsPanel;
    public GameObject multiplayerLobbyPanel;
    public GameObject multiplayerSettingsPanel;
    public GameObject multiplayerWaitingRoomPanel;

    [Header("Game Panels")]
    public GameObject purchasePanel;
    public GameObject competitorListPanel;
    public GameObject resultsPanel;
    public GameObject gamePanel;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private GameObject previousPanel;

    private void Start() => ShowPanel(mainMenuPanel);

    public void ShowPanel(GameObject target)
    {
        foreach (var p in new[]{
            mainMenuPanel, singlePlayerSettingsPanel, multiplayerLobbyPanel,
            multiplayerSettingsPanel, multiplayerWaitingRoomPanel,
            purchasePanel, competitorListPanel, resultsPanel, gamePanel })
        {
            if (p != null && p.activeSelf) { previousPanel = p; break; }
        }

        mainMenuPanel?.SetActive(false);
        singlePlayerSettingsPanel?.SetActive(false);
        multiplayerLobbyPanel?.SetActive(false);
        multiplayerSettingsPanel?.SetActive(false);
        multiplayerWaitingRoomPanel?.SetActive(false);
        purchasePanel?.SetActive(false);
        competitorListPanel?.SetActive(false);
        resultsPanel?.SetActive(false);
        gamePanel?.SetActive(false);

        if (target != null) target.SetActive(true);
    }

    public void GoToMainMenu()             => ShowPanel(mainMenuPanel);
    public void GoToSinglePlayerSettings() => ShowPanel(singlePlayerSettingsPanel);
    public void GoToMultiplayerLobby()     => ShowPanel(multiplayerLobbyPanel);
    public void GoToMultiplayerSettings()  => ShowPanel(multiplayerSettingsPanel);
    public void GoToMultiplayerWaiting()   => ShowPanel(multiplayerWaitingRoomPanel);
    public void GoToCompetitorList()       => ShowPanel(competitorListPanel);
    public void GoToResultsPanel()         => ShowPanel(resultsPanel);

    /// <summary>Visszamegy az előző panelre (vagy a főmenűre ha nincs).</summary>
    public void GoBack()
    {
        if (previousPanel != null && previousPanel != competitorListPanel)
            ShowPanel(previousPanel);
        else
            ShowPanel(mainMenuPanel);
    }

    public void GoToGamePanel(Competitor white, Competitor black, int timeLimitSeconds)
    {
        ShowPanel(gamePanel);
        gamePanel?.GetComponent<GamePanelController>()?.Init(white, black, timeLimitSeconds);
    }

    public void GoToPurchasePanel(int gold, int completedPurchases, int targetPurchases,
        System.Collections.Generic.List<ChessPieceData> startingPieces = null)
    {
        ShowPanel(purchasePanel);
        purchasePanel?.GetComponent<PurchasePanel>()?.Init(
            collectionPhaseLength:      targetPurchases,
            completedPurchasesCount:    completedPurchases,
            startingGold:               gold,
            startingPieces:             startingPieces
        );
    }
}
