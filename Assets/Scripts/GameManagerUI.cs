using System.Collections;
using UnityEngine;

public class GameManagerUI : MonoBehaviour
{

    // Current and maximum health values used for UI display
    public float Health, MaxHealth;

    // Reference to the health bar UI script
    [SerializeField]
    private HealthBarUI healthBar;

    [SerializeField]
    private HpAnimatorScript _HpAnimatorScript;

    [Header("Death Freeze")]
    [SerializeField] private float deathFreezeDuration = 0.8f;

    [Header("Collected Power UI Slots")]
    [SerializeField] private GameObject[] powerSlots; // Array of UI elements (icons) shown on Canvas

    private int currentIndex = 0; // Keeps track of which slot should be activated next


    void Start()
    {
        MaxHealth = GameManager.Instance.MaxHealth; // Initialize MaxHealth from GameManager
        Health = GameManager.Instance.CurrentHealth; // Initialize Health from GameManager
        healthBar.SetMaxHealth(MaxHealth); // Set the max health on the health bar UI
        healthBar.SetHealth(Health); // Set the current health on the health bar UI
        _HpAnimatorScript.TestAnimation(Health); // Initialize the health animation based on the current health

        // Disable all UI power icons at the start of the game
        for (int i = 0; i < powerSlots.Length; i++)
        {
            powerSlots[i].SetActive(false);
        }

        GameManager.Instance.OnHealthChanged += HandleHealthChanged; // Subscribe to the health changed event to update the UI when health changes
        GameManager.Instance.OnPlayerDied += HandlePlayerDied; // Subscribe to the player died event to handle player death (e.g., respawn, reset health)
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnHealthChanged -= HandleHealthChanged; // Unsubscribe from the health changed event
            GameManager.Instance.OnPlayerDied -= HandlePlayerDied; // Unsubscribe from the player died event
        }
    }

    private void HandleHealthChanged(float current, float max)
    {
        Health = current; // Update the local Health variable with the current health value from the event
        MaxHealth = max; // Update the local MaxHealth variable with the max health value from the event
        healthBar.SetHealth(current); // Update the health bar UI with the new health value
        _HpAnimatorScript.TestAnimation(current); // Update the health animation based on the new
    }


    private void HandlePlayerDied()
    {
        StartCoroutine(DeathFreezeRoutine());
    }

    private IEnumerator DeathFreezeRoutine()
    {
        Time.timeScale = 0f; // Freeze everything: physics, animations, movement
        yield return new WaitForSecondsRealtime(deathFreezeDuration); // Wait in real time while game is frozen
        Time.timeScale = 1f; // Unfreeze before scene reload
        GameManager.Instance.RestartLevel(); // Reload the entire level, resets all enemies, objects and player
    }

    public void DieFreeze() // when we do die mechanic for player, we add it maybe here? - jyri/oliver
    {
        Debug.Log("DIe");
    }

    public void AddPowerToUI()
    {
        // Check if there is still space in the array
        if (currentIndex < powerSlots.Length)
        {
            // Activate the next UI slot (show icon on Canvas)
            powerSlots[currentIndex].SetActive(true);

            // Move to next index for future pickups
            currentIndex++;
        }
        else
        {
            // All slots already used
            Debug.Log("All power UI slots are already active.");
        }
    }
}
