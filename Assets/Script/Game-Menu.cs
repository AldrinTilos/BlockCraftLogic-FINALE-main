using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameStartMenu : MonoBehaviour
{
    [Header("UI Pages")]
    public GameObject mainMenu;
    public GameObject howToPlayMenu;

    [Header("Main Menu Buttons")]
    public Button startButton;
    public Button howToPlayButton;
    public Button exitButton;

    [Header("Return Buttons")]
    public List<Button> returnButtons = new List<Button>();

    private void Start()
    {
        // Show Main Menu first
        EnableMainMenu();

        // ======================================
        // BUTTON EVENTS
        // ======================================

        if (startButton != null)
            startButton.onClick.AddListener(StartGame);

        if (howToPlayButton != null)
            howToPlayButton.onClick.AddListener(EnableHowToPlay);

        if (exitButton != null)
            exitButton.onClick.AddListener(ExitGame);

        // Return Buttons
        foreach (Button button in returnButtons)
        {
            if (button != null)
            {
                button.onClick.AddListener(EnableMainMenu);
            }
        }
    }

    // ======================================
    // START GAME
    // ======================================
    public void StartGame()
    {
        HideAll();

        // Load Scene Index 1
        SceneManager.LoadScene(1);
    }

    // ======================================
    // EXIT GAME
    // ======================================
    public void ExitGame()
    {
        Debug.Log("Exit Game");

        Application.Quit();
    }

    // ======================================
    // MENU CONTROLS
    // ======================================
    public void HideAll()
    {
        if (mainMenu != null)
            mainMenu.SetActive(false);

        if (howToPlayMenu != null)
            howToPlayMenu.SetActive(false);
    }

    public void EnableMainMenu()
    {
        HideAll();

        if (mainMenu != null)
            mainMenu.SetActive(true);
    }

    public void EnableHowToPlay()
    {
        HideAll();

        if (howToPlayMenu != null)
            howToPlayMenu.SetActive(true);
    }
}