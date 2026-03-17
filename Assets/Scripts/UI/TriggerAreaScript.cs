using UnityEngine;

public class TriggerAreaScript : MonoBehaviour
{
    //testi tuleeko näkyviin
    [Header("Canvas")]
    [SerializeField]
    public GameObject chatBoxcanvas;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("TRigger enter");
            chatBoxcanvas.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        chatBoxcanvas.SetActive(false);
    }
}
