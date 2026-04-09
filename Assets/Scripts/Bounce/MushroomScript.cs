using System.Collections;
using UnityEngine;


public class MushroomScript : MonoBehaviour
{
    [Header("Bounce Settings")]
    [SerializeField] private float bounceForce = 50f; //Bounce force strength (how high the player will bounce)
    [SerializeField] private bool triggerOnce = false; // Choose if you want to object to be usable more than once yes/no
    [SerializeField] private float lifeTime = 2.0f; // if object is not reusable, this is lifetime for that gameobject
    

    [Header("Player Tag")]
    [SerializeField] private string playerTag = "Player";

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag(playerTag))
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();


            if (rb != null)
            {
                // This prevents "soft" or inconsistent jumps if player is falling or already moving up
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

                // ForceMode2D.Impulse = instant force (like a jump)
                rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);
                if (triggerOnce)
                {
                    StartCoroutine(DisableAfterDelay());
                }



            }

        }
    }

    private IEnumerator DisableAfterDelay()
    {
        yield return new WaitForSeconds(lifeTime);
        transform.parent.gameObject.SetActive(false);
    }
}