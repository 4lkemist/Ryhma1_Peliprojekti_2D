using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{

    public Transform Player;

    public float ChaseSpeed;
    public float AggroDistance;
    public float StopDistance;

    public int MaxHealth = 3;
    private int currentHealth;

    [Header("Player Damage")]
    public float damageAmount = 10f;
    public float damageCooldown = 1f;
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

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"{gameObject.name} took {damage} damage. Health: {currentHealth}/{MaxHealth}");
        if (currentHealth <= 0) Destroy(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if (damageTimer > 0f) damageTimer -= Time.deltaTime;

        float distance = Vector2.Distance(transform.position, Player.position);

        if (distance > AggroDistance || distance <= StopDistance) return;

        transform.position = Vector2.MoveTowards(transform.position, Player.position, ChaseSpeed * Time.deltaTime);
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        if (!other.gameObject.CompareTag("Player")) return;
        if (damageTimer > 0f) return;

        GameManager.Instance.TakeDamage(damageAmount);
        damageTimer = damageCooldown;
    }
}
