using System.Collections;
using UnityEngine;

public class BossSpike : MonoBehaviour
{

    private GameManager gameManager;
    private string playerTag = "Player";


    [Header("Spike Settings")]
    [SerializeField] private float moveDistance = 2f;      // How far the spike rises from the ground
    [SerializeField] private float moveSpeed = 5f;         // How fast the spike rises
    [SerializeField] private float deactivationDelay = 2f; // How long spike stays before being destroyed
    [SerializeField] private float damageAmount = 15f;     // Damage dealt to player

    //[SerializeField] private float markerDuration = 2f;

    // Start and target positions for movement
    private Vector3 startPosition;
    private Vector3 targetPosition;


    void Start()
    {
        // Find GameManager in scene
        // Save starting position (spawn position)
        // Calculate target position (upwards movement)
        // Ensure spike starts at correct position
        // Start spike behavior

        gameManager = FindAnyObjectByType<GameManager>();
        startPosition = transform.position;
        targetPosition = startPosition + Vector3.up * moveDistance;
        transform.position = startPosition;
        StartCoroutine(SpikeRoutine());

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(playerTag)) // Check if spike collided with the player
        {
            gameManager.TakeDamage(damageAmount); // Deal damage to player through GameManager
        }
    }

    private IEnumerator SpikeRoutine()
    {

        // Move spike upward until it reaches the target position
        while (Vector3.Distance(transform.position, targetPosition) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }

        // Wait for a short moment before destroying the spike
        yield return new WaitForSeconds(deactivationDelay);

        Destroy(gameObject); //prefab 
    }
}
