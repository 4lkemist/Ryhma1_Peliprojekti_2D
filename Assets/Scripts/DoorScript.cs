using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorScript : MonoBehaviour
{
    private string playerTag = "Player"; // trigger toinen -> Player tag
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            LoadMainMenu();
        }
    }

    public void LoadMainMenu()
    {
        LoadingScreenManager.Instance.LoadScene("Underground_blockout");
    }
}
