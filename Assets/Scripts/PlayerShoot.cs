using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public Transform spawnPoint;
    public float fireRate = 0.2f; // How often/quick the player can shoot
    private float nextFireTime = 0.0f; //Next time the plyer can shoot due to fire rate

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
    }

    void Shoot()
    {
        // Spawns the bullet prefab
        if (bulletPrefab != null && spawnPoint != null)
        {
            Instantiate(bulletPrefab, spawnPoint.position, spawnPoint.rotation);
        }
    }
}