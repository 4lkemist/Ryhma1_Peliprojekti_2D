using UnityEngine;
using UnityEngine.SceneManagement;

// ============================================================
// GameManager.cs — Central game state and player health manager
//
// HOW TO SET UP:
//  1. Create an empty GameObject in every scene, name it "GameManager".
//  2. Attach this script to it.
//  3. Tag the player GameObject as "Player" (Edit → Tags & Layers).
//  4. In the Inspector assign:
//       • pausePanel  — the UI GameObject that is your pause menu
//       • MaxHealth   — starting max health value
//  5. Add scenes to File → Build Settings in the order you want
//     LoadNextLevel() to follow (build index 0 = first scene, etc.).
//
// HOW TO REFERENCE FROM OTHER SCRIPTS:
//   GameManager.Instance.TakeDamage(10f);
//   GameManager.Instance.Heal(25f);
//   GameManager.Instance.PauseGame();
//   GameManager.Instance.CompleteLevel();
//   if (GameManager.Instance.CurrentState == GameManager.Gamestate.Paused) ...
//
// HOW TO LISTEN TO EVENTS:
//   GameManager.Instance.OnHealthChanged  += (current, max) => UpdateHealthBar(current, max);
//   GameManager.Instance.OnPlayerDied     += HandlePlayerDeath;
//   GameManager.Instance.OnLevelCompleted += ShowWinScreen;
//   GameManager.Instance.OnPauseChanged   += (paused) => ShowPauseOverlay(paused);
//   (Subscribe in Awake/OnEnable, unsubscribe in OnDisable/OnDestroy)
// ============================================================
public class GameManager : MonoBehaviour
{
    // ── Singleton ────────────────────────────────────────────
    // Access from anywhere via GameManager.Instance.
    // Only one GameManager should exist per scene — if you need it to
    // persist across scenes, add DontDestroyOnLoad(gameObject) in Awake().
    public static GameManager Instance { get; private set; }

    // ── Game State ───────────────────────────────────────────
    // Tracks what the game is currently doing.
    // Check CurrentState before allowing input or logic that should be
    // blocked in certain states (e.g. attacking while paused).
    public enum Gamestate
    {
        Playing,       // Normal gameplay
        Paused,        // Game is paused (Time.timeScale = 0)
        GameOver,      // Player has died — set by OnPlayerDied listeners
        LevelComplete  // Player finished the level — set by CompleteLevel()
    }
    public Gamestate CurrentState; // Read this to know the current game state

    // ── Health ───────────────────────────────────────────────
    // MaxHealth: set in the Inspector. Defines the player's health cap.
    // CurrentHealth: runtime value — do NOT set this directly; use TakeDamage() / Heal().
    public float MaxHealth = 100f;
    public float CurrentHealth;     // Current player health (0 – MaxHealth)

    // Reference to the Player script — found automatically via tag in Awake().
    // You can read Player.FacingDirection etc. from here if needed.
    public Player Player;
    private Knockback _playerKnockback;

    // ── UI ───────────────────────────────────────────────────
    // Assign the root GameObject of your pause menu UI here.
    // It will be shown/hidden automatically by PauseGame() / ResumeGame().
    [Header("Pause Menu")]
    [SerializeField] private GameObject pausePanel;

    // ── Events ───────────────────────────────────────────────
    // Subscribe to these from UI or gameplay scripts to react to state changes
    // without creating direct dependencies on GameManager.
    //
    // OnHealthChanged (currentHP, maxHP) — fired by TakeDamage() and Heal()
    //   → Use this to update health bars or shield displays.
    //
    // OnPlayerDied — fired when health reaches 0
    //   → Use this to show a game-over screen, disable the player, play a death SFX, etc.
    //
    // OnLevelCompleted — fired by CompleteLevel()
    //   → Use this to show a win screen, unlock rewards, etc.
    //
    // OnPauseChanged (bool isPaused) — fired by PauseGame() and ResumeGame()
    //   → Use this to dim the screen, show/hide UI elements, etc.
    public event System.Action<float, float> OnHealthChanged;
    public event System.Action OnPlayerDied;
    public event System.Action OnLevelCompleted;
    public event System.Action<bool> OnPauseChanged;

    // ── Scene Navigation ─────────────────────────────────────
    // Wire these to UI buttons via Inspector (Button → OnClick → GameManager → method).
    // Scenes must be added to Build Settings in the correct order for LoadNextLevel to work.
    public void LoadNextLevel() => LoadingScreenManager.Instance.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    public void RestartLevel()  => LoadingScreenManager.Instance.LoadScene(SceneManager.GetActiveScene().buildIndex);
    // "_MainMenu" must exactly match the scene name in Build Settings.
    public void LoadMainMenu()  => LoadingScreenManager.Instance.LoadScene("_MainMenu");
    // Does nothing in the Editor — only works in a built executable.
    public void QuitGame()      => Application.Quit();

    // ─────────────────────────────────────────────────────────
    // Unity Lifecycle
    // ─────────────────────────────────────────────────────────

    private void Awake()
    {
        // Enforce the singleton — only one GameManager can exist.
        // If a second one appears (e.g. after a scene reload), this will
        // overwrite Instance. Add a duplicate-destruction guard here if you
        // plan to use DontDestroyOnLoad.
       Instance = this;

        // Automatically locate the Player by tag — no manual drag-drop needed.
        // Will throw a NullReferenceException if no GameObject is tagged "Player".
        Player = GameObject.FindWithTag("Player").GetComponent<Player>();
        _playerKnockback = Player.GetComponentInChildren<Knockback>();

        CurrentHealth = MaxHealth; // Always start at full health
    }

    private void Update()
    {
        if (_invincibilityTimer > 0f)
            _invincibilityTimer -= Time.deltaTime;
    }

    // ─────────────────────────────────────────────────────────
    // Health
    // ─────────────────────────────────────────────────────────

    // Seconds of invincibility granted after respawn — no damage is taken during this window.
    [Header("Respawn")]
    public float respawnInvincibilityDuration = 1.5f;
    private float _invincibilityTimer;

    // True while the respawn invincibility window is active.
    public bool IsInvincible => _invincibilityTimer > 0f;

    // Starts the invincibility countdown. Called by RespawnManager after teleporting the player.
    public void StartInvincibility() => _invincibilityTimer = respawnInvincibilityDuration;

    // Call this to deal damage to the player.
    // Clamps health to 0 so it never goes negative.
    // Fires OnHealthChanged every call, and OnPlayerDied when health hits 0.
    // Example: GameManager.Instance.TakeDamage(10f);
    public void TakeDamage(float amount)
    {
        if (IsInvincible) return;
        Debug.Log($"TakeDamage called. CheatInstance={CheatManager.Instance != null}, GodMode={CheatManager.Instance?.godModeActive}");
        if (CheatManager.Instance != null && CheatManager.Instance.godModeActive) return;

        CurrentHealth -= amount;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, MaxHealth);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        // Push player opposite to their facing direction
        if (_playerKnockback != null)
            _playerKnockback.Trigger(new Vector2(-Player.FacingDirection, 0f));

        if (CurrentHealth <= 0f)
            OnPlayerDied?.Invoke();
    }

    // Overload: pass the world position of the hit source for accurate push direction.
    // Example: GameManager.Instance.TakeDamage(10f, enemy.transform.position);
    public void TakeDamage(float amount, Vector2 sourcePosition)
    {
        if (IsInvincible) return;
        Debug.Log($"TakeDamage called. CheatInstance={CheatManager.Instance != null}, GodMode={CheatManager.Instance?.godModeActive}");
        if (CheatManager.Instance != null && CheatManager.Instance.godModeActive) return;
        CurrentHealth -= amount;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, MaxHealth);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        if (_playerKnockback != null)
        {
            Vector2 dir = ((Vector2)Player.transform.position - sourcePosition).normalized;
            _playerKnockback.Trigger(dir);
        }

        if (CurrentHealth <= 0f)
            OnPlayerDied?.Invoke();
    }

    // Call this to restore the player's health (pickups, checkpoints, etc.).
    // Clamps to MaxHealth so health never exceeds the cap.
    // Example: GameManager.Instance.Heal(25f);
    public void Heal(float amount)
    {
        CurrentHealth += amount;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, MaxHealth);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth); // Notify health UI
    }

    // ─────────────────────────────────────────────────────────
    // Level / Game State
    // ─────────────────────────────────────────────────────────

    // Call this when the player reaches the level exit or objective.
    // Example: GameManager.Instance.CompleteLevel();
    // Listeners on OnLevelCompleted show the win screen / trigger next-level logic.
    public void CompleteLevel()
    {
        CurrentState = Gamestate.LevelComplete;
        OnLevelCompleted?.Invoke();
    }

    // Freezes the game (timeScale = 0) and shows the pause panel.
    // Called automatically by Player.OnPause() — no need to call manually
    // unless you add other pause triggers (e.g. a UI button).
    public void PauseGame()
    {
        CurrentState = Gamestate.Paused;
        Time.timeScale = 0f;                                    // Stop all physics and animations
        if (pausePanel != null) pausePanel.SetActive(true);     // Show pause menu UI
        OnPauseChanged?.Invoke(true);                           // Notify listeners (dim BG, etc.)
    }

    // Unfreezes the game and hides the pause panel.
    // Called automatically by Player.OnPause() when already paused.
    public void ResumeGame()
    {
        CurrentState = Gamestate.Playing;
        Time.timeScale = 1f;                                    // Restore normal time
        if (pausePanel != null) pausePanel.SetActive(false);    // Hide pause menu UI
        OnPauseChanged?.Invoke(false);                          // Notify listeners
    }

    // ─────────────────────────────────────────────────────────
    // UI Button Callbacks
    // Wire these to the corresponding buttons in the Inspector:
    //   Button (Resume)    → OnClick → GameManager → OnResumeClicked
    //   Button (Main Menu) → OnClick → GameManager → OnMainMenuClicked
    // ─────────────────────────────────────────────────────────
    public void OnResumeClicked()   => ResumeGame();
    public void OnMainMenuClicked() => LoadMainMenu();
}

