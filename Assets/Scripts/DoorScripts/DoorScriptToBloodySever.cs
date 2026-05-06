using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorScriptToBloodySever : MonoBehaviour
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
            LoadingScreenManager.Instance.LoadScene("BloodySever");
        }
        else{
            SceneManager.LoadScene("BloodySever");
        }
        
    }
}
