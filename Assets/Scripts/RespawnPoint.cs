using UnityEngine;

// ============================================================
// RespawnPoint.cs — Checkpoint trigger that updates the active respawn position
//
// HOW TO SET UP (per checkpoint in the scene):
//  1. Create a GameObject where you want the checkpoint to be.
//  2. Attach this script to it — a Collider2D is added automatically.
//  3. On that Collider2D, tick "Is Trigger" so it doesn't block movement.
//  4. In the Inspector, choose a Coordination Source:
//       TransformPosition — respawn at this GameObject's pivot. Easiest option;
//                           just position the object where you want the player to land.
//       ColliderPosition  — respawn at the centre of the Collider2D's bounding box.
//                           Useful when the collider is large and the pivot is at an edge.
//       Vector3Variable   — respawn at an exact world-space coordinate you type in.
//                           Good when the spawn position differs from the trigger position.
//  5. Make sure the player GameObject is tagged "Player" (Edit → Tags & Layers).
//  6. A RespawnManager must exist in the scene (see RespawnManager.cs).
//
// RUNTIME BEHAVIOUR:
//   When the player walks into the trigger zone, SetRespawnPoint() is called on
//   RespawnManager.Instance and the active spawn position is updated silently.
//   Nothing else happens here — the actual teleport is triggered elsewhere
//   (e.g. when OnPlayerDied fires in GameManager).
// ============================================================
[RequireComponent(typeof(Collider2D))]
public class RespawnPoint : MonoBehaviour
{
    // ── Coordinate Source ────────────────────────────────────
    // Controls which world position is registered as the respawn location
    // when the player enters this trigger. Choose per-checkpoint in the Inspector.
    private enum CordinationSource
    {
        TransformPosition, // Use this GameObject's transform.position (default, simplest)
        ColliderPosition,  // Use the Collider2D bounding-box centre (good for large triggers)
        Vector3Variable    // Use the custom _respawnCoordinates value set in the Inspector
    }

    [SerializeField] private CordinationSource _coordinationSource;

    // Only used when _coordinationSource is set to Vector3Variable.
    // Enter the exact world-space X/Y/Z where the player should respawn.
    [SerializeField] private Vector3 _respawnCoordinates;

    // ─────────────────────────────────────────────────────────
    // Trigger Detection
    // ─────────────────────────────────────────────────────────

    // Fires when any collider enters the trigger zone.
    // Only acts on the Player tag — all other objects are ignored.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return; // Not the player — do nothing

        // Determine the respawn position based on the chosen source and
        // pass it to RespawnManager so it becomes the active checkpoint.
        switch (_coordinationSource)
        {
            default:
            case CordinationSource.TransformPosition:
                // Simplest: place this GameObject where you want the player to respawn.
                RespawnManager.Instance.SetRespawnPoint(transform.position);
                break;

            case CordinationSource.ColliderPosition:
                // Useful when the trigger collider is wide (e.g. a floor section)
                // and you want the player to respawn at its geometric centre.
                RespawnManager.Instance.SetRespawnPoint(GetComponent<Collider2D>().bounds.center);
                break;

            case CordinationSource.Vector3Variable:
                // Use this when the respawn spot must be somewhere other than
                // the trigger itself (e.g. trigger is a door, spawn is inside the room).
                RespawnManager.Instance.SetRespawnPoint(_respawnCoordinates);
                break;
        }
    }
}
