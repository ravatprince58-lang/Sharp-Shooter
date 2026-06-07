using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public Transform player;

    public float speed = 2f;
    public float followDistance = 5f;

    public float attackDistance = 1f;
    public float attackCooldown = 1f;
    public int Damage = 1;

    private float lastAttackTime;

    //  Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Find the player object by tag and get its transform
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
        {
            return;
        }
        // Calculate the distance between the enemy and the player
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance < followDistance)
        {
            // Move towards the player
            Vector2 direction = (player.position - transform.position).normalized;
            transform.position += (Vector3)(direction * speed * Time.deltaTime);
        }

        // Check if the enemy is close enough to attack the player and if the attack cooldown has passed
        if (distance < attackDistance && Time.time > lastAttackTime)
        {
            Attack();
            // Update the last attack time to the current time plus the cooldown
            lastAttackTime = Time.time + attackCooldown;
        }


    }

    //  Method to handle attacking the player
    void Attack()
    {
        if(player == null)
        {
            return;
        }

        Debug.Log("Enemy Hit Player");

        // Get the PlayerHealth component from the player object and call the TakeDamage method
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null) 
        { 
            //Debug.Log("Player Health Before Attack: " + playerHealth.currentHealth);
            playerHealth.TakeDamage(Damage);
            //Destroy(playerHealth);
        }
    }
 
}



