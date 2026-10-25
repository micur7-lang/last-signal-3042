using UnityEngine;

public class FollowingPlayer : MonoBehaviour
{
    public Transform player;        // drag the Player in (or it finds it automatically)
    public float smoothSpeed = 5f;  // higher = snappier, lower = smoother

    private Vector3 offset;         // distance between camera and player, kept the same all game

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Finds the player automatically if it wasn't dragged in
        if (player == null)
        {
            PlayerController pc = FindFirstObjectByType<PlayerController>();
            if (pc != null) player = pc.transform;
        }

        // Remembers the camera's starting position relative to the player
        if (player != null)
        {
            offset = transform.position - player.position;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    // LateUpdate runs after the player has moved, so the camera never lags a frame behind
    void LateUpdate()
    {
        if (player == null) return;

        Vector3 targetPosition = player.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }
}