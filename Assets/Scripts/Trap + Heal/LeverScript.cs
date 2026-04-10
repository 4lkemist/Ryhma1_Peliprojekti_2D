
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
public class LeverScript : MonoBehaviour
{

    [SerializeField] private string playerTag = "Player";

    [Header("Enable These GameObjects when Interacted")]
    [SerializeField] private GameObject[] targetObjects; // ARRAY Objects that will be enabled when lever is used

    [Header("Cooldown Settings")]
    [SerializeField] private float cooldownTime = 4f; // Time before lever can be used again

    private bool playerInside = false;  // True when player is inside the trigger area
    private bool isActivated = false;  // Prevents lever from being used multiple times


    private void OnTriggerEnter2D(Collider2D collision) 
    {
        if (collision.CompareTag(playerTag)) // Player entered
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision) 
    {
        if (collision.CompareTag(playerTag)) // Player exit
        {
            playerInside = false;
        }
    }

    // This method activates the lever logic
    void LeverActivated()
    {
        isActivated = true;

        foreach (GameObject obj in targetObjects) // Loop through all target objects
        {
            if (obj != null) // Safety check to avoid null errors
            {
                obj.SetActive(true);
            }
        }

        // Start cooldown timer
        StartCoroutine(ResetLever());
    }
    private IEnumerator ResetLever() // Waits for cooldownTime seconds and unlocks the lever
    {
        yield return new WaitForSeconds(cooldownTime);


        isActivated = false; // Lever can be used again
        Debug.Log("lever is:" + isActivated);

    }


    private void Update()
    {
        // Check:
        // 1. Player is inside trigger area
        // 2. Lever is not on cooldown
        // 3. Keyboard exists (Input System safety check)
        // 4. Player pressed E key THIS frame
        // 5. At least one target object is currently disabled
        if (playerInside &&
            !isActivated &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame &&
            HasDisabledObject())
        {
            LeverActivated();
        }
    }

    private bool HasDisabledObject() // Checks if there is at least one disabled object in the array !!! 
    {
        foreach (GameObject obj in targetObjects)
        {
            if (obj != null && !obj.activeSelf)
            {
                return true; // Found at least one disabled object
            }
        }
        return false; // All objects are already enabled
    }
}
