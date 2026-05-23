using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Gameplay Scene Name")]
    public string gameplaySceneName = "Gameplay";

    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject howToPlayPanel;

    // START GAME
    public void LoadScene(string sceneName) 
    {
        SceneManager.LoadScene(sceneName);
    }

    // OPEN HOW TO PLAY
    public void OpenHowToPlay()
    {
        mainMenuPanel.SetActive(false);
        howToPlayPanel.SetActive(true);
    }

    // BACK TO MENU
    public void BackToMenu()
    {
        howToPlayPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // EXIT GAME
    public void ExitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}

