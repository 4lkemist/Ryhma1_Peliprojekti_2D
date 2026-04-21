using UnityEngine;

// Enemy behaviour: chases the player when in aggro range and deals damage on contact
public class Enemy : MonoBehaviour, IDamageable
{
    // Reference to the player's transform for distance checks and movement targeting
    public Transform Player;

    // Movement speed while chasing the player
    public float ChaseSpeed;
    // Distance at which the enemy starts chasing the player
    public float AggroDistance;
    // Distance at which the enemy stops moving toward the player (melee range)
    public float StopDistance;

    // Maximum hit points for this enemy
    public int MaxHealth = 3;
    // Tracks current hit points at runtime
    private int currentHealth;

    [Header("Player Damage")]
    // Amount of damage dealt to the player per hit
    public float damageAmount = 10f;
    // Minimum seconds between consecutive damage hits (prevents instant kill on contact)
    public float damageCooldown = 1f;
    // Counts down to zero between hits
    private float damageTimer;

    void Start()
    {
        currentHealth = MaxHealth;

        // Auto-find the player if not assigned (needed for spawned enemies)
        {
           if (Player == null && GameManager.Instance != null)
                Player = GameManager.Instance.Player.transform;
        }
    }

    // Called by weapons/attacks to reduce enemy health
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"{gameObject.name} took {damage} damage. Health: {currentHealth}/{MaxHealth}");
        // Destroy the enemy when health reaches zero
        if (currentHealth <= 0) Destroy(gameObject);
    }

    void Update()
    {
        // Tick down the damage cooldown each frame
        if (damageTimer > 0f) damageTimer -= Time.deltaTime;

        float distance = Vector2.Distance(transform.position, Player.position);

        // Do nothing if the player is out of aggro range or already within stop distance
        if (distance > AggroDistance || distance <= StopDistance) return;

        // Move toward the player at chase speed
        transform.position = Vector2.MoveTowards(transform.position, Player.position, ChaseSpeed * Time.deltaTime);
    }

    // Deals damage to the player while the enemy stays in contact, respecting the cooldown
    private void OnCollisionStay2D(Collision2D other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        if (damageTimer > 0f) return;

        GameManager.Instance.TakeDamage(damageAmount, transform.position);
        // Reset cooldown so the next hit can't trigger immediately
        damageTimer = damageCooldown;
    }
}
