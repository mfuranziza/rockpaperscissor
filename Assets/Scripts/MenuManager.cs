using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Menu Pages")]
    public GameObject homePage;
    public GameObject howToPlayPage;
    public GameObject aboutPage;
    public GameObject settingsPage;
    
    [Header("Buttons")]
    public Button startGameButton;
    public Button exitButton;
    public Button howToPlayButton;
    public Button aboutButton;
    public Button settingsButton;
    
    [Header("Back Buttons")]
    public Button backFromHowToPlay;
    public Button backFromAbout;
    public Button backFromSettings;
    
    void Start()
    {
        InitializeMenu();
        ShowPage(homePage);
    }
    
    void InitializeMenu()
    {
        // Home page buttons
        startGameButton.onClick.AddListener(() => StartGame());
        exitButton.onClick.AddListener(() => ExitGame());
        howToPlayButton.onClick.AddListener(() => ShowPage(howToPlayPage));
        aboutButton.onClick.AddListener(() => ShowPage(aboutPage));
        settingsButton.onClick.AddListener(() => ShowPage(settingsPage));
        
        // Back buttons
        backFromHowToPlay.onClick.AddListener(() => ShowPage(homePage));
        backFromAbout.onClick.AddListener(() => ShowPage(homePage));
        backFromSettings.onClick.AddListener(() => ShowPage(homePage));
    }
    
    void ShowPage(GameObject pageToShow)
    {
        // Hide all pages
        homePage.SetActive(false);
        howToPlayPage.SetActive(false);
        aboutPage.SetActive(false);
        settingsPage.SetActive(false);
        
        // Show requested page
        pageToShow.SetActive(true);
    }
    
    void StartGame()
    {
        SceneManager.LoadScene("GameScene"); // Make sure this scene is added to build settings
    }
    
    void ExitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}