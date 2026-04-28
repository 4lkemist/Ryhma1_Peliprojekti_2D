using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMinigame : MonoBehaviour
{

    void Start()
    {
        StartCoroutine(GameOverCountdown());
    }

    IEnumerator GameOverCountdown()
    {
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene("Fairy_Minigame");
    }
}
