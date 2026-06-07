using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
   public int health = 30;
   public int currentHealth;

    private bool isDead = false;
    void Start()
   {
       currentHealth = health;
   }

    //  This method is called to apply damage to the enemy. It takes an integer parameter "damage" which represents the amount of damage to be applied. If the enemy is already dead, it returns immediately without applying any damage.
    //  Otherwise, it subtracts the damage from the current health and logs the updated health value. If the current health drops to zero or below, it calls the Die() method to handle the enemy's death.
    public void TakeDamage(int damage)
   {
        if(isDead) {return; }

       currentHealth -= damage;
        Debug.Log("Enemy Health: " + currentHealth);

        if (currentHealth <= 0)
       {
           Die();
       }
   }

   void Die()
   {
        if (isDead) {return; }

        isDead = true;

        Debug.Log("Enemy Died");
        // Handle enemy death

        // Increment the enemy kill count in the GameManager when an enemy dies
        GameManager.Instance.EnemyKillCounts++;

        // Log the name of the enemy that was killed and the total kill count for debugging purposes
        Debug.Log(gameObject.name + "Killed | Total = " + GameManager.Instance.EnemyKillCounts);

        Destroy(gameObject);
   }
}