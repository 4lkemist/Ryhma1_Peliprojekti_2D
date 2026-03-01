using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
   public Rigidbody2D rb;
   public PlayerInput playerInput;

   [Header("Player Movement")]
   public float speed;
   public float jumpForce;
   public float jumpCutMultiplier;
   public float normalGravity;
   public float fallGravity;
   public float jumpGravity;


   public int FacingDirection = 1;
   
   //Inputs
   private Vector2 moveInput;
   private bool jumpPressed;
   private bool jumpReleased;




[Header("Player Ground Check")]
   public Transform groundCheck;
   public float groundCheckRadius;
   public LayerMask groundLayer;
   public bool isGrounded;



    private void Start()
    {
        rb.gravityScale = normalGravity;

    }

    void Update()
    {
        
        Flip();
    }


    void FixedUpdate()
    {
        
        CheckGrounded();
        HandleMovement();
        HandleJump();
        ApplyVariableGravity();
    
    }

    private void HandleMovement() //handles horizontal movement of the player
    {
        float targetSpeed = moveInput.x * speed;
        rb.linearVelocity = new Vector2( targetSpeed, rb.linearVelocity.y);
    }

    private void HandleJump()
    {
        if(jumpPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpPressed = false;
            jumpReleased = false;
        }
        if(jumpReleased)
        {
            if(rb.linearVelocity.y > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
            }
            jumpReleased = false;
        }
    }


    void ApplyVariableGravity() //applies different gravity scales based on whether the player is rising, falling, or grounded
    {
        if (rb.linearVelocity.y < -0.1f) //falling
        {
            rb.gravityScale = fallGravity;
        }
        else if (rb.linearVelocity.y > 0.1f)//rising
        {
            rb.gravityScale = jumpGravity;
        }
        else
        {
            rb.gravityScale = normalGravity;
        }
    }

    void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }


    void Flip()
    {
        if (moveInput.x > 0.1f)
        {
            FacingDirection = 1;
        }
        else if (moveInput.x < -0.1f)
        {
            FacingDirection = -1;
        }

        transform.localScale = new Vector3(FacingDirection, 1, 1);  

         
    }








public void OnMove (InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump (InputValue value)
    {
        if(value.isPressed)
        {
            jumpPressed = true;
            jumpReleased = false;
        }
        else //button released, cut jump short
        {
            jumpReleased = true;
            
            
        }
        
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }



}
