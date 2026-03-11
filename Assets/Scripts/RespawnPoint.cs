using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class RespawnPoint : MonoBehaviour
{
    private enum CordinationSource
    {
        TransformPosition, // This option uses the position of the GameObject's transform as the respawn point. This is the most straightforward option and is suitable for most cases where the respawn point is simply a specific location in the scene.
        ColliderPosition, // This option uses the position of the Collider2D component attached to the same GameObject as the respawn point. This is useful if you want the respawn point to be based on a specific area defined by the collider, rather than the exact position of the GameObject's transform.
        Vector3Variable // This option allows you to specify a custom Vector3 position, which can be set in the inspector or through code.
    }

    [SerializeField] private CordinationSource _coordinationSource;
    [SerializeField] private Vector3 _respawnCoordinates; // Used only if CordinationSource is set to Vector3Variable



    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        return;

        switch (_coordinationSource)
        {
            default:
            case CordinationSource.TransformPosition:
                RespawnManager.Instance.SetRespawnPoint(transform.position);
                break;
            case CordinationSource.ColliderPosition:
                RespawnManager.Instance.SetRespawnPoint(GetComponent<Collider2D>().bounds.center);
                break;
            case CordinationSource.Vector3Variable:
                RespawnManager.Instance.SetRespawnPoint(_respawnCoordinates);
                break;
        }
    }
    
}
