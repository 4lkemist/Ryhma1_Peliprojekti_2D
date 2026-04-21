using System.Collections;
using UnityEngine;

public class Knockback : MonoBehaviour
{
    [Header("Knockback")]
    public float knockbackTime = 0.2f;
    public float horizontalForce = 8f;
    public float verticalForce = 5f;

    private Rigidbody2D rb;
    private Coroutine activeKnockback;

    public bool IsBeingKnockedBack { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // direction.x: positive = push right, negative = push left
    public void Trigger(Vector2 direction)
    {
        if (activeKnockback != null)
            StopCoroutine(activeKnockback);
        activeKnockback = StartCoroutine(KnockbackRoutine(direction));
    }

    private IEnumerator KnockbackRoutine(Vector2 direction)
    {
        IsBeingKnockedBack = true;

        Vector2 force = new Vector2(direction.x * horizontalForce, verticalForce);

        float elapsed = 0f;
        while (elapsed < knockbackTime)
        {
            elapsed += Time.fixedDeltaTime;
            rb.linearVelocity = force;
            yield return new WaitForFixedUpdate();
        }

        IsBeingKnockedBack = false;
        activeKnockback = null;
    }
}
