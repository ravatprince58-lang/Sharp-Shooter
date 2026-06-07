
using System;

using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public int healthCount = 3;


    // Define events to notify when the player's health changes or when the player dies. The onHealthChanged event takes an integer parameter representing the current health, while the onDied event is triggered when the player's health reaches zero or below.
    public event Action<int> onHealthChanged;
    public event Action onDied;
    void Start()
    {
        // Initialize the player's current health to the maximum health value at the start of the game and invoke the onHealthChanged event to update any subscribed listeners with the initial health value.
        currentHealth = maxHealth;

        // Invoke the onHealthChanged event to notify any subscribed listeners of the initial health value when the game starts.
        onHealthChanged?.Invoke(currentHealth);

    }
    
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Debug.Log("Player Health: " + currentHealth);
        onHealthChanged?.Invoke(currentHealth);

        if (currentHealth <= 0)
        {
            currentHealth = 0;  

            Debug.Log("Player Died");
            onDied?.Invoke();

            Destroy(gameObject);
        }
    }

    //  This method is called to heal the player by a specified amount. It takes an integer parameter "healAmount" which represents the amount of health to be restored. The method increases the current health by the heal amount and ensures that it does not exceed the maximum health.
    //  After updating the health, it invokes the onHealthChanged event to notify any subscribed listeners of the new health value and logs the updated health to the console for debugging purposes.
    public void PlayerHeal(int healAmount)
    {
        currentHealth += healAmount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        onHealthChanged?.Invoke(currentHealth);
        Debug.Log("Bonus Health: " + currentHealth);
    }

    void Update()
    {
        // Check if the player presses the "H" key to heal and if there are remaining heals available (healthCount > 0). If both conditions are met, call the PlayerHeal method to heal the player by a specified amount
        // (20 points in this case) and decrease the healthCount by one to track the number of heals used. Additionally, log a message to the console indicating that a heal was used and how many heals remain.
        if (Input.GetKeyDown(KeyCode.H) && healthCount > 0)
        {
            PlayerHeal(20); // Heal the player by 20 points
            healthCount--; // Decrease the heal count

            Debug.Log("Heal used! Remaining heals: " + healthCount);
        }
    }
}

