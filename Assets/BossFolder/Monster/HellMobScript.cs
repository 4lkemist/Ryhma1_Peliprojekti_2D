using UnityEngine;

public class HellMobScript : MonoBehaviour,IDamageable
{
    // Health values for this enemy
    [Header("Health")]
    public int MaxHealth = 3;
    private int currentHealth;


    [Header("References")]
    [SerializeField] private SoulCage soulCage;

    public GameObject pointA;
    public GameObject pointB;
    private Rigidbody2D rb;
    private Transform currentPoint;
    public float speed;
    public float detection;

    // The 2 publics below, projectile and projectilePos are slots in the enemy inspector view where the wanted projectile, and the projectilePosition
    // empty gameObject need to be placed

    public GameObject projectile;
    public Transform projectilePos;

    private float timer;
    private GameObject player;

    private Animator animator;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentPoint = pointB.transform;
        currentHealth = MaxHealth; // Set current health to maximum at start
        animator = GetComponent<Animator>();

        player = GameObject.FindGameObjectWithTag("Player");
    }


    void Update()
    {
        // Below is the Basic Enemy patrol logic
        // It works simply just by having the enemy patrol between two empty gameObjects called Point A and Point B
        // I made an EnemyHandler prefab, which comes with Point A and Point B as it's child objects. At first the points and the line between them won't be visible in the scene
        // when placed. But when you put an enemy there, and set its Point A and Point B points in the editor, the points and the line between them shows up.
        // I also made a prefab of the said basic enemy

        Vector2 point = currentPoint.position - transform.position;
        if (currentPoint == pointB.transform)
        {
            rb.linearVelocity = new Vector2(speed, 0);
        }
        else
        {
            rb.linearVelocity = new Vector2(-speed, 0);
        }

        if (Vector2.Distance(transform.position, currentPoint.position) < 0.5f && currentPoint == pointB.transform)
        {
            currentPoint = pointA.transform;
        }
        if (Vector2.Distance(transform.position, currentPoint.position) < 0.5f && currentPoint == pointA.transform)
        {
            currentPoint = pointB.transform;
        }

        float distance = Vector2.Distance(transform.position, player.transform.position);
       // Debug.Log(distance);

        // Below is the attack logic. When distance value is less than detection, the enemy will stop patrolling and begin firing projectiles at the player
        // You can adjust the detection value in the editor, which affects from how close / far away the enemy detects the player and starts attacking
        // When if statements are true, it proceedes to the void shoot section


        if (distance < detection)
        {
            float direction = player.transform.position.x - transform.position.x;
            // Flip sprite based on player direction
            if (direction != 0)
            {
                transform.localScale = new Vector3(
                    direction > 0 ? -1f : 1f,
                    1f,
                    1f
                );
            }
            rb.linearVelocity = Vector2.zero;

            timer += Time.deltaTime;

            if (timer > 2)
            {
                timer = 0;
                animator.SetTrigger("IsAttacking");
                //Shoot();
            }
        }
    }


    // NOTE! Basic enemy needs an empty child object called ProjectilePosition
    // This ProjectilePosition shall be set to where you want the projectiles to appear from.
    // The projectile itself that shoots out of this point has it's own script called EnemyProjectile
    // Basic Enemy prefab includes ProjectilePosition as it's child object so for this enemy you don't have to make a new one

    void Shoot()
    {
        Instantiate(projectile, projectilePos.position, Quaternion.identity);
    }

    public void TakeDamage(int damage) // Called when this enemy receives damage
    {
        currentHealth -= damage;
        Debug.Log($"{gameObject.name} took {damage} damage. Health: {currentHealth}/{MaxHealth}");

        // Destroy the enemy when health reaches zero
        if (currentHealth <= 0) Die();
    }

    // OnDrawGizmos logic below is the one that makes the points and the line appear in editor when they're all set up with the enemy

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(pointA.transform.position, 0.5f);
        Gizmos.DrawWireSphere(pointB.transform.position, 0.5f);
        Gizmos.DrawLine(pointA.transform.position, pointB.transform.position);
    }

    private void Die()
    {
        // Deal damage to boss cage (used for boss mechanics)
        soulCage.TakeCageDamage(1);

        // Disable instead of destroying (for reuse)
        gameObject.SetActive(false);
    }
}
