using UnityEngine;
using System.Collections; // Needed to use IEnumerator

public class PlayerShoot : MonoBehaviour
{
    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public Transform spawnPoint;
    public float fireRate = 0.2f; // How often/quick the player can shoot
    private float nextFireTime = 0.0f; //Next time the plyer can shoot due to fire rate

    [Header("Burst/'K' Unlock Settings")]
    public int burstKillRequirement = 5; // Needed kills to use
    private bool isBurstAvailable = false;

    [Header("Shockwave/'L' Unlock Settings")]
    public int shockwaveKillRequirement = 10; // Needed kills to use
    public float shockwaveRadius = 10.0f; // How wide the shockwave will be

    [Header("Shockwave FX")]
    public GameObject shockwavePrefab;

    [Header("Muzzle Flash FX")]
    public Light muzzleFlashLight;
    public float flashDuration = 0.08f; //How long the flash is when you shoot a projectile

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
                Debug.Log("Burst Ability Locked! You need " + burstKillRequirement + " kills this wave.");
            }
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            // Unlocks the shockwave if the player's wave kills is greater than or equal to 10
            if (GameManager.Instance != null && GameManager.Instance.currentWaveKills >= shockwaveKillRequirement)
            {
                // Uses Shockwave and deducts 10 from currentWaveKills
                if (GameManager.Instance.AbilityUsage(shockwaveKillRequirement))
                {
                    
                    TriggerShockwave(); //Triggers Shockwave, if available 
                }
            }
            else
            {
                //Tells the player the shockwave is unavailable if they attempt to use it without 10+ kills
                Debug.Log("Shockwave Ability Locked! You need " + shockwaveKillRequirement + " kills this wave.");
            }
        }
    }

    void Shoot()
    {
        // Spawns the bullet prefab
        if (bulletPrefab != null && spawnPoint != null)
        {
            if (AudioManager.Instance != null)
            {
                // Plays "shootSound" after hitting the "J" key 
                AudioManager.Instance.PlaySFX(AudioManager.Instance.shootSound);
            }

            // Triggers Muzzle Flash Light after every shot
            if (muzzleFlashLight != null)
            {
                StartCoroutine(TriggerMuzzleFlash());
            }

            // Calculate flight direction using Player facing vector (ignores hand animation)
            Vector3 shootDirection = transform.forward;
            shootDirection.y = 0f; // Keep trajectory level along the ground
            shootDirection.Normalize();

            Quaternion bulletRotation = Quaternion.LookRotation(shootDirection);

            // Spawns bullets at gun's muzzle but maakes sure the bullets shoot towards the player's facing direction
            Instantiate(bulletPrefab, spawnPoint.position, bulletRotation);
        }
    }

    IEnumerator TriggerMuzzleFlash() //Flashes an orange/yellow light after every shot
     {
        muzzleFlashLight.enabled = true;
        yield return new WaitForSeconds(flashDuration);
        muzzleFlashLight.enabled = false;
    }

    IEnumerator FireBurstShot() // Shoots 5 quick bullets in a row
    {
        isBurstAvailable = true;

        for (int i = 0; i < 5; i++)
        {
            Shoot(); // Shoots 5 times and plays the shootSound 5 times as well 
            yield return new WaitForSeconds(0.1f); //Waits 0.1 seconds after every shot
        }
        isBurstAvailable = false; // Locks the burst ability after using it
    }

    void TriggerShockwave()
    {
        Debug.Log("SHOCKWAVE ACTIVATED!");

        // Spawns shockwave particle effect at player's feet
        if (shockwavePrefab != null)
        {
            if (AudioManager.Instance != null)
            {
                // Plays "shockwaveSound" if the player hits the "L" key and shockwave is available
                AudioManager.Instance.PlaySFX(AudioManager.Instance.shockwaveSound);
            }

            Instantiate(shockwavePrefab, transform.position, Quaternion.identity);
        }
        
        // Finds all colliders/enemies within the shockwave radius and damages them
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, shockwaveRadius);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Enemy"))
            {
                EnemyBehavior enemy = hitCollider.GetComponent<EnemyBehavior>();
                if (enemy != null)
                {
                    enemy.TakeDamage(10); // Deals enough damage to instantly kill all enemies with 10 or less health
                }
            }
        }
    }
}