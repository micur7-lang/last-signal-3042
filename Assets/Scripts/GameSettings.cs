using UnityEngine;

public class GameSettings : MonoBehaviour
{
    // 0 = Easy, 1 = Medium, 2 = Hard
    // "static" means this value is shared by every scene, so the
    // difficulty picked in the menu is still there in the game scene.
    public static int difficulty = 1;

    public static int GetStartingHP()
    {
        if (difficulty == 0) return 7;   // Easy
        if (difficulty == 2) return 3;   // Hard
        return 5;                        // Medium
    }

    public static float GetEnemySpeedMultiplier()
    {
        if (difficulty == 0) return 0.8f;
        if (difficulty == 2) return 1.3f;
        return 1f;
    }

    public static float GetEnemyCountMultiplier()
    {
        if (difficulty == 0) return 0.75f;
        if (difficulty == 2) return 1.5f;
        return 1f;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}