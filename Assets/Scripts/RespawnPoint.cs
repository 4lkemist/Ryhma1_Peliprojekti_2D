using UnityEngine;

// Marks a trigger zone as a respawn point; updates RespawnManager when the player walks through it
[RequireComponent(typeof(Collider2D))]
public class RespawnPoint : MonoBehaviour
{
    // Determines which position value is sent to the RespawnManager
    private enum CordinationSource
    {
        TransformPosition, // Uses the GameObject's transform.position — simplest option, works for most cases
        ColliderPosition,  // Uses the Collider2D's bounding-box centre — useful when the collider area matters more than the pivot
        Vector3Variable    // Uses a manually specified world-space position set in the Inspector or via code
    }

    // Which source to use, configurable per-instance in the Inspector
    [SerializeField] private CordinationSource _coordinationSource;
    // Custom respawn world position — only read when _coordinationSource is Vector3Variable
    [SerializeField] private Vector3 _respawnCoordinates;

    // Called when another collider enters this trigger zone
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Ignore anything that isn't the player
        if (!other.CompareTag("Player"))
            return;

        // Update the active respawn point using the configured coordinate source
        switch (_coordinationSource)
        {
            default:
            case CordinationSource.TransformPosition:
                // Snap respawn to this GameObject's pivot position
                RespawnManager.Instance.SetRespawnPoint(transform.position);
                break;
            case CordinationSource.ColliderPosition:
                // Snap respawn to the centre of the attached collider's bounds
                RespawnManager.Instance.SetRespawnPoint(GetComponent<Collider2D>().bounds.center);
                break;
            case CordinationSource.Vector3Variable:
                // Snap respawn to the custom coordinates set in the Inspector
                RespawnManager.Instance.SetRespawnPoint(_respawnCoordinates);
                break;
        }
    }
}
