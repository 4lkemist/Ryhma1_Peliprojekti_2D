using UnityEngine;

public class MushroomScript : MonoBehaviour
{

    [SerializeField] private float bounceForce = 20f;
    [SerializeField] private string playerTag = "Player";

    // delay?

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag(playerTag))
        {
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();

            if (playerRb != null)
            {
                // Check if player is coming from above
                if (collision.contacts[0].normal.y < -0.5f)
                {
                    // Apply upward force (bounce)
                    playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, bounceForce);
                }
            }


        }
    }







}
