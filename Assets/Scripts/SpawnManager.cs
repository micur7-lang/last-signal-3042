using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    private float spawnRange = 12.0f;
    public int enemyCount;
    public int waveNumber = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnEnemyWave(waveNumber); // Starts wave 1
    }

    // Update is called once per frame
    void Update()
    {
        // Counts the remaining enemies in the arena - uses FindObjectsSortMode.None because it's considerably faster 
        enemyCount = FindObjectsByType<EnemyBehavior>(FindObjectsSortMode.None).Length;

        // When all enemies are destroyed, the next wave starts and that number of enemies spawn
        if (enemyCount == 0)
        {
            waveNumber++;
            SpawnEnemyWave(waveNumber);
        }
    }

    void SpawnEnemyWave(int enemiesToSpawn)
    {
        // Reset wave kills in GameManager at the start of every wave
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResetWaveKills();
        }

        for (int i = 0; i < enemiesToSpawn; i++) // Uses a for loop to spawn enemies based on the wave the player is on 
        {
            Instantiate(enemyPrefab, GenerateSpawnPosition(), enemyPrefab.transform.rotation);
        }
    }

    private Vector3 GenerateSpawnPosition() //Generates a random enemy spawn position, instead of using the same one 
    {
        float spawnPosX = Random.Range(-spawnRange, spawnRange);
        float spawnPosZ = Random.Range(-spawnRange, spawnRange);
        return new Vector3(spawnPosX, 1, spawnPosZ);
    }
}