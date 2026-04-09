
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
public class LeverScript : MonoBehaviour
{

    [SerializeField] private string playerTag = "Player";

    [Header("Enable This GameObject when Interacted")]
    [SerializeField] private GameObject GameObjectToEnable; // Object that will be enabled when lever is used

    [Header("Cooldown Settings")]
    [SerializeField] private float cooldownTime = 4f; // Time before lever can be used again

    private bool playerInside = false;  // True when player is inside the trigger area
    private bool isActivated = false;  // Prevents lever from being used multiple times


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            playerInside = true;
            Debug.Log("Player IN AREA"); // remove later



        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(playerTag))
        {
            playerInside = false;
            Debug.Log("Player LEFT AREA"); // remove later

        }
    }

    // This method activates the lever logic
    void LeverActivated()
    {
        isActivated = true;
        if (GameObjectToEnable != null)
        {
            GameObjectToEnable.SetActive(true); // Enable target object
            
        }
        else
        {
            Debug.LogWarning("GameObjectToEnable is missing in Inspector!");
        }
        StartCoroutine(ResetLever());

    }
    private IEnumerator ResetLever() // Waits for cooldownTime seconds and unlocks the lever
    {
        yield return new WaitForSeconds(cooldownTime);

        isActivated = true; // Lever can be used again
        Debug.Log("lever is:" + isActivated);
        
    }


    private void Update()
    {
        // Check:
        // 1. Player is inside trigger area
        // 2. Lever has not been used yet
        // 3. Keyboard exists (Input System safety check)
        // 4. Player pressed E key THIS frame
        if (playerInside && !isActivated && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            LeverActivated();
        }
    }
}
