using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float speed;
    public int startingPoint;
    public Transform[] points;

    private int i;
    private Rigidbody2D rb;
    private Rigidbody2D playerRb;
    private Vector2 platformDelta;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.position = points[startingPoint].position;
    }

    void FixedUpdate()
    {
        Vector2 currentPos = rb.position;

        if (Vector2.Distance(currentPos, points[i].position) < 0.02f)
        {
            i++;
            if (i == points.Length)
            {
                i = 0;
            }
        }

        Vector2 newPos = Vector2.MoveTowards(currentPos, points[i].position, speed * Time.fixedDeltaTime);
        platformDelta = newPos - currentPos;
        rb.position = newPos;

        if (playerRb != null && playerRb.linearVelocity.y <= 1f)
        {
            playerRb.position += platformDelta;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerRb = null;
        }
    }
}
