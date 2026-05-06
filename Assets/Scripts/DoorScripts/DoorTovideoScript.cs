using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorSDoorTovideoScriptcriptNext : MonoBehaviour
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
            Debug.Log("PLAYERINSIDE");
            LoadNextScene();
        }
    }

    public void LoadNextScene()
    {
      

        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);//the scene that you want to load after the video has ended.
        }
        
    }
}
