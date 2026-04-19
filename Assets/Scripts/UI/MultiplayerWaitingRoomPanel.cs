using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Multiplayer Waiting Room panel.
/// Shows list of players currently in lobby before game starts.
/// </summary>
public class MultiplayerWaitingRoomPanel : MonoBehaviour
{
    [Header("UI")]
    public Transform playerListContainer;

    private List<string> players = new List<string>();

    public void Init()
    {
        Debug.Log("[WaitingRoom] Initialized");
        UpdatePlayerList();
    }

    public void UpdatePlayerList()
    {
        // TODO: update from network data
        Debug.Log("[WaitingRoom] Updating player list...");
    }

    public void OnPlayerDisconnected(string playerName)
    {
        players.Remove(playerName);
        Debug.Log($"[WaitingRoom] Player disconnected: {playerName}");
        UpdatePlayerList();
    }

    public void OnBackToMenu()
    {
        PanelManager.Instance.GoToMainMenu();
    }

    private void OnEnable() => Init();
}
