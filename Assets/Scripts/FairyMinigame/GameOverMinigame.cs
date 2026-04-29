using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMinigame : MonoBehaviour
{

    void Start()
    {
        StartCoroutine(GameOverCountdown()); // start GameOverCountdown
    }

    IEnumerator GameOverCountdown()
    {
        yield return new WaitForSeconds(3); // counts for 3 seconds
        SceneManager.LoadScene("Fairy_Minigame"); // load the scene written here
    }
}
