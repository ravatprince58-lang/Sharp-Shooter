using UnityEngine;
using TMPro;
public class HealthUI : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public TextMeshProUGUI healthText;

    // Update is called once per frame

    void Start()
    {
        // Subscribe to the onHealthChanged event of the PlayerHealth component to update the health text whenever the player's health changes
        playerHealth.onHealthChanged += UpdateHealthText;
        UpdateHealthText(playerHealth.currentHealth);
    }
    // This method is called whenever the player's health changes, and it updates the health text on the UI to reflect the current health value
    void UpdateHealthText(int health)
    {
        healthText.text = "Health: " + health;
    }

    // This method is called when the HealthUI object is destroyed, and it unsubscribes from the onHealthChanged event to prevent potential memory leaks or null reference errors when the object is no longer active in the scene.
    void OnDestroy()
    {
        playerHealth.onHealthChanged -= UpdateHealthText;
    }
}
