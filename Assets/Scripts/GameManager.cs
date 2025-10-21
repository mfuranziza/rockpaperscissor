using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public enum Choice { None, Rock, Paper, Scissors }
    
    [Header("UI References")]
    public Button rockButton;
    public Button paperButton;
    public Button scissorsButton;
    public Button shootButton;
    public Button replayButton;
    public Button backToMenuButton;
    
    [Header("Display")]
    public TextMeshProUGUI playerChoiceText;
    public TextMeshProUGUI computerChoiceText;
    public TextMeshProUGUI resultText;
    public Image playerChoiceImage;
    public Image computerChoiceImage;
    
    [Header("Choice Images")]
    public Sprite rockSprite;
    public Sprite paperSprite;
    public Sprite scissorsSprite;
    public Sprite defaultSprite;
    
    private Choice playerChoice = Choice.None;
    private Choice computerChoice = Choice.None;
    private bool hasShot = false;
    
    void Start()
    {
        InitializeGame();
    }
    
    void InitializeGame()
    {
        // Setup button listeners
        rockButton.onClick.AddListener(() => SelectChoice(Choice.Rock));
        paperButton.onClick.AddListener(() => SelectChoice(Choice.Paper));
        scissorsButton.onClick.AddListener(() => SelectChoice(Choice.Scissors));
        shootButton.onClick.AddListener(Shoot);
        replayButton.onClick.AddListener(Replay);
        backToMenuButton.onClick.AddListener(BackToMenu);
        
        // Initial state
        ResetDisplay();
        shootButton.interactable = false;
        replayButton.gameObject.SetActive(false);
    }
    
    void SelectChoice(Choice choice)
    {
        if (hasShot) return; // Anti-cheat: prevent changing after shoot
        
        playerChoice = choice;
        UpdatePlayerDisplay();
        shootButton.interactable = true;
        
        // Visual feedback
        HighlightSelectedButton(choice);
    }
    
    void HighlightSelectedButton(Choice choice)
    {
        // Reset all buttons
        ResetButtonColors();
        
        // Highlight selected button
        switch (choice)
        {
            case Choice.Rock:
                rockButton.GetComponent<Image>().color = new Color(0.8f, 1f, 0.8f);
                break;
            case Choice.Paper:
                paperButton.GetComponent<Image>().color = new Color(0.8f, 1f, 0.8f);
                break;
            case Choice.Scissors:
                scissorsButton.GetComponent<Image>().color = new Color(0.8f, 1f, 0.8f);
                break;
        }
    }
    
    void ResetButtonColors()
    {
        rockButton.GetComponent<Image>().color = Color.white;
        paperButton.GetComponent<Image>().color = Color.white;
        scissorsButton.GetComponent<Image>().color = Color.white;
    }
    
    void Shoot()
    {
        if (playerChoice == Choice.None || hasShot) return;
        
        hasShot = true;
        
        // Generate computer choice
        computerChoice = (Choice)Random.Range(1, 4);
        
        // Update display
        UpdateComputerDisplay();
        
        // Determine winner
        string result = DetermineWinner();
        resultText.text = result;
        
        // Disable choice buttons and shoot button (Anti-cheat)
        DisableChoiceButtons();
        shootButton.interactable = false;
        
        // Show replay button
        replayButton.gameObject.SetActive(true);
    }
    
    string DetermineWinner()
    {
        if (playerChoice == computerChoice)
        {
            return "It's a Draw!";
        }
        
        switch (playerChoice)
        {
            case Choice.Rock:
                return (computerChoice == Choice.Scissors) ? "You Win! Rock beats Scissors" : "You Lose! Paper beats Rock";
            case Choice.Paper:
                return (computerChoice == Choice.Rock) ? "You Win! Paper beats Rock" : "You Lose! Scissors beats Paper";
            case Choice.Scissors:
                return (computerChoice == Choice.Paper) ? "You Win! Scissors beats Paper" : "You Lose! Rock beats Scissors";
            default:
                return "";
        }
    }
    
    void UpdatePlayerDisplay()
    {
        playerChoiceText.text = "Your Choice: " + playerChoice.ToString();
        playerChoiceImage.sprite = GetSpriteForChoice(playerChoice);
    }
    
    void UpdateComputerDisplay()
    {
        computerChoiceText.text = "Computer Choice: " + computerChoice.ToString();
        computerChoiceImage.sprite = GetSpriteForChoice(computerChoice);
    }
    
    Sprite GetSpriteForChoice(Choice choice)
    {
        switch (choice)
        {
            case Choice.Rock:
                return rockSprite;
            case Choice.Paper:
                return paperSprite;
            case Choice.Scissors:
                return scissorsSprite;
            default:
                return defaultSprite;
        }
    }
    
    void DisableChoiceButtons()
    {
        rockButton.interactable = false;
        paperButton.interactable = false;
        scissorsButton.interactable = false;
    }
    
    void EnableChoiceButtons()
    {
        rockButton.interactable = true;
        paperButton.interactable = true;
        scissorsButton.interactable = true;
    }
    
    void Replay()
    {
        hasShot = false;
        playerChoice = Choice.None;
        computerChoice = Choice.None;
        
        ResetDisplay();
        EnableChoiceButtons();
        ResetButtonColors();
        shootButton.interactable = false;
        replayButton.gameObject.SetActive(false);
    }
    
    void ResetDisplay()
    {
        playerChoiceText.text = "Your Choice: ?";
        computerChoiceText.text = "Computer Choice: ?";
        resultText.text = "Make your choice!";
        
        if (playerChoiceImage != null)
            playerChoiceImage.sprite = defaultSprite;
        if (computerChoiceImage != null)
            computerChoiceImage.sprite = defaultSprite;
    }
    
    void BackToMenu()
    {
        SceneManager.LoadScene("MenuScene");
    }
}