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
        enemyCount = FindObjectsByType<EnemyBehavior>(FindObjectsSortMode.None).Length;

        // When all enemies are destroyed, show synergy cards (Amit), then the next wave starts after a card is picked
        if (enemyCount == 0 && !waitingForCard)
        {
            if (SynergyCardManager.Instance != null)
            {
                waitingForCard = true;
                SynergyCardManager.Instance.ShowCards();
            }
            else
            {
                StartNextWave(); // fallback if there's no card system in the scene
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
            Instantiate(standardEnemyPrefab, GenerateSpawnPosition(), Quaternion.identity);
        }

        for (int i = 0; i < fastToSpawn; i++) // Uses a for loop to spawn fast enemies based on the wave the player is on
        {
            Instantiate(fastEnemyPrefab, GenerateSpawnPosition(), Quaternion.identity);
        }
    }

        // Amit: random spot INSIDE the arena and never too close to the player
    private Vector3 GenerateSpawnPosition()
    {
        // Use the Arena Floor's real edges if it exists, otherwise fall back to spawnRange
        float minX = -spawnRange, maxX = spawnRange, minZ = -spawnRange, maxZ = spawnRange;
        GameObject floor = GameObject.Find("Arena Floor");
        if (floor != null && floor.GetComponent<Renderer>() != null)
        {
            Bounds b = floor.GetComponent<Renderer>().bounds;
            minX = b.min.x + 1f; maxX = b.max.x - 1f;
            minZ = b.min.z + 1f; maxZ = b.max.z - 1f;
        }

        // Find the player so we don't spawn on top of them
        PlayerController player = FindFirstObjectByType<PlayerController>();
        float minDistanceFromPlayer = 5f;

        Vector3 spawnPos = Vector3.zero;
        for (int tries = 0; tries < 20; tries++)
        {
            spawnPos = new Vector3(Random.Range(minX, maxX), 1, Random.Range(minZ, maxZ));

            if (player == null) break;

            Vector3 playerFlat = new Vector3(player.transform.position.x, 1, player.transform.position.z);
            if (Vector3.Distance(spawnPos, playerFlat) >= minDistanceFromPlayer) break; // far enough, use it
        }
        return spawnPos;
    }
}