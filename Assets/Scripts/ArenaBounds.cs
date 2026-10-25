using UnityEngine;

public class ArenaBounds : MonoBehaviour
{
    public Renderer arenaFloor;     // drag the Arena Floor in (or it finds it by name)
    public float edgePadding = 0.5f; // keeps the player slightly away from the very edge

    private float minX, maxX, minZ, maxZ;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Finds the floor automatically if it wasn't dragged in
        if (arenaFloor == null)
        {
            GameObject floor = GameObject.Find("Arena Floor");
            if (floor != null) arenaFloor = floor.GetComponent<Renderer>();
        }

        // Reads the floor's edges so this works no matter how big the arena is
        if (arenaFloor != null)
        {
            Bounds b = arenaFloor.bounds;
            minX = b.min.x + edgePadding;
            maxX = b.max.x - edgePadding;
            minZ = b.min.z + edgePadding;
            maxZ = b.max.z - edgePadding;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    // LateUpdate runs after movement, so the player is pulled back before the frame is drawn
    void LateUpdate()
    {
        if (arenaFloor == null) return;

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);
        transform.position = pos;
    }
}