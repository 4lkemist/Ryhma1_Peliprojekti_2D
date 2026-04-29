
using System.Collections;
using UnityEngine;

public class TrapFreeze : MonoBehaviour
{
    // How long before the trap disables itself
    // How long the player is frozen
    // Damage dealt to the player
    // Tag used to detect player
    [Header("Trap Settings")]
    [SerializeField] private float disableDelay = 10f;
    [SerializeField] private float freezeTime = 6f;
    [SerializeField] private float dmgAmount = 15f;
    [SerializeField] private string playerTag = "Player";

    private GameManager gameManager;
    private bool isTriggered = false; // Prevents multiple triggers at the same time

    private Coroutine freezeCoroutine; // Track the freeze coroutine

    private void OnEnable()
    {
        isTriggered = false;
    }
    void Start()
    {
        // Find GameManager
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Prevent multiple triggers
        if (isTriggered) return;
        if (other.CompareTag(playerTag))
        {
            isTriggered = true;
            gameManager.TakeDamage(dmgAmount);

            Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();

            if (playerRb != null)
            {
                // Stop any existing freeze before starting a new one
                if (freezeCoroutine != null)
                    StopCoroutine(freezeCoroutine);

                freezeCoroutine = StartCoroutine(FreezePlayer(playerRb));
            }

            StartCoroutine(DisableTrapAfterDelay());
        }
    }

    private IEnumerator FreezePlayer(Rigidbody2D playerRb)
    {

        // Save original constraints
        RigidbodyConstraints2D originalConstraints = playerRb.constraints;

        // Stop movement immediately
        playerRb.linearVelocity = Vector2.zero;
        playerRb.angularVelocity = 0f;

        // Freeze player position and rotation
        playerRb.constraints = RigidbodyConstraints2D.FreezePositionX |
                               RigidbodyConstraints2D.FreezePositionY |
                               RigidbodyConstraints2D.FreezeRotation;

        try
        {
            yield return new WaitForSeconds(freezeTime);
        }
        finally
        {
            // finally block ALWAYS runs — even if coroutine is stopped or object disabled
            if (playerRb != null)
            {
                playerRb.constraints = originalConstraints;
                playerRb.linearVelocity = Vector2.zero; // clean release
            }

            freezeCoroutine = null;
        }
    }

    private IEnumerator DisableTrapAfterDelay()
    {
        // Wait before disabling trap
        yield return new WaitForSeconds(disableDelay);

        // Reset trigger state Disable trap GameObject (can be re-enabled later by Boss)
        isTriggered = false;
        gameObject.SetActive(false);
    }

    public void AnimationEnd()
    {
        gameObject.SetActive(false);
    }


}
