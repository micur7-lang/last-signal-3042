using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    public GameObject standardEnemyPrefab;
    public GameObject fastEnemyPrefab;

    [Header("Wave Settings")]
    private float spawnRange = 12.0f;
    public int enemyCount;
    public int waveNumber = 1;

    private bool waitingForCard = false; // Amit: true while the synergy card screen is open

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnEnemyWave(waveNumber); // Starts wave 1
    }

    // Update is called once per frame
    void Update()
    {
        // Stops spawning or counting enemies if the game is over
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        // Counts the remaining enemies in the arena - uses FindObjectsSortMode.None because it's considerably faster
        enemyCount = FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;

        if (enemyCount == 0 && !waitingForCard)
        {
            // Checks if the player passed Wave 10 / win condition (if not already in Endless Mode)
            if (waveNumber == 10 && GameManager.Instance != null && !GameManager.Instance.isEndlessMode)
            {
                GameManager.Instance.TriggerVictory();
                return;
            }

            // When all enemies are destroyed, show synergy cards (Amit), then the next wave starts after a card is picked
            if (SynergyCardManager.Instance != null)
            {
                waitingForCard = true;
                SynergyCardManager.Instance.ShowCards();
            }
            else
            {
                StartNextWave();
            }
        }
    }

    // Amit: called by SynergyCardManager after the player picks a card
    public void StartNextWave()
    {
        waitingForCard = false;
        waveNumber++;

        // Reset ability tracking for the new wave before it starts
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetWaveKills();
        }

        SpawnEnemyWave(waveNumber);
    }

    void SpawnEnemyWave(int wave)
    {
        int standardToSpawn = Mathf.Max(1, Mathf.RoundToInt(wave * GameSettings.GetEnemyCountMultiplier())); // Amit: difficulty
        int fastToSpawn = (wave >= 2) ? (wave / 2) : 0; // Fast enemies start spawning in Wave 2, and increase by 1 each wave after

        // Reset wave kills in GameManager at the start of every wave
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetWaveKills();
        }

        for (int i = 0; i < standardToSpawn; i++) // Uses a for loop to spawn normal enemies based on the wave the player is on
        {
            GameObject enemy = Instantiate(standardEnemyPrefab, GenerateSpawnPosition(), Quaternion.identity);
            ScaleEnemyForWave(enemy, wave); // Amit: tougher every wave
        }

        for (int i = 0; i < fastToSpawn; i++) // Uses a for loop to spawn fast enemies based on the wave the player is on
        {
            GameObject fastEnemy = Instantiate(fastEnemyPrefab, GenerateSpawnPosition(), Quaternion.identity);
            ScaleEnemyForWave(fastEnemy, wave); // Amit: tougher every wave
        }
    }

    // Amit: each wave makes enemies a bit faster, and every 3 waves they get +1 health
    void ScaleEnemyForWave(GameObject enemy, int wave)
    {
        Enemy eb = enemy.GetComponent<Enemy>();
        if (eb == null) return;

        eb.speed += 0.15f * (wave - 1);   // wave 1: +0, wave 5: +0.6, wave 10: +1.35
        eb.health += (wave - 1) / 3;      // waves 1-3: +0, waves 4-6: +1, waves 7-9: +2
    }

    // Amit: spawn in a ring AROUND the player (not too close, not too far), always inside the arena
    private Vector3 GenerateSpawnPosition()
    {
        // Arena edges from the floor (fallback to spawnRange)
        float minX = -spawnRange, maxX = spawnRange, minZ = -spawnRange, maxZ = spawnRange;
        GameObject floor = GameObject.Find("Arena Floor");
        if (floor != null && floor.GetComponent<Renderer>() != null)
        {
            Bounds b = floor.GetComponent<Renderer>().bounds;
            minX = b.min.x + 1f; maxX = b.max.x - 1f;
            minZ = b.min.z + 1f; maxZ = b.max.z - 1f;
        }

        PlayerController player = FindFirstObjectByType<PlayerController>();
        Vector3 center = (player != null) ? player.transform.position : Vector3.zero;

        float minDistance = 8f;   // never closer than this
        float maxDistance = 18f;  // never farther than this

        Vector3 spawnPos = Vector3.zero;
        for (int tries = 0; tries < 20; tries++)
        {
            Vector2 direction = Random.insideUnitCircle.normalized;
            float distance = Random.Range(minDistance, maxDistance);

            float x = Mathf.Clamp(center.x + direction.x * distance, minX, maxX);
            float z = Mathf.Clamp(center.z + direction.y * distance, minZ, maxZ);
            spawnPos = new Vector3(x, 1, z);

            // Clamping at the arena edge can pull it closer, so double-check the distance
            Vector3 centerFlat = new Vector3(center.x, 1, center.z);
            if (Vector3.Distance(spawnPos, centerFlat) >= 5f) break;
        }
        return spawnPos;
    }
}