using UnityEngine;
using TMPro; // Needed for TextMeshPro/UI use
using UnityEngine.SceneManagement; // Needed to be able to switch between scenes

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Player Stats")]
    public int killCount = 0;
    public int currentWaveKills = 0; // Tracks kills in the current wave
    public int maxHealth = 3;
    public int currentHealth;

    [Header("UI Control")]
    public TextMeshProUGUI hudText;
    public GameObject gameOverPanel;
    public GameObject winPanel;

    [Header("Game State")]
    public bool isGameOver = false;
    public bool hasWon = false;
    public bool isEndlessMode = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxHealth = GameSettings.GetStartingHP(); // Amit: difficulty (Easy 7 / Medium 5 / Hard 3)
        currentHealth = maxHealth; //using variable for maxHealth because it may change due to difficulty settings
        killCount = 0;
        currentWaveKills = 0;

        // Reset run states
        isGameOver = false;
        hasWon = false;
        isEndlessMode = false;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        UpdateUI();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void Awake()
    {
        // Allows GameManager and it's variables to be easily accessible from any script
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // Makes sure no duplicate GameManager's are made if it's already in use
        }
    }

    public void AddKill()
    {
        if (isGameOver)
        {
            return;
        }

        killCount++; // Updates after every kill
        currentWaveKills++; // Also updates after every kill
        UpdateUI();
    }

    // Called whenever a new wave begins
    public void ResetWaveKills()
    {
        currentWaveKills = 0; //reset curretWaveKills back to 0
        UpdateUI();
    }

    // Spends wave kills to use either the burst shot or shockwave ability
    public bool AbilityUsage(int amount)
    {
        if (currentWaveKills >= amount)
        {
            currentWaveKills -= amount;
            UpdateUI();
            return true;
        }
        return false;
    }

    public void TakePlayerDamage(int damage)
    {
        if (isGameOver) return;
        if (PowerUpManager.shieldActive) return;

        currentHealth -= damage;
        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        // Plays "playerHurtSound" if the player gets hit by an enemy
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.playerHurtSound);
        }

        UpdateUI();

        if (currentHealth <= 0)
        {
            TriggerGameOver();
        }
    }

    void TriggerGameOver()
    {
        isGameOver = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); //Activates the game over panel
        }

        // Freezes the game time when the game is over
        Time.timeScale = 0f;
    }

    public void TriggerVictory()
    {
        if (isGameOver || isEndlessMode) return; //Doesn't trigger if game over screen is active or the player is on an endless run

        hasWon = true;

        if (HUDManager.Instance != null)
        {
            HUDManager.Instance.ShowWinScreen();
        }
        else if (winPanel != null)
        {
            winPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void ContinueRun()
    {
        isEndlessMode = true;
        hasWon = false;
        Time.timeScale = 1f; // Unfreezes/unpauses game

        if (HUDManager.Instance != null)
        {
            HUDManager.Instance.HideWinScreen();
        }
        else if (winPanel != null)
        {
            winPanel.SetActive(false);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Reset time back to normal after restarting
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reloads the game scene
    }

    public void UpdateUI()
    {
        if (hudText != null)
        {
            hudText.text = $"HP: {currentHealth}/{maxHealth}\nWave Kills: {currentWaveKills}\nTotal Kills: {killCount}\n\n[K] Burst (5 Wave Kills)\n[L] Shockwave (10 Wave Kills)";
        }
    }
}