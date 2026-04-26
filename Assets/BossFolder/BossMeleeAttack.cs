using System.Collections;
using UnityEngine;

public class BossMeleeAttack : MonoBehaviour
{

    private GameManager gameManager;

    private string playerTag = "Player";

    [Header("Attack")]
    [SerializeField] private bool isActive = true;  // Controls if attack is currently active
    [SerializeField] private Transform spawnPoint;  // Starting position for the attack
    [SerializeField] private float dmgAmount = 5f;  // Damage dealt to player
    [SerializeField] private float attackSpeed = 5f; // Movement speed of attack
    [SerializeField] private float delayDisable = 2f; // Delay before disabling attack and log

    private bool isDisabling = false; // Prevents multiple coroutine calls

    private GameObject platformToDestroy; // destoy this on impact

    void Start()
    {
        // Find GameManager
        gameManager = FindAnyObjectByType<GameManager>();


    }

    // Update is called once per frame
    private void Update()
    {
        if (!isActive) return; // Stop movement if attack is not active

        // Move right -> left
        transform.position += Vector3.left * attackSpeed * Time.deltaTime; // Move attack from right to left
    }


    private void OnEnable()
    {
        // Reset attack state when object is enabled
        isActive = true;
        isDisabling = false;


        if (spawnPoint != null)
        {
            transform.position = spawnPoint.position; // Move attack to starting position
        }
    }
    private void ResetAndDisable()
    {
        isActive = false;

        if (spawnPoint != null)
        {
            transform.position = spawnPoint.position; // Reset position to spawn point
        }

        gameObject.SetActive(false); // Disable attack object
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActive) return;

        if (other.gameObject.CompareTag(playerTag))
        {
            gameManager.TakeDamage(dmgAmount); // Deal damage to player 
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("PlatformToDestroy"))
        {
            if (isDisabling) return;
            isDisabling = true;
            platformToDestroy = other.gameObject; 
            StartCoroutine(DisableAfterDelay());
        }


    }

    private IEnumerator DisableAfterDelay()
    {
        //isActive = false; // Stop movement immediately
        yield return new WaitForSeconds(delayDisable); // Wait before disabling objects


        platformToDestroy.SetActive(false); // Disable TreeLog object


        ResetAndDisable(); // Disable melee attack object
        isDisabling = false;
    }
}
