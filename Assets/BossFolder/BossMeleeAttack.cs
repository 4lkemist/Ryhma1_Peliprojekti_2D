using System.Collections;
using System.Collections.Generic;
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
    private List<GameObject> platformsToDestroy = new List<GameObject>(); // List of platforms to destroy on impact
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
            Debug.Log("BossMeleeAttack hit a platform to destroy: " + other.gameObject.name);
            // add platform to list of platforms to destroy

           
            // Get the parent object instead of the child
            GameObject platform = other.transform.parent != null? other.transform.parent.gameObject: other.gameObject;


            // Add parent object to list
            platformsToDestroy.Add(platform);
           

            
            if (isDisabling) return;
            isDisabling = true;
            platformToDestroy = platform;
            StartCoroutine(DisableAfterDelay());
        }
    }


    private IEnumerator DisableAfterDelay()
    {
        
        yield return new WaitForSeconds(delayDisable); // Wait before disabling objects

        foreach (GameObject platform in platformsToDestroy)
        {
            if (platform != null)
            {
                platform.SetActive(false); // Disable all platforms in the list
            }
        }
        platformsToDestroy.Clear(); // Clear the list after disabling platforms
        ResetAndDisable();
        isDisabling = false;
       
    }
}
