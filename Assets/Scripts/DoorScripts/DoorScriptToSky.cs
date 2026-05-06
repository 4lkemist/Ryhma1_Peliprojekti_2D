using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorScriptToSky : MonoBehaviour
{
    private string playerTag = "Player"; // trigger toinen -> Player tag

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
            LoadingScreenManager.Instance.LoadScene("Sky_Level");
        }
        else{
            SceneManager.LoadScene("Sky_Level");
        }
        
    }
}
