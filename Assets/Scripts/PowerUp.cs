using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerUpType { Health, Speed, Shield }

    public PowerUpType type = PowerUpType.Health;
    public float spinSpeed = 90f;   // degrees per second
    public float lifetime = 10f;    // disappears if not collected

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        // Spins so the player notices it
        transform.Rotate(0, spinSpeed * Time.deltaTime, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Works even if the player's collider is on a child object (like the 3D model)
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            if (PowerUpManager.Instance != null)
            {
                PowerUpManager.Instance.Activate(type);
            }

            // Plays power-up sound effect
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.powerUpSound);
            }

            Destroy(gameObject);
        }
    }
}