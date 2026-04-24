using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TriggerAreaBed : MonoBehaviour
{
    // UI panel shown when player enters the trigger area
    [Header("Canvas")]
    [SerializeField]
    public GameObject BedPanel;


    private bool playerInside = false;



    void Start()
    {
        if (BedPanel == null)
        {
            Debug.LogError("BedPanel is NOT assigned!");
        }
    }
    private void OnTriggerEnter2D(Collider2D other) // Called when another collider enters this trigger
    {
        if (other.tag == "Player")
        {
            Debug.Log("Trigger enter");
            BedPanel.SetActive(true);
            playerInside = true;

            if (Keyboard.current.eKey.isPressed)
            {
                Debug.Log("Holding E"); // Interacti t�h�n 

            }

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        // Show the Bed interaction panel
        if (BedPanel != null)
            BedPanel.SetActive(false);

        playerInside = false;  // Player is no longer inside trigger
    }


    void Update()
    {
        if (playerInside && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("E pressed inside trigger");
            LoadingScreenManager.Instance.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);


        }
        

    }

}
