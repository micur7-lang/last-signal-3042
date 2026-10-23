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

    private Vector3 GenerateSpawnPosition() //Generates a random enemy spawn position, instead of using the same one
    {
        float spawnPosX = Random.Range(-spawnRange, spawnRange);
        float spawnPosZ = Random.Range(-spawnRange, spawnRange);
        return new Vector3(spawnPosX, 1, spawnPosZ);
    }
}