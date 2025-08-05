using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class PlayerStatsUI : MonoBehaviour
{
    public Text healthText;
    public Text goldText;
    public Text scrapText;
    public Text oreText;
    public Text creditsText;

    public static PlayerStatsUI Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); // Prevent duplicates
        }
    }

    void Update()
    {
        if (PlayerStats.Instance != null)
        {
            healthText.text = "HP: " + PlayerStats.Instance.currentHealth;
            goldText.text = "Gold: " + PlayerStats.Instance.gold;
            scrapText.text = "Scrap: " + PlayerStats.Instance.scrap;
            oreText.text = "Ore: " + PlayerStats.Instance.ore;
            creditsText.text = "Credits: " + PlayerStats.Instance.credits;
        }
    }
}
