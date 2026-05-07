using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorScript2 : MonoBehaviour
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
            LoadFairyMinigame();
        }
    }

    public void LoadFairyMinigame()
    {
        
        MinigameReturn.ReturnScene = SceneManager.GetActiveScene().name;
        MinigameReturn.ReturnPosition = transform.position;
        MinigameReturn.HasReturnPosition = true;

        if (LoadingScreenManager.Instance != null)
        {
            LoadingScreenManager.Instance.LoadScene("Fairy_Minigame");
        }
        else
        {
            Debug.LogWarning("[DoorScript] No LoadingScreenManager in scene — loading directly.");
            SceneManager.LoadScene("Fairy_Minigame");
        }
    }
}
