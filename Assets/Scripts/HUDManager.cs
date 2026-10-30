using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance;

    [Header("Top Left - Health and Kills")]
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI killsText;

    [Header("Top Center - Wave")]
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI enemiesLeftText;

    [Header("Top Right - Power-Up")]
    public TextMeshProUGUI powerUpText;

    [Header("Bottom Left - Abilities")]
    public TextMeshProUGUI burstText;
    public TextMeshProUGUI shockwaveText;
    public int burstCost = 5;
    public int shockwaveCost = 10;

    [Header("Game Over")]
    public TextMeshProUGUI finalStatsText; //stats displayed when you die
    public TextMeshProUGUI winStatsText; //stats displayed when you pass wave 10

    [Header("Other Scripts")]
    public SpawnManager spawnManager;

    [Header("Panels")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject winPanel;

    // Colors (match the menu theme)
    private Color readyColor = new Color32(255, 161, 48, 255);    // orange FFA130
    private Color notReadyColor = new Color32(90, 107, 122, 255); // dim grey-blue

    // Power-up tracking
    private string activePowerUp = "";
    private float powerUpTimeLeft = 0f;

    private bool finalStatsShown = false;

    void Awake()
    {
        Instance = this; // lets other scripts call HUDManager.Instance.ShowPowerUp(...)
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Finds the SpawnManager automatically if it wasn't dragged in
        if (spawnManager == null)
        {
            spawnManager = FindFirstObjectByType<SpawnManager>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        // ----- Health: hearts + numbers -----
        if (hpText != null)
        {
            // Full hearts in red, lost hearts in dark grey, then "5/5" after them
            string hearts = "";
            for (int i = 0; i < gm.maxHealth; i++)
            {
                if (i < gm.currentHealth) hearts += "<color=#FF3B30>♥</color> ";
                else hearts += "<color=#3A4550>♥</color> ";
            }
            hpText.text = hearts + " <size=70%><color=#CFEFFF>" + gm.currentHealth + "/" + gm.maxHealth + "</color></size>";
        }

        // ----- Kills -----
        if (killsText != null)
        {
            killsText.text = "KILLS  " + gm.killCount;
        }

        // ----- Wave -----
        if (spawnManager != null)
        {
            if (waveText != null) waveText.text = "WAVE " + spawnManager.waveNumber;
            if (enemiesLeftText != null) enemiesLeftText.text = "ENEMIES LEFT: " + spawnManager.enemyCount;
        }

        // ----- Abilities (K and L) -----
        UpdateAbilityText(burstText, "[K] BURST", gm.currentWaveKills, burstCost);
        UpdateAbilityText(shockwaveText, "[L] SHOCKWAVE", gm.currentWaveKills, shockwaveCost);

        // ----- Power-up countdown -----
        if (powerUpText != null)
        {
            if (powerUpTimeLeft > 0)
            {
                powerUpTimeLeft -= Time.deltaTime;
                powerUpText.text = activePowerUp + "  " + Mathf.CeilToInt(powerUpTimeLeft) + "s";
                powerUpText.color = readyColor;
            }
            else
            {
                powerUpText.text = "POWER-UP: NONE";
                powerUpText.color = notReadyColor;
            }
        }

        // ----- Game over stats (runs once) -----
        if (gm.isGameOver && !finalStatsShown)
        {
            finalStatsShown = true;
            int wave = (spawnManager != null) ? spawnManager.waveNumber : 0;
            if (finalStatsText != null)
            {
                finalStatsText.text = "You held the signal until WAVE " + wave + "\nEnemies defeated: " + gm.killCount;
            }
        }
    }

    void UpdateAbilityText(TextMeshProUGUI label, string name, int haveKills, int cost)
    {
        if (label == null) return;

        int shown = Mathf.Min(haveKills, cost);
        label.text = name + "  " + shown + "/" + cost;

        if (haveKills >= cost) label.color = readyColor;
        else label.color = notReadyColor;
    }

    // ----- Called by Michael's power-up code -----
    // Example: HUDManager.Instance.ShowPowerUp("SPEED BOOST", 5f);
    public void ShowPowerUp(string powerUpName, float duration)
    {
        activePowerUp = powerUpName;
        powerUpTimeLeft = duration;
    }

    public void ShowWinScreen()
    {
        if (winPanel != null)
        {
            GameManager gm = GameManager.Instance;
            if (finalStatsText != null && gm != null)
            {
                finalStatsText.text = "You survived 10 waves and can now escape!\nEnemies defeated: " + gm.killCount;
            }

            winPanel.SetActive(true);
            Time.timeScale = 0f; // Freezes/pauses the game
        }
    }

    public void HideWinScreen()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }
    }
    
    // ----- Game over button -----
    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // unfreeze before leaving
        SceneManager.LoadScene("MainMenu");
    }

    // ----- Restart Button -----
    public void OnRestartButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
    }

    // ----- Continue Button (After wave 10) -----
    public void OnContinueRunButtonClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ContinueRun();
        }
    }
}