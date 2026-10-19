using UnityEngine;

public class GameManager : MonoBehaviour
{
    
    public static GameManager Instance;

    [Header("Player Stats")]
    public int killCount = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    void Awake()
    {
        // Allows GameManager and it's variables to be easily accessible from any script
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // Makes sure no duplicate GameManager's are made if it's already in use
        }
    }

    public void AddKill()
    {
        killCount++; // Updates after every kill
        Debug.Log("Total Kills: " + killCount);
    }
}