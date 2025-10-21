using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }
    
    [Header("Settings UI")]
    public Button[] colorButtons;
    
    [Header("Background")]
    public Image backgroundImage;
    public Color[] backgroundColors;
    
    
    private int selectedColorIndex = 0;
    
    void Awake()
    {
        
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadSettings();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        InitializeSettings();
    }
    
    void InitializeSettings()
    {
        
        for (int i = 0; i < colorButtons.Length; i++)
        {
            int index = i; // Capture index for closure
            colorButtons[i].onClick.AddListener(() => ChangeBackgroundColor(index));
        }
        
        
        ApplySettings();
    }
    
    void LoadSettings()
    {
        selectedColorIndex = PlayerPrefs.GetInt("BackgroundColorIndex", 0);
    }
    
    void SaveSettings()
    {
        PlayerPrefs.SetInt("BackgroundColorIndex", selectedColorIndex);
        PlayerPrefs.Save();
    }
    
    public void ChangeBackgroundColor(int colorIndex)
    {
        selectedColorIndex = colorIndex;
        ApplyBackgroundColor();
        SaveSettings();
    }
    
    void ApplySettings()
    {
        
        ApplyBackgroundColor();
    }
    
    void ApplyBackgroundColor()
    {
        if (backgroundImage != null && backgroundColors.Length > 0)
        {
            backgroundImage.color = backgroundColors[selectedColorIndex];
        }
        else
        {
            
            Camera mainCamera = Camera.main;
            if (mainCamera != null && backgroundColors.Length > 0)
            {
                mainCamera.backgroundColor = backgroundColors[selectedColorIndex];
            }
        }
    }
    
    
    public void ReapplySettings()
    {
        ApplySettings();
    }
}