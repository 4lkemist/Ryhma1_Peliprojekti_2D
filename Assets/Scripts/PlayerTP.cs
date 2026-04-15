using UnityEngine;

public class PlayerTP : MonoBehaviour, IInteractable
{
    [Tooltip("The other teleporter this one links to.")]
    public Transform destination;

    public void Interact()
    {
        Debug.Log("[TP] Interact called on " + gameObject.name);

        if (destination == null)
        {
            Debug.LogWarning("[TP] destination is NULL!");
            return;
        }

        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("[TP] No GameObject with tag 'Player' found!");
            return;
        }

        Debug.Log("[TP] Player found. Moving from " + player.transform.position + " to " + destination.position);

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.MovePosition(destination.position);
            Debug.Log("[TP] Teleported via Rigidbody2D. New rb.position: " + rb.position);
        }
        else
        {
            player.transform.position = destination.position;
            Debug.Log("[TP] Teleported via transform (no Rigidbody2D).");
        }
    }
}
