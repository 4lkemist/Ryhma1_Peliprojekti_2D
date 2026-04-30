using UnityEngine;

public class FlowerBallScriptRight : MonoBehaviour
{
    [SerializeField]
    public float speed = 5f; // speed of the projectile

    private string playerTag = "Player";

    // Reference to GameManager (used to damage player)
    private GameManager gameManager;
    // Determines bullet type (normal / fire)
    private bool bulletType;

    private Rigidbody2D rb;
    Animator animator;

    private bool hasHit = false; // check for double hits.




    void Start()
    {
        animator = GetComponent<Animator>();
        // Find GameManager in the scene
        gameManager = FindFirstObjectByType<GameManager>();
        // Get Rigidbody2D component from this object
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            Debug.LogError("Rigidbody2D missing from bullet prefab!");
        if (gameManager == null)
        {
            Debug.LogError("GameManager not found in scene!");
        }

    }

    void Update()
    {

        // bullet type if / else -- change bullet bahivour 
        if (bulletType)
        {

            // fire bullet
            transform.Translate(Vector3.right * speed * Time.deltaTime);
            rb.gravityScale = 0;


        }
        else
        {
            // normal bullet
            transform.Translate(Vector3.right * speed * Time.deltaTime);

        }


    }


    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (hasHit) return; // Double hit checker

        //object hit player tag -- PLAYEE
        if (collision.gameObject.CompareTag(playerTag))
        {
            animator.SetTrigger("Hit"); // Inside animator is destroy..
            speed = 0f;
            hasHit = true; // mark hit as true

            gameManager.TakeDamage(10f, transform.position); // How much damage. 


        }


        if (collision.gameObject.name == "TriggerDestroy" || collision.gameObject.name == "TriggerDestroy2")
        {
            animator.SetTrigger("Hit"); // Inside animator is destroy..
            speed = 0f;


        }

    }

    public void SetBulletType(bool type) // Called from FlowerScript to set bullet type(normal or fire)
    {
        bulletType = type;
    }



    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}
