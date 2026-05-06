using UnityEngine;
using System.Collections;
public class TriggerAreaScript : MonoBehaviour
{
    //testi tuleeko näkyviin
    [Header("Canvas")]
    [SerializeField]
    public GameObject chatBoxcanvas;
    public GameObject chatLastBoxcanvas;

    [Header("Trigger Settings")]
    [SerializeField] private bool triggerOnce = false; // If true, trigger only fires once
    [SerializeField] private float delayOnTriggerOnce = 5f; // How long chatbox stays visible
    [SerializeField] private float startCountDown = 5f; // How long till last chatgpt

    [Header("Hidden Walls Till Interacted")]
    [SerializeField] private GameObject wallLeft;
    [SerializeField] private GameObject wallRight;

    // Tracks if trigger has already been used
    private bool hasTriggered = false;
    // Tracks if player is still inside the trigger
    private bool playerInsideTrigger = false; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only react to player
        if (!other.CompareTag("Player")) return;

        // Player entered the trigger
        playerInsideTrigger = true;

        // enable walls when player inside IF no null
        if (wallLeft != null) wallLeft.SetActive(true);  
        if ( wallRight != null) wallRight.SetActive(true);

        // If triggerOnce and already triggered, do nothing
        if (triggerOnce && hasTriggered) return;

        // Show chatbox
        chatBoxcanvas.SetActive(true);

        if (triggerOnce)
        {
            // Mark as triggered and start hide timer
            hasTriggered = true;
            StartCoroutine(HideAfterDelay());
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        playerInsideTrigger = false; // Player left the trigger
        // Only hide on exit if not in trigger once mode
        if (!triggerOnce) chatBoxcanvas.SetActive(false);

    }

    private IEnumerator HideAfterDelay()
    {
        // Wait then hide chatbox after delay
        yield return new WaitForSeconds(delayOnTriggerOnce);
        chatBoxcanvas.SetActive(false);

        // Start countdown then show last chatbox
        StartCoroutine(ShowLastChatBox());
    }

    private IEnumerator ShowLastChatBox()
    {
        // Wait for countdown before showing last chatbox
        yield return new WaitForSeconds(startCountDown);

        // Only show last chatbox if player is still inside the trigger
        if (!playerInsideTrigger) yield break;

        chatLastBoxcanvas.SetActive(true);
        yield return new WaitForSeconds(delayOnTriggerOnce);
        chatLastBoxcanvas.SetActive(false);
    }
}
