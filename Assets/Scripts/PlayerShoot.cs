using UnityEngine;
using System.Collections; // Needed to use IEnumerator

public class PlayerShoot : MonoBehaviour
{
    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public Transform spawnPoint;
    public float fireRate = 0.2f; // How often/quick the player can shoot
    private float nextFireTime = 0.0f; //Next time the plyer can shoot due to fire rate

    [Header("Burst Unlock Settings")]
    public int burstKillRequirement = 5;
    private bool isBurstAvailable = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // Binds the "J" key to the shoot action and applies fire rate
        if (Input.GetKey(KeyCode.J) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }

        // Binds the "K' key to the burst shot action
        if (Input.GetKeyDown(KeyCode.K) && !isBurstAvailable)
        {
            // Unlocks the burst shot if the player's wave kills is greater than or equal to 5
            if (GameManager.Instance != null && GameManager.Instance.currentWaveKills >= burstKillRequirement)
            {
                // Uses Burst Shot and deducts 5 from currentWaveKills
                if (GameManager.Instance.AbilityUsage(burstKillRequirement))
                {
                    StartCoroutine(FireBurstShot());
                }
            }
            else
            {
                //Tells the player the burst shot is unavailable if they attempt to use it without 5+ kills
                Debug.Log("Burst Ability Locked! You need " + burstKillRequirement + " kills.");
            }
        }
    }

    void Shoot()
    {
        // Spawns the bullet prefab
        if (bulletPrefab != null && spawnPoint != null)
        {
            Instantiate(bulletPrefab, spawnPoint.position, spawnPoint.rotation);
        }
    }

    IEnumerator FireBurstShot() // Shoots 5 quick bullets in a row
    {
        isBurstAvailable = true;
        for (int i = 0; i < 5; i++)
        {
            Shoot();
            yield return new WaitForSeconds(0.1f); //Waits 0.1 seconds after every shot
        }
        isBurstAvailable = false; // Locks the burst ability after using it
    }
}