using UnityEngine;
using UnityEngine.InputSystem;

public class NoNoAttackZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        PlayerInput playerInput = other.GetComponent<PlayerInput>();
        if (playerInput != null)
        {
            var attack = playerInput.actions["Attack"];
            if (attack != null)
                attack.Disable();
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        PlayerInput playerInput = other.GetComponent<PlayerInput>();
        if (playerInput != null)
        {
            var attack = playerInput.actions["Attack"];
            if (attack != null)
                attack.Enable();
        }
    }
}
