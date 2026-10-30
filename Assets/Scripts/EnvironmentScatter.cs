using UnityEngine;

public class EnvironmentScatter : MonoBehaviour
{
    [Header("Props")]
    public GameObject[] insideProps;   // placed inside the arena (player has to go around them)
    public GameObject[] outsideProps;  // decoration outside the arena (can't be reached)

    [Header("Amounts")]
    public int insideCount = 20;
    public int outsideCount = 60;

    [Header("Size")]
    public float insideScale = 0.5f;   // pack props are big, so shrink the ones in the arena
    public float outsideScale = 1f;    // big ruins look good in the distance

    [Header("Layout")]
    public Renderer arenaFloor;             // drag in Arena Floor
    public float clearRadiusAtStart = 7f;   // keeps the player's start area empty
    public Vector3 towerPosition = new Vector3(0, 0, 38);
    public float clearRadiusAtTower = 6f;   // keeps the tower area empty
    public float outsideRingWidth = 30f;    // how far past the edge the scenery goes
    public int seed = 3042;                 // same number = same layout every time

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (arenaFloor == null)
        {
            GameObject floor = GameObject.Find("Arena Floor");
            if (floor != null) arenaFloor = floor.GetComponent<Renderer>();
        }
        if (arenaFloor == null) return;

        // Fixed seed = same map every game; then restore normal randomness for enemies/power-ups
        Random.State oldState = Random.state;
        Random.InitState(seed);

        Bounds b = arenaFloor.bounds;

        // ----- Inside the arena -----
        int placed = 0, tries = 0;
        while (placed < insideCount && tries < insideCount * 20)
        {
            tries++;
            float x = Random.Range(b.min.x + 3f, b.max.x - 3f);
            float z = Random.Range(b.min.z + 3f, b.max.z - 3f);
            Vector3 pos = new Vector3(x, 0, z);

            if (Vector3.Distance(pos, Vector3.zero) < clearRadiusAtStart) continue;
            if (Vector3.Distance(pos, new Vector3(towerPosition.x, 0, towerPosition.z)) < clearRadiusAtTower) continue;

            GameObject prop = Place(insideProps, pos, insideScale);
            if (prop != null) AddCollidersIfMissing(prop);
            placed++;
        }

        // ----- Outside the arena -----
        placed = 0; tries = 0;
        while (placed < outsideCount && tries < outsideCount * 20)
        {
            tries++;
            float x = Random.Range(b.min.x - outsideRingWidth, b.max.x + outsideRingWidth);
            float z = Random.Range(b.min.z - outsideRingWidth, b.max.z + outsideRingWidth);

            // Skip anything that lands on (or right next to) the playable floor
            if (x > b.min.x - 2f && x < b.max.x + 2f && z > b.min.z - 2f && z < b.max.z + 2f) continue;

            Place(outsideProps, new Vector3(x, 0, z), outsideScale);
            placed++;
        }

        Random.state = oldState;
    }

    // Update is called once per frame
    void Update()
    {

    }

    GameObject Place(GameObject[] options, Vector3 groundPos, float scaleMultiplier)
    {
        if (options == null || options.Length == 0) return null;

        GameObject prefab = options[Random.Range(0, options.Length)];
        if (prefab == null) return null;

        Vector3 pos = new Vector3(groundPos.x, prefab.transform.position.y, groundPos.z);
        Quaternion rot = Quaternion.Euler(0, Random.Range(0f, 360f), 0) * prefab.transform.rotation;

        GameObject prop = Instantiate(prefab, pos, rot, transform);
        prop.transform.localScale = prefab.transform.localScale * scaleMultiplier * Random.Range(0.85f, 1.2f);
        return prop;
    }

    // Makes sure the player can't walk through props inside the arena
    void AddCollidersIfMissing(GameObject prop)
    {
        foreach (MeshFilter mf in prop.GetComponentsInChildren<MeshFilter>())
        {
            if (mf.GetComponent<Collider>() == null)
            {
                MeshCollider mc = mf.gameObject.AddComponent<MeshCollider>();
                mc.sharedMesh = mf.sharedMesh;
            }
        }
    }
}