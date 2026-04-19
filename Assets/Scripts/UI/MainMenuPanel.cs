using UnityEngine;

/// <summary>
/// Main Menu panel controller.
/// Buttons: Single Player, Multiplayer, Exit.
/// </summary>
public class MainMenuPanel : MonoBehaviour
{
    public void Init()
    {
        Debug.Log("[MainMenu] Initialized");
    }

    public void OnOnePlayerClicked()
    {
        Debug.Log("[MainMenu] Single Player clicked");
        PanelManager.Instance.GoToSinglePlayerSettings();
    }

    public void OnMultiPlayerClicked()
    {
        Debug.Log("[MainMenu] Multiplayer clicked");
        PanelManager.Instance.GoToMultiplayerLobby();
    }

    public void OnCompetitorListClicked()
    {
        Debug.Log("[MainMenu] Versenyzők lista clicked");
        PanelManager.Instance.GoToCompetitorList();
    }

    
public void OnExitClicked()
    {
        Debug.Log("[MainMenu] Exit clicked");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void Dispose()
    {
        Debug.Log("[MainMenu] Disposed");
    }

    private void OnEnable() => Init();
}
