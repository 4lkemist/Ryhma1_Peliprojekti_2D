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
        chatLastBoxcanvas.SetActive(true);
        yield return new WaitForSeconds(delayOnTriggerOnce);
        chatLastBoxcanvas.SetActive(false);
    }
}
