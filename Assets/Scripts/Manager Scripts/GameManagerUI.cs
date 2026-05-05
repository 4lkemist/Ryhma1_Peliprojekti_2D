using System.Collections;
using UnityEngine;
using TMPro;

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

    //Power counter UI
    [Header("Collected Power Counter")]
    [SerializeField] private GameObject powerBoxUI; // Full UI panel / box
    [SerializeField] private TextMeshProUGUI powerText; // UI text element
    [SerializeField] private float powerUIVisibleTime = 2f; // ShowTimeDelay
    [SerializeField] private float slideInDuration = 0.3f;  // Duration of slide in animation
    [SerializeField] private float slideOutDuration = 0.3f; // Duration of slide out animation
    [SerializeField] private float SlideAmount = 30f; // How much Slide happens


    private int powerCount = 0; // Stores how many items player has collected - 1 because 0 is = dead
    public int PowerCount => powerCount; // Public getter for other scripts to read the current power count if needed
    private Coroutine hidePowerUICoroutine;
    private RectTransform powerBoxRect;
    private bool isPowerUIVisible = false;      // Tracks if the panel has already slid down
    private Vector2 hiddenPos; // Store Position so it stays consistent across coroutine



    void Start()
    {
        MaxHealth = GameManager.Instance.MaxHealth; // Initialize MaxHealth from GameManager
        Health = GameManager.Instance.CurrentHealth; // Initialize Health from GameManager

        healthBar.SetMaxHealth(MaxHealth); // Set the max health on the health bar UI
        healthBar.SetHealth(Health); // Set the current health on the health bar UI
        _HpAnimatorScript.TestAnimation(Health); // Initialize the health animation based on the current health


        powerBoxRect = powerBoxUI.GetComponent<RectTransform>(); // Get RectTransform from powerBoxUI for animation
        hiddenPos = powerBoxRect.anchoredPosition + new Vector2(0f, SlideAmount); // Hidden = visiblePos + SlideAmount up
        UpdatePowerUI(); // Initialize UI text
        powerBoxUI.SetActive(false); // powerEnergy Hide UI on start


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
        Time.timeScale = 1f; // Unfreeze — RespawnManager handles the actual respawn
    }

    public void DieFreeze() // when we do die mechanic for player, we add it maybe here? - jyri/oliver
    {
        Debug.Log("DIe");

    }

    public bool TrySpendPower(int amount)
    {
        if (powerCount >= amount)
        {
            powerCount -= amount; // Deduct the cost from the current power count
            UpdatePowerUI(); // Update the UI to reflect the new power count
            ShowPowerUI(); // Show the UI to indicate the change
            return true; // Indicate that the power was successfully spent
        }
        else
        {
            Debug.Log("Not enough power to spend!"); // Optional: feedback if player tries to spend more power than they have
            return false; // Indicate that the power could not be spent
        }
    }

    public bool CanAffordPower(int amount)
    {
        return powerCount >= amount; // Returns true if the player has enough power to afford the cost
    }

    // CALLED when player collects item
    public void AddPower(int amount)
    {
        powerCount += amount; // Increase count
        UpdatePowerUI(); // Update UI text
        ShowPowerUI();
    }

    // Updates UI text
    private void UpdatePowerUI()
    {
        powerText.text = powerCount.ToString();
    }

    // Shows the powerBoxUI and starts/resets the hide timer
    private void ShowPowerUI()
    {
        powerBoxUI.SetActive(true);

        // Stop previous coroutine if still running
        // This resets the timer and prevents multiple coroutines running at once
        if (hidePowerUICoroutine != null)
        {
            StopCoroutine(hidePowerUICoroutine);
        }
        hidePowerUICoroutine = StartCoroutine(ShowAndHidePowerUI());
    }

    // Coroutine that handles slide in, wait and slide out
    private IEnumerator ShowAndHidePowerUI()
    {

        Vector2 visiblePos = hiddenPos + powerBoxRect.anchoredPosition; // Visible = where the panel sits in the Inspector

        // 1. Slide IN — move panel 5f down, only if not already visible
        // If power+1 is called while panel is visible, slide in is skipped entirely
        if (!isPowerUIVisible)
        {
            isPowerUIVisible = true;
            yield return StartCoroutine(SlidePanel(visiblePos, hiddenPos, slideInDuration));
        }

        // 2. Wait — if another power+1 arrives during this wait,
        // the coroutine resets in ShowPowerUI() and the timer restarts from zero
        yield return new WaitForSeconds(powerUIVisibleTime);

        // 3. Slide OUT — move panel back 5f up to starting position
        isPowerUIVisible = false;
        yield return StartCoroutine(SlidePanel(hiddenPos, visiblePos, slideOutDuration));

        // 4. Hide panel completely
        powerBoxUI.SetActive(false);
        hidePowerUICoroutine = null; // Clear coroutine reference
    }

    // Smoothly moves the panel from one position to another over a given duration
    private IEnumerator SlidePanel(Vector2 from, Vector2 to, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            powerBoxRect.anchoredPosition = Vector2.Lerp(from, to, t); // Interpolate position
            yield return null; // Wait for next frame
        }

        // Ensure we land exactly on the target position
        powerBoxRect.anchoredPosition = to;
    }
}