using UnityEngine;
using UnityEngine.InputSystem;

// ============================================================
// Player.cs — Main player controller
// Handles movement, jumping, dashing, attacking, and interacting.
//
// HOW TO SET UP:
//  1. Attach this script to the Player GameObject.
//  2. Assign all Inspector fields (rb, playerInput, anim, etc.).
//  3. Create child GameObjects for attackPoint, interactPoint, and groundCheck.
//  4. Make sure the Player has a PlayerInput component with action bindings
//     named: Move, Jump, Dash, Attack, Interact, Pause.
//  5. Set up the Animator with the bool/trigger parameters listed below.
// ============================================================
public class Player : MonoBehaviour
{
    // ── Components ──────────────────────────────────────────
    // Assign these in the Inspector on the Player prefab.
    [Header("Components")]
    public Rigidbody2D rb;          // The player's Rigidbody2D — required for physics movement
    public PlayerInput playerInput; // Unity's PlayerInput component — drives the On* callbacks below
    public Animator anim;           // Animator on the child sprite object
    private SpriteRenderer sr;      // SpriteRenderer on the child sprite object — grabbed automatically in Start()
    
                                    // Required animator parameters:
                                    //   bool  "IsRunning"  — true while moving horizontally
                                    //   bool  "IsGrounded" — true while on the ground
                                    //   bool  "IsFalling"  — true while falling (velocity.y < -0.1)
                                    //   trigger "IsJumping" — fired when the player jumps
                                    //   trigger "Attack"    — fired when the player attacks

    // ── Movement ────────────────────────────────────────────
    // Tune these in the Inspector to feel right.
    [Header("Player Movement")]
    public float speed;               // Horizontal move speed (units/second). Try 5–10.
    public float jumpForce;           // Upward velocity applied on jump. Try 12–18.
    public float jumpCutMultiplier;   // Multiplied on Y velocity when jump is released early (0–1).
                                      //   Lower = snappier short hop. Try 0.4–0.6.
    public float normalGravity;       // Gravity scale when grounded or at apex. Try 3.
    public float fallGravity;         // Gravity scale while falling — higher = faster fall. Try 5–7.
    public float jumpGravity;         // Gravity scale while rising — lower = floatier apex. Try 2–3.
    private Knockback Knockback;

    // ── Attack ──────────────────────────────────────────────
    // attackPoint: place a child Transform at the fist/sword position.
    // enemyLayers: set to the layer(s) enemies are on in the Inspector.
    [Header("Attack")]
    public Transform attackPoint;       // Child Transform that marks the centre of the attack hitbox
    public float attackRange = 0.5f;    // Radius of the circular hitbox (shown as yellow gizmo)
    public int attackDamage = 1;        // Damage passed to IDamageable.TakeDamage()
    public float attackCooldown = 0f; // Seconds between allowed attacks
    public LayerMask enemyLayers;       // Which layers count as enemies — set in Inspector
    private float attackTimer;          // Counts down from attackCooldown; attack fires when <= 0
    private float comboGraceTimer;      // Short grace period after attack fires before allowing combo reset


    // ── Interact ────────────────────────────────────────────
    // interactPoint: place a child Transform in front of the player.
    // interactableLayers: set to the layer(s) interactable objects are on.
    // Objects must implement the IInteractable interface.
    [Header("Interact")]
    public Transform interactPoint;       // Origin of the interact overlap circle (child Transform)
    public float interactRange = 2f;      // Radius within which objects can be interacted with (green gizmo)
    public LayerMask interactableLayers;  // Which layers count as interactable — set in Inspector


    // ── Facing & Input Flags ─────────────────────────────────
    public int FacingDirection = 1; // 1 = right, -1 = left. Read by other scripts (e.g. projectiles).
    private bool attackPressed;     // Set true by OnAttack(), consumed and cleared in HandleAttack()
    private bool interactPressed;   // Set true by OnInteract(), consumed and cleared in HandleInteract()

    // Raw input values — set by the PlayerInput callbacks (at the bottom of this file)
    private Vector2 moveInput;  // Horizontal/vertical axis from the Move action
    private bool jumpPressed;   // True the frame Jump is pressed
    private bool jumpReleased;  // True the frame Jump is released (for jump-cut)



    // ── Dash ────────────────────────────────────────────────
    // trail: assign a TrailRenderer on the player for a visual dash effect.
    [Header("Dash")]
    public float dashSpeed = 20f;    // Speed during the dash (units/second)
    public float dashDuration = 0.2f; // How long (seconds) the dash lasts
    public float dashCooldown = 1f;  // Seconds before the player can dash again
    public TrailRenderer trail;      // Optional TrailRenderer for the dash visual (assign in Inspector)

    private bool dashPressed;    // Set true by OnDash(), consumed in TryDash()
    private bool isDashing;      // True while a dash is active — blocks movement and jump
    private bool canDash = true; // False during the cooldown period
    private float dashTimer;     // Counts down from dashDuration while dashing
    private float cooldownTimer; // Counts down from dashCooldown after a dash ends


    // ── Ground Check ────────────────────────────────────────
    // groundCheck: place a child Transform at the player's feet.
    // groundLayer: set to the layer(s) the floor is on in the Inspector.
    [Header("Player GroundCheck")]
    public Transform groundCheck;     // Child Transform positioned at the player's feet
    public float groundCheckRadius;   // Radius of the ground-check overlap circle (red gizmo). Try 0.1–0.2.
    public LayerMask groundLayer;     // Which layers count as ground — set in Inspector
    public bool isGrounded;           // Read-only at runtime; true when feet overlap the ground layer



    // ─────────────────────────────────────────────────────────
    // Unity Lifecycle
    // ─────────────────────────────────────────────────────────

    private void Start()
    {
        if (MinigameReturn.HasReturnPosition)
        {
            transform.position = MinigameReturn.ReturnPosition;
            MinigameReturn.HasReturnPosition = false; // Clear the return position after using it
        }
        
        rb.gravityScale = normalGravity;
        // Grab the Animator from the child sprite object automatically —
        // no need to manually assign it unless the hierarchy is non-standard.
        anim = GetComponentInChildren<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();
        Knockback = GetComponentInChildren<Knockback>();
    }

    // Update runs every frame — used for input-driven or visual logic
    void Update()
    {
        Flip();          // Mirror sprite based on movement direction
        HandleInteract(); // Check for interact presses (input is polled here, not in FixedUpdate)
    }

    // FixedUpdate runs at a fixed physics timestep — all physics & movement go here
    void FixedUpdate()
    {
        CheckGrounded();            // Update isGrounded each physics step
        HandleJump();               // Apply jump/jump-cut velocity
        TryDash();                  // Start, continue, or end the dash
        HandleAttack();             // Fire the attack when input + cooldown allow
        if (!isDashing && (Knockback == null || !Knockback.IsBeingKnockedBack)) HandleMovement(); // Normal horizontal movement — suppressed while dashing or knocked back
        ApplyVariableGravity();     // Adjust gravity scale based on current vertical velocity
    }

    // ─────────────────────────────────────────────────────────
    // Movement & Physics
    // ─────────────────────────────────────────────────────────

    // Sets horizontal velocity directly from input.
    // "speed" controls how fast the player moves — tune in Inspector.
    private void HandleMovement()
    {
        float targetSpeed = moveInput.x * speed;
        rb.linearVelocity = new Vector2(targetSpeed, rb.linearVelocity.y);
        anim.SetBool("IsRunning", moveInput.x != 0); // Drives walk/run animation blend
    }

    // Manages the attack cycle:
    //   • attackTimer counts down each FixedUpdate.
    //   • When the player presses attack and the timer has expired, hits are detected
    //     via an overlap circle at attackPoint, and IDamageable.TakeDamage() is called.
    //   • To add a new hittable type, just make it implement IDamageable.
    private void HandleAttack()
    {
        if (attackTimer > 0f)
            attackTimer -= Time.fixedDeltaTime;

        // Grace timer ticks after each attack press to avoid a same-frame race condition:
        // the Animator hasn't yet transitioned to the attack state when HandleAttack runs,
        // so without this, the state check below would reset ComboStep on the same frame it was set.
        if (comboGraceTimer > 0f)
            comboGraceTimer -= Time.fixedDeltaTime;

        // Reset combo as soon as the animator leaves all attack states — but only after
        // the grace period has expired so we don't undo the combo step on the same frame.
        AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);
        bool inAttack = state.IsName("Attack_1") || state.IsName("Attack_2") || state.IsName("Attack_3");
        if (!inAttack && comboGraceTimer <= 0f)
            anim.SetInteger("ComboStep", 0);

        if (attackPressed && attackTimer <= 0f)
        {
            // DEBUG: confirm we entered the attack branch and report animator state.
            Debug.Log($"[Attack] Firing attack. animAssigned={anim != null}, attackPoint={(attackPoint != null ? attackPoint.name : "NULL")}, currentState fullPathHash={state.fullPathHash}, comboBefore={anim.GetInteger("ComboStep")}");

            // Detect all enemies inside the circular hitbox and damage them.
            // To change the attack shape, swap OverlapCircleAll for OverlapBoxAll, etc.
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);
            Debug.Log($"[Attack] Overlap hit {hitEnemies.Length} colliders on layers {enemyLayers.value}"); // DEBUG
            foreach (Collider2D enemy in hitEnemies)
            {
                // Safe-call: only damages objects that implement IDamageable
                enemy.GetComponent<IDamageable>()?.TakeDamage(attackDamage);
            }

            attackTimer = attackCooldown;
            comboGraceTimer = 0.15f; // ~7 FixedUpdate frames — enough for the Animator to transition

            // Advance combo: 0 → 1 → 2 → 0 (cycles back after the third hit)
            int next = (anim.GetInteger("ComboStep") + 1) % 3;
            anim.SetInteger("ComboStep", next);
            anim.SetTrigger("Attack");
            Debug.Log($"[Attack] SetTrigger(Attack) + ComboStep={next}"); // DEBUG
        }
        else if (attackPressed)
        {
            // DEBUG: pressed but blocked by cooldown.
            Debug.Log($"[Attack] Press ignored: attackTimer={attackTimer:F2} (cooldown blocking)");
        }

        // Always clear the flag so a single press doesn't fire repeatedly
        attackPressed = false;
    }

    // Variable-height jump:
    //   • Full press  → jumpForce applied, gravity stays at jumpGravity while rising.
    //   • Early release → Y velocity multiplied by jumpCutMultiplier for a short hop.
    // NOTE: jumping is blocked while dashing.
    private void HandleJump()
    {
        if (isDashing) return; // Can't jump while dashing

        if (jumpPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            anim.SetTrigger("IsJumping");
            jumpPressed = false;
            jumpReleased = false;
        }

        // Jump-cut: if the jump button is released while still rising, reduce upward velocity
        if (jumpReleased && !isGrounded)
        {
            if (rb.linearVelocity.y > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
            }
            jumpReleased = false;
        }

        jumpPressed = false;
    }

    // Checks for an IInteractable in range and calls Interact() on it.
    // To make an object interactable: add a component that implements IInteractable
    // and assign it to the interactableLayers mask.
    private void HandleInteract()
    {
        if (interactPressed)
        {
            Debug.Log("Interact pressed!"); // DEBUG: remove later

            // Fall back to transform.position if no interactPoint is assigned
            Vector2 origin = interactPoint != null ? interactPoint.position : transform.position;
            Collider2D interactable = Physics2D.OverlapCircle(origin, interactRange, interactableLayers);

            if (interactable != null)
            {
                Debug.Log("Found interactable: " + interactable.name); // DEBUG: remove later
                // Search the same object, then parents, for an IInteractable
                IInteractable target = interactable.GetComponentInParent<IInteractable>();
                if (target != null)
                    target.Interact();
                else
                    Debug.LogWarning("Object has no IInteractable: " + interactable.name);
            }
            else
            {
                Debug.Log("No interactable in range"); // DEBUG: remove later
            }
        }

        interactPressed = false;
    }


    // ─────────────────────────────────────────────────────────
    // Gravity & Ground Detection
    // ─────────────────────────────────────────────────────────

    // Switches gravity scale based on vertical velocity to create a snappy jump arc:
    //   falling  → fallGravity  (heavier, snappier landing)
    //   rising   → jumpGravity  (lighter, floatier apex)
    //   at rest  → normalGravity
    // Tune the three gravity values in the Inspector to change feel.
    void ApplyVariableGravity()
    {
        if (isDashing) return; // Gravity is disabled during dash — TryDash manages gravityScale itself

        if (rb.linearVelocity.y < -0.1f)      // Falling
        {
            rb.gravityScale = fallGravity;
        }
        else if (rb.linearVelocity.y > 0.1f)  // Rising
        {
            rb.gravityScale = jumpGravity;
        }
        else                                   // At apex or grounded
        {
            rb.gravityScale = normalGravity;
        }

        anim.SetBool("IsFalling", rb.linearVelocity.y < -0.1f); // Drive fall animation
    }

    // Casts a small circle at groundCheck to detect the ground layer.
    // groundCheck should be a child Transform positioned at the player's feet.
    // Increase groundCheckRadius slightly if landing feels late.
    void CheckGrounded()
    {
        bool wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        anim.SetBool("IsGrounded", isGrounded); // Drive landing/airborne animations

        // DEBUG: logs only when the grounded state changes to avoid console spam
        if (isGrounded != wasGrounded)
            Debug.Log("CheckGrounded: isGrounded = " + isGrounded); // DEBUG: remove later
    }

    // ─────────────────────────────────────────────────────────
    // Dash
    // ─────────────────────────────────────────────────────────

    // Handles the full dash lifecycle in three phases:
    //   1. Cooldown — decrements cooldownTimer until canDash becomes true again.
    //   2. Start    — on dashPressed + canDash, locks velocity to dashSpeed,
    //                 disables gravity, and enables the TrailRenderer.
    //   3. Active   — maintains constant dash velocity; ends after dashDuration seconds,
    //                 restores gravity, and starts the cooldown countdown.
    // NOTE: movement and jump are suppressed while isDashing (see FixedUpdate / HandleJump).
    private void TryDash()
    {
        // Phase 1: count down the post-dash cooldown
        if (!canDash)
        {
            cooldownTimer -= Time.fixedDeltaTime;
            if (cooldownTimer <= 0f) canDash = true;
        }

        // Phase 2: start a new dash
        if (dashPressed && canDash && !isDashing)
        {
            isDashing = true;
            canDash = false;
            dashTimer = dashDuration;
            rb.gravityScale = 0f; // Disable gravity so the dash is perfectly horizontal
            rb.linearVelocity = new Vector2(FacingDirection * dashSpeed, 0f);
            if (trail != null) trail.emitting = true; // Show the dash trail effect
        }
        dashPressed = false; // Consume the flag regardless, so holding doesn't re-trigger

        // Phase 3: sustain and end the dash
        if (isDashing)
        {
            dashTimer -= Time.fixedDeltaTime;
            rb.linearVelocity = new Vector2(FacingDirection * dashSpeed, 0f); // Keep constant speed

            if (dashTimer <= 0f)
            {
                isDashing = false;
                cooldownTimer = dashCooldown;        // Begin cooldown
                rb.gravityScale = normalGravity;     // Restore gravity
                if (trail != null) { trail.emitting = false; trail.Clear(); } // Hide trail
            }
        }
    }


    // ─────────────────────────────────────────────────────────
    // Sprite Flip
    // ─────────────────────────────────────────────────────────

    // Mirrors the player horizontally by flipping localScale.x.
    // FacingDirection (1 or -1) is also read by TryDash and can be read by
    // other scripts (e.g. projectile launchers) to know which way the player faces.
    void Flip()
    {
        if (moveInput.x > 0.1f && FacingDirection != 1)
        {
            FacingDirection = 1;
            sr.flipX = false;
            FlipPoints(FacingDirection);
        }
        else if (moveInput.x < -0.1f && FacingDirection != -1)
        {
            FacingDirection = -1;
            sr.flipX = true;
            FlipPoints(FacingDirection);
        }

        // Flipping via localScale avoids needing a separate mirrored sprite set.
        // If child objects (e.g. attackPoint) are parented correctly they flip too.
        //transform.localScale = new Vector3(FacingDirection, 1, 1);
    }

    private void FlipPoints(int direction)
    {
        if (attackPoint != null)
        {
            Vector3 pos = attackPoint.localPosition;
            attackPoint.localPosition = new Vector3(Mathf.Abs(pos.x) * direction, pos.y, pos.z);
        }
        if (interactPoint != null){
            Vector3 pos = interactPoint.localPosition;
            interactPoint.localPosition = new Vector3(Mathf.Abs(pos.x) * direction, pos.y, pos.z);
        }
    }

    // ─────────────────────────────────────────────────────────
    // Input Callbacks (called automatically by PlayerInput)
    //
    // HOW THEY WORK:
    //   Unity's PlayerInput component calls these methods by naming convention
    //   when the matching action fires (e.g. action "Jump" → "OnJump").
    //   Do NOT call these manually — they are driven by the Input System.
    // ─────────────────────────────────────────────────────────

    // Stores the raw Move axis each frame; read by HandleMovement() and Flip().
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    // Separates press (start jump) from release (cut jump short via jumpCutMultiplier).
    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            jumpPressed = true;
            jumpReleased = false;
        }
        else // Button released — triggers the jump-cut in HandleJump()
        {
            jumpReleased = true;
        }
    }

    // Sets dashPressed; TryDash() reads and clears it each FixedUpdate.
    public void OnDash(InputValue value)
    {
        if (value.isPressed) dashPressed = true;
    }

    // Sets attackPressed; HandleAttack() reads and clears it each FixedUpdate.
    public void OnAttack(InputValue value)
    {
        Debug.Log($"[Attack] OnAttack callback. isPressed={value.isPressed}"); // DEBUG
        if (value.isPressed) attackPressed = true;
    }

    // Sets interactPressed; HandleInteract() reads and clears it each Update.
    public void OnInteract(InputValue value)
    {
        if (value.isPressed) interactPressed = true;
    }

    // Delegates to GameManager to toggle pause. Only fires on button-down.
    // Requires GameManager.Instance to exist in the scene.
    public void OnPause(InputValue value)
    {
        if (!value.isPressed) return;
        if (GameManager.Instance.CurrentState == GameManager.Gamestate.Paused)
            GameManager.Instance.ResumeGame();
        else
            GameManager.Instance.PauseGame();
    }

    // ─────────────────────────────────────────────────────────
    // Utility
    // ─────────────────────────────────────────────────────────

    // Resets the player to a clean idle state.
    // Call this when the player respawns, a level restarts, or any situation
    // where lingering velocity / dash state would cause problems.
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




    // ─────────────────────────────────────────────────────────
    // Editor Gizmos
    // ─────────────────────────────────────────────────────────

    // Draws debug circles in the Scene view so you can visually position
    // groundCheck, attackPoint, and interactPoint without guessing.
    //   Red    = ground check radius
    //   Yellow = attack range
    //   Green  = interact range
    // Only visible when this GameObject is selected in the Hierarchy.
    private void OnDrawGizmosSelected()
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
