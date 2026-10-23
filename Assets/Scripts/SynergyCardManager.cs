using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class SynergyCardManager : MonoBehaviour
{
    public static SynergyCardManager Instance;
    public static int bonusDamage = 0; // read by EnemyBehavior when a bullet hits

    [Header("UI")]
    public GameObject cardPanel;
    public TextMeshProUGUI[] cardTexts; // the text on each of the 3 cards

    [Header("Other Scripts")]
    public SpawnManager spawnManager;

    private PlayerController player;
    private int[] offeredCards = new int[3];

    // The deck of synergy cards
    private string[] cardNames = { "+1 MAX HP", "+1 DAMAGE", "SPEED UP", "HEAL", "JUMP HIGHER" };
    private string[] cardDescriptions = { "Gain an extra heart", "Bullets hit harder", "Move faster", "Restore all hearts", "Jump higher" };

    void Awake()
    {
        Instance = this;
        bonusDamage = 0; // reset buffs every new run
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (spawnManager == null) spawnManager = FindFirstObjectByType<SpawnManager>();
        player = FindFirstObjectByType<PlayerController>();

        if (cardPanel != null) cardPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }

    // Called by SpawnManager when a wave is cleared
    public void ShowCards()
    {
        // Pick 3 different random cards from the deck
        List<int> deck = new List<int> { 0, 1, 2, 3, 4 };
        for (int i = 0; i < 3; i++)
        {
            int r = Random.Range(0, deck.Count);
            offeredCards[i] = deck[r];
            deck.RemoveAt(r);

            cardTexts[i].text = "<size=120%><color=#FFA130><b>" + cardNames[offeredCards[i]] + "</b></color></size>\n\n" + cardDescriptions[offeredCards[i]];
        }

        cardPanel.SetActive(true);
        Time.timeScale = 0f; // pause the game while choosing
    }

    // Called by the 3 card buttons: 0 = left, 1 = middle, 2 = right
    public void PickCard(int slot)
    {
        ApplyCard(offeredCards[slot]);

        cardPanel.SetActive(false);
        Time.timeScale = 1f; // unpause

        spawnManager.StartNextWave();
    }

    void ApplyCard(int cardId)
    {
        GameManager gm = GameManager.Instance;

        if (cardId == 0)      // +1 MAX HP
        {
            gm.maxHealth += 1;
            gm.currentHealth += 1;
        }
        else if (cardId == 1) // +1 DAMAGE
        {
            bonusDamage += 1;
        }
        else if (cardId == 2) // SPEED UP
        {
            if (player != null) player.moveSpeed += 1.5f;
        }
        else if (cardId == 3) // HEAL
        {
            gm.currentHealth = gm.maxHealth;
        }
        else if (cardId == 4) // JUMP HIGHER
        {
            if (player != null) player.jumpForce += 1.5f;
        }

        gm.UpdateUI();
    }
}