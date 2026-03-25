using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TriggerAreaBed : MonoBehaviour
{
   
    [Header("Canvas")]
    [SerializeField]
    public GameObject BedPanel;


    private bool playerInside = false;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("Trigger enter");
            BedPanel.SetActive(true);
            playerInside = true;

            if (Keyboard.current.eKey.isPressed)
            {
                Debug.Log("Holding E"); // Interacti tähän 

            }

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {

        if (BedPanel != null)
            BedPanel.SetActive(false);

        playerInside = false;
    }

    void Update()
    {
        if (playerInside && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("E pressed inside trigger");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

            
        }
        if (BedPanel != null)
        {
            Debug.Log("BEDPanelNull");
        }
        
    }

}
