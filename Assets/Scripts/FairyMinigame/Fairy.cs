using Unity.Cinemachine;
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
    private bool isFacingLeft = true;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);

        Flip(); // goes to private void Flip() section where the direction player is facing happens
                // along with flipping the sprite depending on which way the player is moving
    }
    // below is the InputAction movement for moving left and right
    public void Move(InputAction.CallbackContext context)
    {
        horizontal = context.ReadValue<Vector2>().x;
    }

    private void Flip()
    {
        if(isFacingLeft && horizontal > 0f || !isFacingLeft && horizontal < 0f)
        {
            isFacingLeft = !isFacingLeft;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }
}
