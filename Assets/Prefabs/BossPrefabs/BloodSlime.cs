using UnityEngine;

public class BloodSlimeControl : MonoBehaviour, IDamageable

{
    // Reference to GameManager for dealing damage to the player
    [Header("Add Gamemanager Here")]
    [SerializeField] private GameManager gameManager;

    // Movement speed of the slime
    [Header("Monster Behavior")]
    [SerializeField]
    private float speed = 5f;

    // Health values for this enemy
    [Header("Health")]
    public int MaxHealth = 3;
    private int currentHealth;

    // Patrol points between which the slime moves
    [Header("Spot for A and B - monster move area")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;

    // Direction of movement on the X axis
    // -1 = left, 1 = right
    private float moveDirection = -1f;

    private bool isFacingRight = false; // Track the current facing direction of the slime







    private string playerTag = "Player";

    private Rigidbody2D rb;
    private Animator animator;
    private DamageFlash damageFlash;

    private Transform currentTarget; // Current patrol target that the slime is moving toward


    private void Awake()
    {
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }
        
    }

    void Start()
    {
        if (pointA == null)
        {
            GameObject PA = GameObject.Find("PointA");

            if (PA != null) pointA = PA.transform;
            else Debug.LogError("PointA EI LÖYDY! Tarkista nimi scenessä.");


        }
        if (pointB == null)
        {
            GameObject PB = GameObject.Find("PointB");
            if (PB != null) pointB = PB.transform;
            else Debug.LogError("PointB EI LÖYDY! Tarkista nimi scenessä.");
        }


        animator = GetComponent<Animator>(); // Get Animator component from this object
        damageFlash = GetComponentInChildren<DamageFlash>();
        currentHealth = MaxHealth; // Set current health to maximum at start
        currentTarget = pointA; // Start by moving toward pointA

    }



    void Update()
    {
       

        // Move continuously left or right based on moveDirection
        transform.Translate(Vector2.right * moveDirection * speed * Time.deltaTime);

        // If slime is close enough to current target point, switch direction
        if (Mathf.Abs(transform.position.x - currentTarget.position.x) < 0.1f)
        {
            SwitchDirection();
        }
    }

    public void TakeDamage(int damage) // Called when this enemy receives damage
    {
        currentHealth -= damage;
        Debug.Log($"{gameObject.name} took {damage} damage. Health: {currentHealth}/{MaxHealth}");
        damageFlash?.CallDamageFlash();

        // Destroy the enemy when health reaches zero
        if (currentHealth <= 0) Destroy(gameObject);
    }
    private void SwitchDirection()
    {
        // Change target (A / B)
        currentTarget = currentTarget == pointA ? pointB : pointA;

        // Change Direction 1 or -1
        moveDirection *= -1f;

        // flip 
        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(playerTag)) // Check if slime collided with the player
        {
            Debug.Log("HIT PLAYER"); // remove later
            gameManager.TakeDamage(15f); // Deal damage to player through GameManager
        }


    }


}
