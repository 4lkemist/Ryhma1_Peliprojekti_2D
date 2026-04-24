using UnityEngine;

public class Net : MonoBehaviour
{
    public KeyManager km; // referencing the KeyManager in the scene

    private void OnTriggerEnter2D(Collider2D other)
    {
        // when player touches a key, this will happen below
        if (other.gameObject.CompareTag("Key"))
        {
            km.keyCount--; // make the key count in the UI go down by 1
            Debug.Log("Player collected a key!"); // Debug.Log message saying that player has collected a key
            Destroy(other.gameObject); // Destroy the key gameObject aka "collect it"
        }
    }
}
