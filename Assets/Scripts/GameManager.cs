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

    public event System.Action<float, float> OnHealthChanged; // Event to notify listeners when health changes, passing current and max health as parameters
    public event System.Action OnPlayerDied; // Event to notify listeners when the player dies
    public event System.Action OnLevelCompleted; // Event to notify listeners when the level is completed

    
    public void LoadNextLevel() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); // Method to load the next level based on the current scene index
    public void RestartLevel() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Method to restart the current level by reloading the active scene
    public void LoadMainMenu() => SceneManager.LoadScene("MainMenu"); // Method to load the main menu scene by name


    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
    
       

    
}
