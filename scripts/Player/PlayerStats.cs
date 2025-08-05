using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance;


    public int currentHealth = 100;
    public int maxHealth = 100;

    public int gold = 0;
    public int scrap = 0;
    public int ore = 0;
    public int credits = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persist across scenes
        }
        else
        {
            Destroy(gameObject); // Prevent duplicates
        }
    }

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log("Player took " + amount + " damage. HP: " + currentHealth);
        if (currentHealth <= 0)
        {
            Debug.Log("Player died!");
            // Trigger Game Over logic here
        }
    }

    public void AddGold(int amount)
    {
        gold += amount;
        Debug.Log("Player gained " + amount + " gold. Total: " + gold);
    }
}