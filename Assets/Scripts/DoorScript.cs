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
        SceneManager.LoadScene("_mainmenu");
       // GameManager.Instance.LoadNextLevel(); // Kutsutaan GameManagerista metodia joka vaihtaa seuraavaan leveliin
      //  GameManager.Instance.CompleteLevel(); // Kutsutaan GameManagerista metodia joka asettaa pelitilan LevelComplete tilaan ja kutsuu OnLevelCompleted tapahtuman

    }
}
