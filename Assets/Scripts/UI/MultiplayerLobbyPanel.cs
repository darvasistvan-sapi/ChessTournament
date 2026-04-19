using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Multiplayer Lobby panel.
/// Shows available games list. Create Game / Join Game buttons.
/// </summary>
public class MultiplayerLobbyPanel : MonoBehaviour
{
    [Header("UI")]
    public Transform gameListContainer;
    public GameObject gameListItemPrefab;
    public Button createGameButton;
    public Button joinGameButton;

    private List<string> availableGames = new List<string>();

    public void Init()
    {
        Debug.Log("[MultiplayerLobby] Initialized");
        RefreshGameList();
    }

    public void RefreshGameList()
    {
        // TODO: fetch from network
        Debug.Log("[MultiplayerLobby] Refreshing game list...");
    }

    public void OnCreateGameClicked()
    {
        Debug.Log("[MultiplayerLobby] Create Game clicked");
        PanelManager.Instance.GoToMultiplayerSettings();
    }

    public void OnJoinGameClicked()
    {
        Debug.Log("[MultiplayerLobby] Join Game clicked");
        PanelManager.Instance.GoToMultiplayerWaiting();
    }

    public void OnBackToMenu()
    {
        PanelManager.Instance.GoToMainMenu();
    }

    private void OnEnable() => Init();
}
