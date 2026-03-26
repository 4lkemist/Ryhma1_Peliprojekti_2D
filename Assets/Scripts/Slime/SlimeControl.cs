using UnityEngine;
using UnityEngine.EventSystems;

public class SlimeControl : MonoBehaviour, IDamageable

{
    [Header("Add Gamemanager")]
    [SerializeField] private GameManager gameManager;

    [Header("Monster Behavior")]
    [SerializeField]
    private float speed = 5f;

    [Header("Health")]
    public int MaxHealth = 3;
    private int currentHealth;

    [Header("Spot for A and B - monster move area")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    private float moveDirection = -1f; // 





    

    private string playerTag = "Player";

    private Rigidbody2D rb;
    private Animator animator;

    private Transform currentTarget;


    void Start()
    {
        
        animator = GetComponent<Animator>();
        currentHealth = MaxHealth;
        currentTarget = pointA;
        
    }



    void Update()
    {

        transform.Translate(Vector2.right * moveDirection * speed * Time.deltaTime);

        if (Mathf.Abs(transform.position.x - currentTarget.position.x) < 0.1f)
        {
            SwitchDirection();
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"{gameObject.name} took {damage} damage. Health: {currentHealth}/{MaxHealth}");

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
        if (collision.gameObject.CompareTag(playerTag))
        {
            Debug.Log("HIT PLAYER"); // remove later
            gameManager.TakeDamage(10f);
        }

      
    }

   
}
