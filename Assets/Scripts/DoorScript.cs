using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorScript : MonoBehaviour
{
    private string playerTag = "Player"; // trigger toinen -> Player tag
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

       LoadingScreenManager.Instance.LoadScene("Fairy_Minigame");
    }
}
