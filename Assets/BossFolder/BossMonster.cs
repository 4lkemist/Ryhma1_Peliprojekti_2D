using UnityEngine;

public class BossMonster : MonoBehaviour, IDamageable
{

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f; // Movement speed towards player
    [SerializeField] private string playerTag = "Player";

    [Header("Stats")]
    [SerializeField] private int maxHealth = 3; // Max HP of the monster
    [SerializeField] private float damageAmount = 10f; // Damage dealt to player on contact
  
    [Header("References")]
    [SerializeField] private SoulCage soulCage;

    private int currentHealth;
    private Transform player; // Player transform(position) reference
    private GameManager gameManager;

    private SpriteRenderer spriteRenderer; 
   
    private Vector3 startPosition; // Spawn position (used for reset)

    private DamageFlash damageFlash;

    private void Awake()
    {
        // Get components in Awake so they are ready before OnEnable
        damageFlash = GetComponentInChildren<DamageFlash>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {

        // Find GameManager in scene
        gameManager = FindAnyObjectByType<GameManager>();

        // Find player by tag and store transform
        GameObject playerObject = GameObject.FindGameObjectWithTag(playerTag);
        player = playerObject.transform;



    }

    private void OnEnable()
    {
        currentHealth = maxHealth;  // Reset health when monster is activated
        startPosition = transform.position;  // Save spawn position (used when resetting after death)

        spriteRenderer.material.SetFloat("_FlashAmount", 0f);
        // Reset color back to original on respawn

        
    }
    private void Update()
    {
        // Move towards player every frame
        transform.position = Vector2.MoveTowards(
            transform.position,
            player.position,
            moveSpeed * Time.deltaTime
        );

        // Calculate horizontal direction to player
        float direction = player.position.x - transform.position.x;

        // Prevent jitter when monster is very close to player on X axis
        if (Mathf.Abs(direction) < 0.01f) return;


        // Flip sprite based on player direction
        if (direction != 0) 
        {
            transform.localScale = new Vector3(
                direction > 0 ? -1f : 1f,
                1f,
                1f
            );
        }
    }

    public void TakeDamage(int damage)
    {
        damageFlash?.CallDamageFlash();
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
        // Only react to player collision
        if (!other.gameObject.CompareTag(playerTag)) return;

        
        // If colliding with player  deal damage
        if (other.gameObject.CompareTag(playerTag))
        {
            // Deal damage to player through GameManager
            gameManager.TakeDamage(damageAmount);
        }
    }


}



