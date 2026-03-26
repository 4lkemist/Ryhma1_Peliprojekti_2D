using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class TriggerAreaPork : MonoBehaviour
{

    [Header("Canvas")]
    [SerializeField]
    public GameObject DogPanel; // Panel when palyer enters trigger
    public GameObject DogPark; // panel shown when player presses E

    private bool playerInside = false;


    void Start()
    {
        // start corountine, will hide DogPArk after delay
        StartCoroutine(ShowPanel());
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the object is the player
        if (other.tag == "Player")
        {
            Debug.Log("TRigger enter");
            DogPanel.SetActive(true); // Show interaction UI panel
            playerInside = true; // Mark that player is inside trigger

            if (Keyboard.current.eKey.isPressed)
            {
                Debug.Log("Holding E"); // Interact

            }

        }
    }
    private void OnTriggerExit2D(Collider2D collision) // Called when player exits the trigger area
    {
        DogPanel.SetActive(false);
        playerInside = false;
    }

    void Update()
    {
        // If player is inside trigger AND presses E this frame
        if (playerInside && Keyboard.current.eKey.wasPressedThisFrame)
        {
            DogPark.SetActive(true);
            Debug.Log("E pressed inside trigger");

            StartCoroutine(ShowPanel()); // Start timer to hide DogPark after delay

        }
    }

    IEnumerator ShowPanel()
    {

        yield return new WaitForSeconds(3f); // Wait for 3 seconds 
        DogPark.SetActive(false); // Hide DogPark panel
    }

}
