using UnityEngine;

public class CreditsScript : MonoBehaviour
{
    [SerializeField] private GameObject creditsBox;
    [SerializeField] private GameObject mainMenuBox;

    public void OnCreditsFinished()
    {
        Debug.Log("Credits finished");

        creditsBox.SetActive(false);
        mainMenuBox.SetActive(true);
    }

    public void OnEndGame()
    {
        LoadingScreenManager.Instance.LoadScene("_MainMenu");
    }
    public void CompleteLevel()
    {
        GameManager.Instance.CompleteLevel();
    }
}