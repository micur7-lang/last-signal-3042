using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    public enum EnemyType { Standard, FastChaser } //Current types of enemies

    [Header("Enemy Configuration")]
    public EnemyType type = EnemyType.Standard;
    public float speed = 3.5f;
    public int health = 2; //Starting/Default Standard Enemy Health
    public float knockbackForce = 6f; //How much knockback an enemy takes if shot

    [Header("VFX Prefabs")]
    public GameObject deathEffectPrefab; //Explosion effect when an enemy dies
    public GameObject impactEffectPrefab; // Hit effecct when an enemy is shot

    private Rigidbody enemyRb;
    private GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        // Automtically finds player object in the scene for tracking
        player = GameObject.FindWithTag("Player");

        if (player == null)
        {
            player = GameObject.Find("Player"); //Finds the player using it's name if using it's tag fails
        }

        speed = speed * GameSettings.GetEnemySpeedMultiplier(); // Amit: difficulty (Easy 0.8x / Medium 1x / Hard 1.3x)
    }

    // Update is called once per frame
    void Update()
    {
        // Enemies chase the player only when game is active and player exists
        if (player != null && GameManager.Instance != null && !GameManager.Instance.isGameOver)
        {
            // Direction of the player
            Vector3 lookDirection = (player.transform.position - transform.position).normalized;

            // Moves the enemies toward the player, while keeping their y position constant, in case the player jumps
            lookDirection.y = 0;
            transform.Translate(lookDirection * speed * Time.deltaTime, Space.World);

            // Makes the enemies alwayss look in the direction of the player
            if (lookDirection != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(lookDirection);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // When an enemy is hit by a bullet, it destroys the bullet
        if (other.CompareTag("Bullet"))
        {
            // Gets the push direction for where the enemy will be pushed
            Vector3 hitDirection = (transform.position - other.transform.position).normalized;
            hitDirection.y = 0; // Keeps the enemy on the ground

            // Applies Knockback
            ApplyKnockback(hitDirection, knockbackForce);

            // Spawn the enemy impact effect at the position the bullet hit
            if (impactEffectPrefab != null)
            {
                GameObject fx = Instantiate(impactEffectPrefab, other.transform.position, Quaternion.LookRotation(-other.transform.forward));
                Destroy(fx, 0.4f); // Destroys the effect after 0.4 seconds
            }

            Destroy(other.gameObject);
            TakeDamage(1 + SynergyCardManager.bonusDamage); // Amit: +DAMAGE card adds to bullet damage
        }

        // Logic for if the enemy touches the player, rather than hit by a bullet
        else if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TakePlayerDamage(1);
            }
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int damageAmount)
    {
        health -= damageAmount;
        if (health <= 0)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddKill(); //Logs after every kill
            }

            if (AudioManager.Instance != null)
            {
                // Plays "killSound" when an enemy is destroyed
                AudioManager.Instance.PlaySFX(AudioManager.Instance.killSound);
            }

            // Spawns death particle effect when an enemy is destroyed
            if (deathEffectPrefab != null)
            {
                Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
            }

            Destroy(gameObject); // Destroy enemy, when health reaches 0
        }
    }

    public void ApplyKnockback(Vector3 direction, float force)
    {
        if (enemyRb != null)
        {
            // Stops the enemy's velocity so consecutive shots can apply correct knockback
            enemyRb.linearVelocity = Vector3.zero; 
        
            // Pushes the enemy back in the direction they were hit
            enemyRb.AddForce(direction * force, ForceMode.Impulse);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Check if enemy collides with Player
        if (collision.gameObject.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TakePlayerDamage(1); // Reduces Health by 1 if plyer gets hit
            }

            // Destroy enemy if they hit the player
            Destroy(gameObject);
        }
    }
}