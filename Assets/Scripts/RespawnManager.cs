using UnityEngine;

public class RespawnManager : MonoBehaviour
{

    public static RespawnManager Instance { get; private set; } // Singleton instance of the RespawnManager
    
    private Vector3 _respawnPoint = Vector3.zero; // The current respawn point, initialized to the origin

    public void SetRespawnPoint(Vector3 newRespawnPoint) => _respawnPoint = newRespawnPoint; // Method to update the respawn point

    public Vector3 GetRespawnPoint() => _respawnPoint; // Method to retrieve the current respawn point

    public void Respawn(Transform respawnable) => respawnable.transform.SetPositionAndRotation(_respawnPoint, Quaternion.identity); // Method to move the respawnable object to the current respawn point

    private void Awake()
    {
        Instance = this; // Set the singleton instance to this object when it awakens
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

}
