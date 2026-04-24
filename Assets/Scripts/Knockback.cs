using System.Collections;
using UnityEngine;

public class Knockback : MonoBehaviour
{
    [Header("Knockback")]
    public float knockbackTime = 0.2f;
    public float horizontalForce = 8f;
    public float verticalForce = 5f;
    public float hitDirectionalForce = 10f; // Extra force applied along the raw hit direction (both axes)
    public AnimationCurve knockbackCurve; // Optional curve to modulate force over time (x: 0-1 normalized time, y: multiplier)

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
        

        Vector2 force = new Vector2(direction.x * horizontalForce, verticalForce) + direction * hitDirectionalForce;
        Debug.Log($"[Knockback] Triggered on {gameObject.name} | direction: {direction} | inputForce (horizontal): {direction.x * horizontalForce} | constForce (vertical): {verticalForce} | hitDirectionalForce: {direction * hitDirectionalForce} | total force: {force}");

        float elapsed = 0f;
        while (elapsed < knockbackTime)
        {
            elapsed += Time.fixedDeltaTime;
            float t = Mathf.Clamp01(elapsed / knockbackTime);
            float multiplier = (knockbackCurve != null && knockbackCurve.length > 0) ? knockbackCurve.Evaluate(t) : 1f;
            rb.linearVelocity = force * multiplier;
            yield return new WaitForFixedUpdate();
        }

        IsBeingKnockedBack = false;
        activeKnockback = null;
    }
}
