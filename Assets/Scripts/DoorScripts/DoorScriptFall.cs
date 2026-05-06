using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorScriptFall : MonoBehaviour
{
    private string playerTag = "Player"; // trigger toinen -> Player tag

    private void Awake()
    {
        // If the player already completed the minigame, this door is done.
        if (MinigameReturn.FairyMinigameCompleted)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            LoadNextScene();
        }
    }

    public void LoadNextScene()
    {
      

        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.LoadScene("Underground_Blockout");
        }
        else{
            SceneManager.LoadScene("Underground_Blockout");
        }
        
    }
}
