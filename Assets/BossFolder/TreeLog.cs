using UnityEngine;

public class TreeLog : MonoBehaviour
{

    [Header("Fall Settings")]
    [SerializeField] private float fallSpeed = 10f; // Downward speed

    //[SerializeField] private string groundLayerName = "Ground";
    private int groundLayer;
    private Rigidbody2D rb;
    private bool hasHitGround = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        groundLayer = LayerMask.NameToLayer("Ground");
    }

    private void OnEnable()
    {
        // Reset state
        hasHitGround = false;

        // Disable physics movement
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.gravityScale = 0f;

        // Optional: keep rotation locked
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }
    private void Update()
    {
        if (hasHitGround) return;

        // Move down manually
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == groundLayer)
        {
            Debug.Log("Log hit ground");

            hasHitGround = true;
            //no tree bounce
            rb.constraints = RigidbodyConstraints2D.FreezePositionX |
                 RigidbodyConstraints2D.FreezePositionY |
                 RigidbodyConstraints2D.FreezeRotation;

            // Snap slightly to avoid jitter (optional)
            rb.linearVelocity = Vector2.zero;
        }
    }
}