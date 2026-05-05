using UnityEngine;
using UnityEngine.InputSystem;

public class SwordCollectScript : MonoBehaviour
{

    [Header("Object to disable")]
    [SerializeField] GameObject NoNoAttackZone; // The attack disable zone to turn off when sword is collected

    [Header("Input")]
    [SerializeField] private PlayerInput playerInput;// Reference to the player's input component


    private bool playerInside = false; // Tracks if the player is inside the trigger
    private InputAction interactAction; // Cached reference to the Interact input action


    private void Awake()
    {
        // If not assigned in Inspector, find PlayerInput automatically in the scene
        if (playerInput == null)
            playerInput = FindFirstObjectByType<PlayerInput>();


        // Cache the Interact action for subscribe/unsubscribe
        interactAction = playerInput.actions["Interact"];
    }

    private void OnEnable()
    {
        // Subscribe to interact action when object is enabled
        if (interactAction != null)
            interactAction.performed += OnInteract;
    }

    private void OnDisable()
    {
        // Unsubscribe from interact action when object is disabled to prevent memory leaks
        if (interactAction != null)
            interactAction.performed -= OnInteract;
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        // Only react if player is inside the trigger
        if (!playerInside) return;

        // Disable the attack zone so the player can attack again
            NoNoAttackZone.SetActive(false);

        // Hide the sword pickup object from the scene
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Mark player as inside when they enter the trigger
        if (!other.CompareTag("Player")) return;

        playerInside = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Mark player as outside when they leave the trigger
        if (!other.CompareTag("Player")) return;

        playerInside = false;
    }
}

