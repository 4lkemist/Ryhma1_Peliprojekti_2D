using UnityEngine;

// ============================================================
// RespawnPoint.cs — Checkpoint trigger that updates the active respawn position
//
// WHAT THIS SCRIPT DOES:
//   This is a passive trigger — it only registers a position with RespawnManager
//   when the player walks through it. It does NOT move the player itself.
//   The actual teleport happens later in RespawnManager when OnPlayerDied fires.
//
// HOW TO SET UP (one per checkpoint in the scene):
//  1. Create a GameObject where you want the checkpoint to be.
//     Name it something like "RespawnPoint_Bridge" so it's easy to find.
//  2. Attach this script — [RequireComponent] ensures a Collider2D is added automatically.
//  3. On the Collider2D, tick "Is Trigger" — this makes it a zone instead of a wall.
//     Without this, the player will be blocked by it instead of walking through it.
//  4. Resize the Collider2D to cover the area you want (wide = easier to hit).
//  5. In the Inspector, choose a Coordination Source (see enum comments below).
//  6. Make sure the player GameObject has the "Player" tag (Edit → Tags & Layers).
//     Without the correct tag, this trigger will silently ignore the player.
//  7. A RespawnManager GameObject must exist in the scene (see RespawnManager.cs).
//
// WHICH COORDINATION SOURCE SHOULD I USE?
//   TransformPosition — 99% of the time this is what you want.
//     Just move this GameObject to exactly where you want the player to land after death.
//     The respawn position = this object's position in the scene.
//
//   ColliderPosition — use this when the collider is large (e.g. spans a whole room)
//     and the pivot point is at the edge rather than centre.
//     The respawn position = the geometric centre of the Collider2D bounding box.
//
//   Vector3Variable — use this when the trigger zone and the respawn spot are different places.
//     Example: a door trigger at X=10 that should spawn the player inside the room at X=12.
//     Type the exact world-space X/Y/Z into _respawnCoordinates in the Inspector.
//
// DEBUGGING:
//   Check the Console while playing. This script logs every trigger event:
//   • "[RespawnPoint] 'Name' activated → position (x, y, z)" — checkpoint registered correctly.
//   • "[RespawnPoint] 'Name' trigger hit by 'X' — skipped (not tagged Player)" — wrong tag.
//   If you see nothing at all, the Collider2D is either not a trigger or the layer
//   collision matrix (Project Settings → Physics 2D) is blocking the interaction.
// ============================================================

// Ensures this GameObject always has a Collider2D — Unity adds one automatically
// if none exists, so you never get a missing-component NullReferenceException.
[RequireComponent(typeof(Collider2D))]
public class RespawnPoint : MonoBehaviour
{
    // ── Coordinate Source ────────────────────────────────────
    // Determines which world-space position gets sent to RespawnManager
    // when the player steps into this trigger. Set per-checkpoint in Inspector.
    private enum CordinationSource
    {
        TransformPosition, // Respawn at this GameObject's pivot point (transform.position).
                           // Easiest to use — just place the object where you want the player.

        ColliderPosition,  // Respawn at the geometric centre of the Collider2D bounding box.
                           // Useful when the trigger is a wide zone and the pivot is off-centre.

        Vector3Variable    // Respawn at a manually entered world-space coordinate.
                           // Use when the trigger location ≠ the desired spawn location.
    }

    // Which source to use for this checkpoint — pick in the Inspector dropdown.
    [SerializeField] private CordinationSource _coordinationSource;

    // Only read when _coordinationSource == Vector3Variable.
    // Type the exact world-space X/Y/Z position where the player should appear after death.
    // Ignored for the other two modes.
    [SerializeField] private Vector3 _respawnCoordinates;


    // Set to true once this checkpoint has charged the player.
    // Re-walking through it after that is free and just refreshes the respawn position.
    private bool _alreadyPaid = false; 

    [Tooltip("Tick this on the very first checkpoint if you want it to be free (no power cost). Only the first checkpoint can be free")]
    [SerializeField] private bool _isFreeStartCheckpoint = false;

    // ─────────────────────────────────────────────────────────
    // Trigger Detection
    // ─────────────────────────────────────────────────────────

    // Unity calls this automatically the moment any collider enters this trigger zone.
    // We filter for the Player tag so enemies or projectiles passing through don't
    // accidentally overwrite the active checkpoint.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            
            Debug.Log($"[RespawnPoint] '{name}' trigger hit by '{other.name}' — skipped (not tagged Player)");
            return;
        }
        if(!_alreadyPaid && !_isFreeStartCheckpoint)
        {
            if (!RespawnManager.Instance.TryPayForCheckpoint())
            {
                Debug.Log($"[RespawnPoint] '{name}' checkpoint requires power but player can't pay! Checkpoint not registered.");
                return; // Player can't pay for this checkpoint yet, so don't register it.
            }
            else
            {
                _alreadyPaid = true; // Mark this checkpoint as paid for, so future hits are free
                Debug.Log($"[RespawnPoint] '{name}' checkpoint paid for and activated!");
            }
        }

        // Player entered — decide which position to register based on the chosen source,
        // then hand it off to RespawnManager. From this point on, if the player dies,
        // RespawnManager will teleport them back to this position.
        switch (_coordinationSource)
        {
            default:
            case CordinationSource.TransformPosition:
                // Use wherever this GameObject sits in the scene.
                // To change the respawn spot, just move this object in the editor.
                Debug.Log($"[RespawnPoint] '{name}' activated → position {transform.position}");
                RespawnManager.Instance.SetRespawnPoint(transform.position);
                break;

            case CordinationSource.ColliderPosition:
                // bounds.center gives the world-space centre of the collider's AABB,
                // which is more reliable than transform.position when the pivot is off-centre.
                var center = GetComponent<Collider2D>().bounds.center;
                Debug.Log($"[RespawnPoint] '{name}' activated → collider center {center}");
                RespawnManager.Instance.SetRespawnPoint(center);
                break;

            case CordinationSource.Vector3Variable:
                // Use the manually set coordinates — handy when the trigger zone
                // is physically separate from where the player should land.
                Debug.Log($"[RespawnPoint] '{name}' activated → Vector3Variable {_respawnCoordinates}");
                RespawnManager.Instance.SetRespawnPoint(_respawnCoordinates);
                break;
        }
    }
}
