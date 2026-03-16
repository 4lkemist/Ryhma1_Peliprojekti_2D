using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance { get; private set; } // Singleton instance of the GameManager

    public enum Gamestate { Playing, Paused, GameOver, LevelComplete }

    public Gamestate CurrentState;
    public float MaxHealth = 100f;
    public float CurrentHealth;

    public Player Player;

    [Header("Pause Menu")]
    [SerializeField] private GameObject pausePanel;

    public event System.Action<float, float> OnHealthChanged;
    public event System.Action OnPlayerDied;
    public event System.Action OnLevelCompleted;
    public event System.Action<bool> OnPauseChanged; // true = paused, false = resumed

    
    public void LoadNextLevel() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); // Load the next scene in the build index
    public void RestartLevel() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Reload the current scene
    public void LoadMainMenu() => SceneManager.LoadScene("MainMenu"); // Load the main menu scene, make sure to set the correct name in the build settings
    public void QuitGame() => Application.Quit(); // Quit the application, note that this will not work in the editor, only in a built executable


   
    private void Awake()
    {
        Instance = this; // Set the singleton instance to this object when it awakens
        Player = GameObject.FindWithTag("Player").GetComponent<Player>(); // Find the player object in the scene and get its Player component
        CurrentHealth = MaxHealth; // Initialize current health to max health at the start of the
    }

   public void TakeDamage(float amount)// Method to apply damage to the player
    {
        CurrentHealth -= amount; // Reduce current health by the damage amount
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, MaxHealth); // Clamp current health between 0 and max health
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth); // Invoke the health changed event
        if (CurrentHealth <= 0f) OnPlayerDied?.Invoke(); // If health drops to 0 or below, invoke the player died event
    } 

    public void Heal(float amount) // Method to heal the player
    {
        CurrentHealth += amount; // Increase current health by the healing amount
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, MaxHealth); // Clamp current health between 0 and max health
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth); // Invoke the health changed event
    }


public void CompleteLevel()
{
    CurrentState = Gamestate.LevelComplete;
    OnLevelCompleted?.Invoke();
}

public void PauseGame()
    {
        CurrentState = Gamestate.Paused;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
        OnPauseChanged?.Invoke(true);
    }

    public void ResumeGame()
    {
        CurrentState = Gamestate.Playing;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
        OnPauseChanged?.Invoke(false);
    }

    // Wire these to Resume / Main Menu buttons in Inspector (Button → OnClick)
    public void OnResumeClicked() => ResumeGame();
    public void OnMainMenuClicked() => LoadMainMenu();
    
       

    
}
