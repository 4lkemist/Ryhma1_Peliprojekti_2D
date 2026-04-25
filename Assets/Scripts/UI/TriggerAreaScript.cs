using UnityEngine;
using System.Collections;
public class TriggerAreaScript : MonoBehaviour
{
    //testi tuleeko näkyviin
    [Header("Canvas")]
    [SerializeField]
    public GameObject chatBoxcanvas;

    [Header("Trigger Settings")]
    [SerializeField] private bool triggerOnce = false; // If true, trigger only fires once
    [SerializeField] private float delayOnTriggerOnce = 5f; // How long chatbox stays visible


    // Tracks if trigger has already been used
    private bool hasTriggered = false;


    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only react to player
        if (!other.CompareTag("Player")) return;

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
        // Only hide on exit if not in trigger once mode
        if (!triggerOnce)chatBoxcanvas.SetActive(false);
       
    }

    private IEnumerator HideAfterDelay()
    {
        // Wait then hide chatbox after delay
        yield return new WaitForSeconds(delayOnTriggerOnce);
        chatBoxcanvas.SetActive(false);
    }
}
