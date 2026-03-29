using UnityEngine;
using UnityEngine.SceneManagement; // Scenemanager kiinni jotta päästään vaihtaa scenee

public class DoorScript : MonoBehaviour
{
    private string playerTag = "Player"; // trigger toinen -> Player tag
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(playerTag))
        {
            NextLevel();
        }
    }

    void NextLevel()
    {
<<<<<<< Updated upstream
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); // scene seuraava. 
=======
        GameManager.Instance.LoadMainMenu();
        GameManager.Instance.CompleteLevel(); // Kutsutaan GameManagerista metodia joka asettaa pelitilan LevelComplete tilaan ja kutsuu OnLevelCompleted tapahtuman

        GameManager.Instance.LoadNextLevel(); // Kutsutaan GameManagerista metodia joka vaihtaa seuraavaan leveliin
>>>>>>> Stashed changes
    }
}
