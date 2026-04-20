using UnityEngine;

public class BossMonster : MonoBehaviour, IDamageable
{

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f; // Movement speed towards player
    [SerializeField] private string playerTag = "Player";

    [Header("Stats")]
    [SerializeField] private int maxHealth = 3; // Max HP of the monster
    [SerializeField] private float damageAmount = 10f; // Damage dealt to player on contact
    [SerializeField] private float bounceForce = 5f; // Force applied to player on collision

    [Header("References")]
    [SerializeField] private SoulCage soulCage;

    private int currentHealth;
    private Transform player; // Player transform(position) reference
    private GameManager gameManager;


    private Vector3 startPosition; // Spawn position (used for reset)



    private void Start()
    {

        gameManager = FindAnyObjectByType<GameManager>();

        GameObject playerObject = GameObject.FindGameObjectWithTag(playerTag); //Find player

        player = playerObject.transform; // Store transform position

    }

    private void OnEnable()
    {
        currentHealth = maxHealth;  // Reset health when monster is activated
        startPosition = transform.position;  // Save spawn position (used when resetting after death)
    }
    private void Update()
    {
        // Move towards player every frame
        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            moveSpeed * Time.deltaTime
        );
    }

    public void TakeDamage(int damage)
    {
        // Reduce health when taking damage
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // Deal damage to boss cage (used for boss mechanics)
        soulCage.TakeCageDamage(1);

        // Reset position back to original spawn point
        transform.position = startPosition;

        // Disable instead of destroying (for reuse)
        gameObject.SetActive(false);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        Rigidbody2D rb = other.gameObject.GetComponent<Rigidbody2D>();
        rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
        // If colliding with player  deal damage
        if (other.gameObject.CompareTag(playerTag))
        {

            gameManager.TakeDamage(damageAmount);
        }
    }


}



