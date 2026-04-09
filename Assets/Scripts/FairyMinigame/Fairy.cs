using UnityEngine;
using UnityEngine.InputSystem;

public class Fairy : MonoBehaviour
{
    [Header("Fairy components")]
    [SerializeField] Rigidbody2D rb;
    //public PlayerInput playerInput;

    [Header("Fairy speed")]
    [SerializeField] float speed;

    private float horizontal;


    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontal = context.ReadValue<Vector2>().x;
    }
}
