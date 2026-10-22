using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    // Panels (drag in from the Hierarchy)
    public GameObject mainPanel;
    public GameObject difficultyPanel;
    public GameObject howToPlayPanel;
    public GameObject creditsPanel;

    // Text inside the difficulty popup
    public TextMeshProUGUI difficultyNameText;
    public TextMeshProUGUI difficultyDescriptionText;

    // Name of the game scene to load
    public string gameSceneName = "SampleScene";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;   // make sure game isn't paused when coming back from game over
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

    // ---------- Difficulty popup buttons ----------

    // ▶ arrow: Easy -> Medium -> Hard -> Easy
    public void NextDifficulty()
    {
        GameSettings.difficulty = GameSettings.difficulty + 1;
        if (GameSettings.difficulty > 2) GameSettings.difficulty = 0;
        UpdateDifficultyText();
    }

    // ◀ arrow: Hard -> Medium -> Easy -> Hard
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

    // ---------- Helpers ----------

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