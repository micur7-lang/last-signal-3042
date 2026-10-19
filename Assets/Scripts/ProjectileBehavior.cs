using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    // Bullet/Projectile speed
    public float speed = 20.0f;
    // Automatically destroys bullet after 3 seconds, instead of only when it leaves/hits the game boundaries to reduce lag
    public float lifeTime = 3.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Destroys the bullet/gameObject after 3 seconds
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        // Move forward constantly in the direction it was spawned, which will be forward/outward to where the player is facing
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            // Destroy bullets when hitting enemies or the wall of the arena
            Destroy(gameObject);
        }
    }
}