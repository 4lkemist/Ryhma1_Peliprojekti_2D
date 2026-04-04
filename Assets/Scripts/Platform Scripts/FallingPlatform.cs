using UnityEngine;
using System.Collections;

public class FallingPlatform : MonoBehaviour
{
    public float FallDelay = 2f; // Time in seconds before the platform starts falling after being stepped on
    public float destroyDelay = 1f; // Time in seconds before the platform is destroyed after it starts falling

    bool isFalling;
    Rigidbody2D rb;


    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
       if(!isFalling && collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Fall());
        }
    }

    private IEnumerator Fall()
    {
        isFalling = true;
        yield return new WaitForSeconds(FallDelay);
        rb.bodyType = RigidbodyType2D.Dynamic; // Change to Dynamic to start falling
        Destroy (gameObject, destroyDelay); // Destroy the platform after a delay to allow it to fall off-screen
    }

}
