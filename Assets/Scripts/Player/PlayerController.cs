using NUnit;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;

    public GameObject bulletPrefabs;
    public Transform firePoint;

    public Transform enemy;

    public float followDistance = 5f;
    public float attackDistance = 1f;
    public int damage = 1;

    public float attackCooldown = 1f;
    private float lastAttackTime;


    private Rigidbody2D rb;
    private Vector2 movement;
    private SpriteRenderer sr;

    [SerializeField] private PlayerHealth playerHealth;

    // this method contain player physics, gravity... etc
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    // this method controller player movements "WASD" 
    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal"); // A/D
        movement.y = Input.GetAxisRaw("Vertical");   // W/S

        // this code is for player rotation according to movement direction, so that player can look in the direction of movement
        if (movement.x > 0)      // Right
        {
            // Set the rotation to 0 degrees when moving right
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (movement.x < 0) // Left
        {
            transform.rotation = Quaternion.Euler(0, 0, 180);
        }
        else if (movement.y > 0) // Up
        {
            transform.rotation = Quaternion.Euler(0, 0, 90);
        }
        else if (movement.y < 0) // Down
        {
            transform.rotation = Quaternion.Euler(0, 0, -90);
        }

        // this code is for player rotation according to mouse position, so that player can look in the direction of mouse position
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        mousePos.z = 0;

        Vector2 direction = mousePos - firePoint.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        firePoint.rotation = Quaternion.Euler(0, 0, angle);

        if (Time.time >= lastAttackTime)
        {
            Attack();
            lastAttackTime = Time.time + attackCooldown;
        }

        // this code is for player shooting when left mouse button is clicked and also check if the mouse is not over UI element to prevent shooting when clicking on UI
        if (Input.GetMouseButtonDown(0) && 
            !EventSystem.current.IsPointerOverGameObject())

        {
            Shoot();
        }
    }

    // FixedUpdate method is Perform calculation speed of player
    void FixedUpdate()
        {
            rb.linearVelocity = movement.normalized * speed;
        }

        // this method contain player hiting logic when player go to close enemy so that call method 
    void Shoot()
    {
        // Instantiate the bullet prefab at the fire point's position and rotation, creating a new bullet object in the game world
        Instantiate(bulletPrefabs, firePoint.position, firePoint.rotation);
    }
        void Attack()
        {
        //  Check if the enemy is within the attack distance using Physics2D.OverlapCircleAll, which returns an array of colliders that are within a circular area defined by the player's position and the attack distance
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, attackDistance);

        // Loop through the colliders and check if any of them have the tag "Enemy". If an enemy is found, get its EnemyHealth component and call the TakeDamage method to apply damage to the enemy
        foreach (Collider2D enemy in enemies)
            {
                if (enemy.CompareTag("Enemy"))
                {
                    EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();

                    if (enemyHealth != null)
                    {
                        Debug.Log("Player Hit to Enemy");
                        enemyHealth.TakeDamage(damage);
                    }
                }
            }
        }
    }




