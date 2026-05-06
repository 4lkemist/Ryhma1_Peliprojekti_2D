using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public void PlayGame() => GameManager.Instance.LoadNextLevel(); // Start the game by loading the next level, assuming the main menu is the first scene in the build index
    public void QuitGame() => GameManager.Instance.QuitGame(); // Quit the game, note that this will not work in the editor, only in a built executable
    public void LoadMainMenu() => GameManager.Instance.LoadMainMenu();

}
