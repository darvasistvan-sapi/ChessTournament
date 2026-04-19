using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("The name of the scene to load for Single Player")]
    public string singlePlayerSceneName = "GameScene";

    public void OnSinglePlayerClicked()
    {
        Debug.Log("Single Player button clicked - loading: " + singlePlayerSceneName);
        // Uncomment when your game scene is ready:
        // SceneManager.LoadScene(singlePlayerSceneName);
    }

    public void OnQuitClicked()
    {
        Debug.Log("Quit button clicked");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
