using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    // Panels (drag in from the Hierarchy)
    public GameObject mainPanel;
    public GameObject difficultyPanel;
    public GameObject howToPlayPanel;
    public GameObject creditsPanel;
    public GameObject settingsPanel;

    // Text inside the difficulty popup
    public TextMeshProUGUI difficultyNameText;
    public TextMeshProUGUI difficultyDescriptionText;

    // Settings
    public Slider volumeSlider;
    public TextMeshProUGUI volumeLabel;

    // Name of the game scene to load
    public string gameSceneName = "SampleScene";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;   // make sure game isn't paused when coming back from game over

        // Load saved volume (defaults to 100% the first time)
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        AudioListener.volume = savedVolume;
        if (volumeSlider != null) volumeSlider.SetValueWithoutNotify(savedVolume);
        UpdateVolumeLabel(savedVolume);

        ShowMain();
    }

    // Update is called once per frame
    void Update()
    {

    }

    // ---------- Main menu buttons ----------

    public void ShowMain()
    {
        mainPanel.SetActive(true);
        difficultyPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
        creditsPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    // START GAME opens the popup ON TOP of the main menu (main menu stays visible behind it)
    public void ShowDifficulty()
    {
        mainPanel.SetActive(true);
        difficultyPanel.SetActive(true);
        UpdateDifficultyText();
    }

    public void ShowHowToPlay()
    {
        mainPanel.SetActive(false);
        howToPlayPanel.SetActive(true);
    }

    public void ShowCredits()
    {
        mainPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void ShowSettings()
    {
        mainPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    // ---------- Difficulty popup buttons ----------

    // > arrow: Easy -> Medium -> Hard -> Easy
    public void NextDifficulty()
    {
        GameSettings.difficulty = GameSettings.difficulty + 1;
        if (GameSettings.difficulty > 2) GameSettings.difficulty = 0;
        UpdateDifficultyText();
    }

    // < arrow: Hard -> Medium -> Easy -> Hard
    public void PreviousDifficulty()
    {
        GameSettings.difficulty = GameSettings.difficulty - 1;
        if (GameSettings.difficulty < 0) GameSettings.difficulty = 2;
        UpdateDifficultyText();
    }

    // PLAY button
    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    // ---------- Settings ----------

    // Called by the volume slider (0 = mute, 1 = full volume)
    public void SetVolume(float value)
    {
        AudioListener.volume = value;                // changes ALL game sound
        PlayerPrefs.SetFloat("MasterVolume", value); // remembers it next time
        UpdateVolumeLabel(value);
    }

    // ---------- Helpers ----------

        void UpdateVolumeLabel(float value)
    {
        if (volumeLabel == null) return;

        // 20 signal bars: orange = on, dark grey = off
        int totalBars = 20;
        int onBars = Mathf.RoundToInt(value * totalBars);

        string bars = "<color=#FFA130>" + new string('|', onBars) + "</color>"
                    + "<color=#3A4550>" + new string('|', totalBars - onBars) + "</color>";

        volumeLabel.text = "VOLUME   " + bars + "   " + Mathf.RoundToInt(value * 100) + "%";
    }

    void UpdateDifficultyText()
    {
        if (GameSettings.difficulty == 0)
        {
            difficultyNameText.text = "EASY";
            difficultyDescriptionText.text = "7 HP  ·  Slower enemies  ·  Smaller waves";
        }
        else if (GameSettings.difficulty == 2)
        {
            difficultyNameText.text = "HARD";
            difficultyDescriptionText.text = "3 HP  ·  Faster enemies  ·  Bigger waves";
        }
        else
        {
            difficultyNameText.text = "MEDIUM";
            difficultyDescriptionText.text = "5 HP  ·  Normal enemies  ·  Normal waves";
        }
    }
}