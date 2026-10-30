using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    public static PowerUpManager Instance;
    public static bool shieldActive = false; // GameManager checks this before taking damage

    [Header("Power-Up Prefabs")]
    public GameObject[] powerUpPrefabs;

    [Header("Spawning")]
    public float spawnInterval = 12f;  // seconds between spawns
    public float spawnRange = 10f;     // fallback area if the Arena Floor isn't found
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

        // Arena edges from the floor
        float minX = -spawnRange, maxX = spawnRange, minZ = -spawnRange, maxZ = spawnRange;
        GameObject floor = GameObject.Find("Arena Floor");
        if (floor != null && floor.GetComponent<Renderer>() != null)
        {
            Bounds b = floor.GetComponent<Renderer>().bounds;
            minX = b.min.x + 1f; maxX = b.max.x - 1f;
            minZ = b.min.z + 1f; maxZ = b.max.z - 1f;
        }

        // Spawn 5-12 units from the player so it's reachable but takes a little effort
        Vector3 center = (player != null) ? player.transform.position : Vector3.zero;
        Vector2 direction = Random.insideUnitCircle.normalized;
        float distance = Random.Range(5f, 12f);

        float x = Mathf.Clamp(center.x + direction.x * distance, minX, maxX);
        float z = Mathf.Clamp(center.z + direction.y * distance, minZ, maxZ);
        Vector3 spawnPos = new Vector3(x, 1f, z);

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