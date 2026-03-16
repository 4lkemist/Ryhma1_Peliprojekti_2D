using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Components")]
   public Rigidbody2D rb;
   public PlayerInput playerInput;
   public Animator anim;

   [Header("Player Movement")]
   public float speed;
   public float jumpForce;
   public float jumpCutMultiplier;
   public float normalGravity;
   public float fallGravity;
   public float jumpGravity;
   

   [Header("Attack")]
   public Transform attackPoint; //position from which the attack will originate
   public float attackRange = 0.5f; //radius of the attack hitbox
   public int attackDamage = 1; //damage dealt by the attack
   public float attackCooldown = 0.5f; //time between attacks
   public LayerMask enemyLayers; //layers that can be hit by the attack
   private float attackTimer; //timer to track attack cooldown


   [Header("Interact")]
   public Transform interactPoint; //position from which interact detection originates
   public float interactRange = 2f; //range within which the player can interact with objects
   public LayerMask interactableLayers; //layers that can be interacted with


   public int FacingDirection = 1;
   private bool attackPressed;
   private bool interactPressed;
   
   //Inputs
   private Vector2 moveInput;
   private bool jumpPressed;
   private bool jumpReleased;



   [Header("Dash")]
   public float dashSpeed = 20f;
   public float dashDuration = 0.2f;
   public float dashCooldown = 1f;
   public TrailRenderer trail;

   private bool dashPressed;
    private bool isDashing;
    private bool canDash = true;
    private float dashTimer;
    private float cooldownTimer;




[Header("Player Ground Check")]
   public Transform groundCheck;
   public float groundCheckRadius;
   public LayerMask groundLayer;
   public bool isGrounded;



    private void Start()
    {
        rb.gravityScale = normalGravity;
        anim = GetComponentInChildren<Animator>();

    }

    void Update()
    {
        
        Flip();
        HandleInteract();
    }


    void FixedUpdate()
    {
        
        CheckGrounded();
        HandleJump();
        TryDash();
        HandleAttack();
        if (!isDashing) HandleMovement();
        ApplyVariableGravity();
    
    }

    private void HandleMovement() //handles horizontal movement of the player
    {
        float targetSpeed = moveInput.x * speed;
        rb.linearVelocity = new Vector2( targetSpeed, rb.linearVelocity.y);
        anim.SetBool("IsRunning", moveInput.x != 0);
    }

    private void HandleAttack() //handles player attacks, including cooldown and hit detection
    {
        if (attackTimer > 0f)
        {
            attackTimer -= Time.fixedDeltaTime;
        }

        if (attackPressed && attackTimer <= 0f)
        {
            // Perform attack logic here
           Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);
            foreach (Collider2D enemy in hitEnemies)
            {
                enemy.GetComponent<IDamageable>()?.TakeDamage(attackDamage);
            }

            attackTimer = attackCooldown; //reset cooldown timer
            // TODO: add attack animation
            anim.SetTrigger("Attack");
             
        }

        attackPressed = false;
    }

    private void HandleJump() // handles jumping and variable jump height based on how long the jump button is held
    {
        if (isDashing) return; //can't jump while dashing

        if(jumpPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            anim.SetTrigger("IsJumping");
            jumpPressed = false;
            jumpReleased = false;
        }
        if(jumpReleased && !isGrounded)
        {
            if(rb.linearVelocity.y > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
            }
            jumpReleased = false;
            
        }

        jumpPressed = false; 

        

    }


    private void HandleInteract()
    {
        if (interactPressed)
        {
            Debug.Log("Interact pressed!"); // DEBUG: remove later

            Vector2 origin = interactPoint != null ? interactPoint.position : transform.position;
            Collider2D interactable = Physics2D.OverlapCircle(origin, interactRange, interactableLayers);

            if (interactable != null)
            {
                Debug.Log("Found interactable: " + interactable.name); // DEBUG: remove later
                interactable.GetComponent<IInteractable>()?.Interact();
            }
            else
            {
                Debug.Log("No interactable in range"); // DEBUG: remove later
            }
        }

        interactPressed = false;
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

        anim.SetBool("IsFalling", rb.linearVelocity.y < -0.1f);
    }

    void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        anim.SetBool("IsGrounded", isGrounded);
    }

    private void TryDash()
    {
        // Dash input and cooldown logic
        if (!canDash)
        {
            cooldownTimer -= Time.fixedDeltaTime;
            if (cooldownTimer <= 0f) canDash = true;
        
        }

        //start dash
        if (dashPressed && canDash && !isDashing)
        {
            isDashing = true;
            canDash = false;
            dashTimer = dashDuration;
            rb.gravityScale = 0f; //disable gravity during dash
            rb.linearVelocity = new Vector2(FacingDirection * dashSpeed, 0f);
            if (trail != null) trail.emitting = true; //enable dash trail
           
        }
        dashPressed = false;

        //continue or end dash
        if (isDashing)
        {
                dashTimer -= Time.fixedDeltaTime;
            rb.linearVelocity = new Vector2(FacingDirection * dashSpeed, 0f); //maintain dash speed

            if (dashTimer <= 0f)
            {
                isDashing = false;
                cooldownTimer = dashCooldown;
                rb.gravityScale = normalGravity; //restore gravity after dash
                if (trail != null) { trail.emitting = false; trail.Clear(); } //disable dash trail
            }
        }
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

    public void OnDash (InputValue value) //handles dash input, sets dashPressed to true when the dash button is pressed
    {
        if (value.isPressed) dashPressed = true;
        
    }

    public void OnAttack (InputValue value) //handles attack input, sets attackPressed to true when the attack button is pressed
    {
        if (value.isPressed) attackPressed = true;
    }

    public void OnInteract (InputValue value) //handles interact input, sets interactPressed to true when the interact button is pressed
    {
        if (value.isPressed) interactPressed = true;
    }

    public void OnPause (InputValue value) // handles pause input, toggles between pausing and resuming the game when the pause button is pressed
    {
        if (!value.isPressed) return;
        if (GameManager.Instance.CurrentState == GameManager.Gamestate.Paused)
            GameManager.Instance.ResumeGame();
        else
            GameManager.Instance.PauseGame();
    }

    public void ResetState()
    {
        // Stop all movement
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = normalGravity;

        // Reset dash
        isDashing = false;
        canDash = true;
        dashTimer = 0f;
        cooldownTimer = 0f;
        if (trail != null) { trail.emitting = false; trail.Clear(); }

        // Reset input flags
        moveInput = Vector2.zero;
        jumpPressed = false;
        jumpReleased = false;
        attackPressed = false;
        dashPressed = false;
        interactPressed = false;
        attackTimer = 0f;

        // Reset animator to idle
        anim.SetBool("IsRunning", false);
        anim.SetBool("IsFalling", false);
        anim.SetBool("IsGrounded", true);
        anim.Play("idle_1"); // Play the idle animation from the beginning
    }




    private void OnDrawGizmosSelected()  //visualize ground check, attack range, and interact range in the editor
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);

        //attack range gizmo
        if (attackPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }

        // interact range gizmo
        Gizmos.color = Color.green;
        Vector3 interactOrigin = interactPoint != null ? interactPoint.position : transform.position;
        Gizmos.DrawWireSphere(interactOrigin, interactRange);
    }



}
