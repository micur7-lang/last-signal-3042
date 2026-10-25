using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    public static PowerUpManager Instance;
    public static bool shieldActive = false; // GameManager checks this before taking damage

    [Header("Power-Up Prefabs")]
    public GameObject[] powerUpPrefabs;

    [Header("Spawning")]
    public float spawnInterval = 12f;  // seconds between spawns
    public float spawnRange = 10f;     // how far from the center they can appear
    public int maxOnField = 2;         // never more than this many at once

    [Header("Effects")]
    public float speedBoostAmount = 4f;
    public float speedDuration = 5f;
    public float shieldDuration = 5f;
    public GameObject shieldVisual;    // bubble around the player (optional)

    private PlayerController player;
    private float spawnTimer;
    private float speedTimer;
    private float shieldTimer;
    private bool speedActive = false;

    void Awake()
    {
        Instance = this;
        shieldActive = false; // reset every new run
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        spawnTimer = spawnInterval;
        if (shieldVisual != null) shieldVisual.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        // ----- Spawn a power-up every few seconds -----
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0)
        {
            SpawnRandomPowerUp();
            spawnTimer = spawnInterval;
        }

        // ----- Speed boost timer -----
        if (speedActive)
        {
            speedTimer -= Time.deltaTime;
            if (speedTimer <= 0)
            {
                speedActive = false;
                if (player != null) player.moveSpeed -= speedBoostAmount; // back to normal
            }
        }

        // ----- Shield timer -----
        if (shieldActive)
        {
            shieldTimer -= Time.deltaTime;
            if (shieldTimer <= 0)
            {
                shieldActive = false;
                if (shieldVisual != null) shieldVisual.SetActive(false);
            }
        }
    }

    void SpawnRandomPowerUp()
    {
        if (powerUpPrefabs.Length == 0) return;

        // Don't flood the arena
        if (FindObjectsByType<PowerUp>(FindObjectsSortMode.None).Length >= maxOnField) return;

        // Pick a random spot that isn't right on top of the player
        Vector3 spawnPos = Vector3.zero;
        for (int tries = 0; tries < 10; tries++)
        {
            spawnPos = new Vector3(Random.Range(-spawnRange, spawnRange), 1f, Random.Range(-spawnRange, spawnRange));
            if (player == null || Vector3.Distance(spawnPos, player.transform.position) > 4f) break;
        }

        GameObject prefab = powerUpPrefabs[Random.Range(0, powerUpPrefabs.Length)];
        Instantiate(prefab, spawnPos, prefab.transform.rotation);
    }

    // Called by PowerUp.cs when the player touches a pickup
    public void Activate(PowerUp.PowerUpType type)
    {
        GameManager gm = GameManager.Instance;

        if (type == PowerUp.PowerUpType.Health)
        {
            if (gm != null)
            {
                gm.currentHealth = Mathf.Min(gm.currentHealth + 1, gm.maxHealth);
                gm.UpdateUI();
            }
            if (HUDManager.Instance != null) HUDManager.Instance.ShowPowerUp("+1 HP", 1.5f);
        }
        else if (type == PowerUp.PowerUpType.Speed)
        {
            if (!speedActive && player != null)
            {
                player.moveSpeed += speedBoostAmount;
                speedActive = true;
            }
            speedTimer = speedDuration; // picking up another one resets the timer
            if (HUDManager.Instance != null) HUDManager.Instance.ShowPowerUp("SPEED BOOST", speedDuration);
        }
        else if (type == PowerUp.PowerUpType.Shield)
        {
            shieldActive = true;
            shieldTimer = shieldDuration;
            if (shieldVisual != null) shieldVisual.SetActive(true);
            if (HUDManager.Instance != null) HUDManager.Instance.ShowPowerUp("SHIELD", shieldDuration);
        }
    }
}