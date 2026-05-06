using UnityEngine;
using UnityEngine.SceneManagement;

// ============================================================
// RespawnManager.cs — Stores the active checkpoint and teleports objects to it
//
// HOW TO SET UP:
//  1. Create an empty GameObject in every scene, name it "RespawnManager".
//  2. Attach this script to it.
//  3. That's it — RespawnPoint triggers will call SetRespawnPoint() automatically.
//
// HOW TO TRIGGER A RESPAWN:
//   The most common pattern is to subscribe to GameManager.OnPlayerDied and
//   call RespawnManager.Instance.Respawn() from there. Example:
//
//     // In your death/respawn handler script:
//     void OnEnable()
//     {
//         GameManager.Instance.OnPlayerDied += HandleDeath;
//     }
//     void OnDisable()
//     {
//         GameManager.Instance.OnPlayerDied -= HandleDeath;
//     }
//     void HandleDeath()
//     {
//         RespawnManager.Instance.Respawn(player.transform);
//         GameManager.Instance.CurrentHealth = GameManager.Instance.MaxHealth; // optional: refill health
//     }
//
// OTHER USEFUL CALLS:
//   RespawnManager.Instance.SetRespawnPoint(somePosition); // Override checkpoint manually
//   RespawnManager.Instance.GetRespawnPoint();             // Read the current checkpoint position
//
// NOTE: _respawnPoint defaults to Vector3.zero (world origin) until the player
//       walks through the first RespawnPoint trigger. Place a RespawnPoint at or
//       near the level start so the default is never used unintentionally.
// ============================================================
public class RespawnManager : MonoBehaviour
{
    

    // ── Singleton ────────────────────────────────────────────
    // Access from anywhere via RespawnManager.Instance.
    // Only one RespawnManager should exist per scene.
    public static RespawnManager Instance { get; private set; }

    // Stores the world-space position the player will be moved to on respawn.
    // Updated automatically by RespawnPoint triggers as the player passes through them.
    // Defaults to (0, 0, 0) — make sure a RespawnPoint near the level start sets this early.
    private Vector3 _respawnPoint = Vector3.zero;

    // Cached player transform — grabbed from GameManager.Player in Start().
    private Transform _playerTransform;

    private GameManagerUI _gameManagerUI;

    [Header("Checkpoint Cost")]
    [SerializeField] private int _baseCost = 25; // 1st checkpoint costs 25, 2nd costs 50, etc.
    [SerializeField] private int _costIncrement = 25; // Each subsequent checkpoint costs this much more than the previous

     private int _checkpointsPaid = 0; // Tracks how many checkpoints the player has paid for so far


    // ─────────────────────────────────────────────────────────
    // Checkpoint API
    // ─────────────────────────────────────────────────────────

    // Called by RespawnPoint.OnTriggerEnter2D() whenever the player hits a checkpoint.
    // You can also call this manually to force a specific respawn location:
    //   RespawnManager.Instance.SetRespawnPoint(new Vector3(5f, 2f, 0f));
    public void SetRespawnPoint(Vector3 newRespawnPoint) => _respawnPoint = newRespawnPoint;

    // Returns the currently active respawn position.
    // Use this if you need to read the position without triggering a respawn
    // (e.g. to draw a UI indicator, or to offset it before passing to Respawn()).
    public Vector3 GetRespawnPoint() => _respawnPoint;

    // Teleports the given Transform to the active respawn position with zero rotation.
    // Pass the player's transform (or any object you want to reposition):
    //   RespawnManager.Instance.Respawn(player.transform);
    // NOTE: call Player.ResetState() after this to clear velocity and input flags.
    public void Respawn(Transform respawnable) =>
        respawnable.SetPositionAndRotation(_respawnPoint, Quaternion.identity);

    public int GetCurrentCheckpointCost() => _baseCost + _costIncrement * _checkpointsPaid; // Calculate cost based on how many checkpoints have been paid for

    public bool TryPayForCheckpoint()
    {
        if (_gameManagerUI == null)
        {
            Debug.LogError("[RespawnManager] GameManagerUI reference is missing! Cannot check power count.");
            return false;
        }

        int cost = GetCurrentCheckpointCost();
        if (_gameManagerUI.TrySpendPower(cost))
        {
            _checkpointsPaid++; // Increment the count of checkpoints paid for
            Debug.Log($"[RespawnManager] Checkpoint paid for! Total checkpoints paid: {_checkpointsPaid}. Next checkpoint cost: {GetCurrentCheckpointCost()}");
            return true;
        }
        
        return false;
       
    }
    // ─────────────────────────────────────────────────────────
    // Unity Lifecycle
    // ─────────────────────────────────────────────────────────

    private void Awake()
    {
        // If a persisted instance already exists, destroy this duplicate (created by scene reload)
        // but keep the checkpoint position stored in the original.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        //DontDestroyOnLoad(gameObject); // Survive scene reloads so _respawnPoint is kept

        // Re-wire after every scene load (player is a fresh object each reload)
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Called by Unity after each scene finishes loading.
    // Re-caches the new player instance and re-subscribes to the new GameManager.
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Wait one frame so all Awake() calls in the new scene have run
        StartCoroutine(RewireAfterLoad());
    }

    private System.Collections.IEnumerator RewireAfterLoad()
    {
        yield return null; // Wait for GameManager.Awake() in the new scene
        _playerTransform = GameManager.Instance.Player.transform;
        _gameManagerUI = FindFirstObjectByType<GameManagerUI>(); // re-find each scene
        GameManager.Instance.OnPlayerDied += HandlePlayerDied;

    }

    // ─────────────────────────────────────────────────────────
    // Death Handler
    // ─────────────────────────────────────────────────────────

    // Called automatically when GameManager fires OnPlayerDied (health reached 0).
    // Teleports the player to the last checkpoint, clears physics state, and
    // restores full health so gameplay can continue immediately.
    private void HandlePlayerDied()
    {
        Debug.Log($"[RespawnManager] HandlePlayerDied — respawning to {_respawnPoint}");
        Respawn(_playerTransform);                                            // Move Transform to checkpoint
        // Also sync the Rigidbody2D position — otherwise physics overrides the Transform next FixedUpdate
        GameManager.Instance.Player.rb.position = _respawnPoint;
        GameManager.Instance.Player.ResetState();                            // Clear velocity / input flags
        GameManager.Instance.Heal(GameManager.Instance.MaxHealth);           // Restore full health
        GameManager.Instance.StartInvincibility();                           // Brief iframes so nearby enemies can't instakill
        GameManager.Instance.CurrentState = GameManager.Gamestate.Playing;   // Resume normal gameplay
    }
}
