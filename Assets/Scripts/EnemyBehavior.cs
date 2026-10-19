using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    public float speed = 3.5f;
    public int health = 1; //Starting Enemy Health
    
    private Rigidbody enemyRb;
    private GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyRb = GetComponent<Rigidbody>();
        // Automtically finds player object in the scene for tracking
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            // Enemies will always look in the direction of the player 
            Vector3 lookDirection = (player.transform.position - transform.position).normalized;
            
            // Moves the enemies toward the player, while keeping their y position constant, in case the player jumps
            lookDirection.y = 0;
            enemyRb.AddForce(lookDirection * speed);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // When an enemy is hit by a bullet, it destroys the bullet
        if (other.CompareTag("Bullet"))
        {
            Destroy(other.gameObject);
            TakeDamage(1); //The enemy takes damage, rather than immediately being destroyed if being hit
        }
    }

    public void TakeDamage(int damageAmount)
    {
        health -= damageAmount;
        if (health <= 0)
        {
            Destroy(gameObject); // Destroy enemy, when health reaches 0
        }
    }
}