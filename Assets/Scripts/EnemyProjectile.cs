using Unity.VisualScripting;
using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{

    private GameObject player;
    private Rigidbody2D rb;
    public float force;
    private float timer;
    public float lifetime;

    // Reference to GameManager (used to damage player)
    private GameManager gameManager;

    // Void Start first finds the player by it's tag called "Player".
    // Then after that comes the logic that allows the projectile to be shot at the player's position.
    // We use public float force to determine how fast the projectile travels
    // You can change the projectile force value in the editor

    void Start()
    {

        gameManager = FindFirstObjectByType<GameManager>();
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
       

        Vector3 direction = player.transform.position - transform.position;
        rb.linearVelocity = new Vector2(direction.x, direction.y).normalized * force;
    }


    void Update()
    {
        // This is the lifetime of the projectile. When it reaches the set time limit, it will be destroyed so it doesn't remain forever in the scene
        // You can change the projectile lifetime in the editor too

        timer += Time.deltaTime;

        if(timer > lifetime)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        // When the projectile makes contact with the player, or the level terrain it will be destroyed

        if(other.gameObject.CompareTag("Player"))
        {
            
            gameManager.TakeDamage(10f, transform.position); // How much damage.
            Destroy(gameObject);
        }

        if (other.gameObject.CompareTag("Terrain"))
        {
            Destroy(gameObject);
        }
    }
}
