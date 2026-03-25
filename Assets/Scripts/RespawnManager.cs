using UnityEngine;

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

    // ─────────────────────────────────────────────────────────
    // Unity Lifecycle
    // ─────────────────────────────────────────────────────────

    private void Awake()
    {
        Instance = this;
    }
}
