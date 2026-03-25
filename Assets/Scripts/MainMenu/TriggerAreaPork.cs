using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;
using System.Collections;

public class TriggerAreaPork : MonoBehaviour
{

    [Header("Canvas")]
    [SerializeField]
    public GameObject DogPanel;
    public GameObject DogPark;

    private bool playerInside = false;


    void Start()
    {
        StartCoroutine(ShowPanel());
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("TRigger enter");
            DogPanel.SetActive(true);
            playerInside = true;

            if (Keyboard.current.eKey.isPressed)
            {
                Debug.Log("Holding E"); // Interacti tähän 

            }

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        DogPanel.SetActive(false);
        playerInside = false;
    }

    void Update()
    {
        if (playerInside && Keyboard.current.eKey.wasPressedThisFrame)
        {
            DogPark.SetActive(true);
            Debug.Log("E pressed inside trigger");

            StartCoroutine(ShowPanel());

        }
    }

    IEnumerator ShowPanel()
    {
        
        yield return new WaitForSeconds(3f);
        DogPark.SetActive(false);
    }

}
