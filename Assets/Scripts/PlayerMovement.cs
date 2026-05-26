using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Animator anim;

    [SerializeField] private AudioSource jumpSound;
    [SerializeField] private AudioSource doubleJumpSound;

    [Header("Movement")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float deceleration = 25f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;

    [Header("Jump Settings")]
    [SerializeField] private int maxJumps = 2;
    private int jumps;

    [Header("Jump Feel")]
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBufferTime = 0.1f;

    private float coyoteTimeCounter;
    private float jumpBufferCounter;

    private float horizontalInput;

    private bool wasGrounded;
    private int groundLayer;

    private enum MovementState { idle, running, jumping, falling, doubleJumping }
    private MovementState state;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        groundLayer = LayerMask.GetMask("Ground");

        jumps = maxJumps;
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");

        bool grounded = IsGrounded();

        // reset hopp när du landar
        if (grounded && !wasGrounded)
        {
            jumps = maxJumps;
        }

        wasGrounded = grounded;

        // coyote time
        if (grounded)
            coyoteTimeCounter = coyoteTime;
        else
            coyoteTimeCounter -= Time.deltaTime;

        // jump buffer
        if (Input.GetKeyDown(KeyCode.Space))
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        TryJump();

        BetterJumpFeel();
        UpdateAnimationState();
    }

    void FixedUpdate()
    {
        SmoothMove();
    }

    // 🏃 SMOOTH MOVEMENT
    void SmoothMove()
    {
        float targetSpeed = horizontalInput * speed;
        float speedDiff = targetSpeed - rb.linearVelocity.x;

        float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;

        float movement = speedDiff * accelRate * Time.fixedDeltaTime;

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x + movement,
            rb.linearVelocity.y
        );
    }

    // 🦘 MAX 2 HOPP LOGIK
    void TryJump()
    {
        if (jumpBufferCounter <= 0) return;
        if (jumps <= 0) return;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        if (jumps == 2)
            jumpSound?.Play();
        else
            doubleJumpSound?.Play();

        jumps--;
        jumpBufferCounter = 0;
    }

    // 🌍 BETTER GRAVITY FEEL
    void BetterJumpFeel()
    {
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetKey(KeyCode.Space))
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }
    }

    bool IsGrounded()
    {
        return Physics2D.BoxCast(
            sprite.bounds.center,
            sprite.bounds.size,
            0f,
            Vector2.down,
            0.05f,
            groundLayer
        );
    }

    void UpdateAnimationState()
    {
        if (Mathf.Abs(rb.linearVelocity.x) > 0.2f)
        {
            state = MovementState.running;
            sprite.flipX = rb.linearVelocity.x < 0;
        }
        else
        {
            state = MovementState.idle;
        }

        if (rb.linearVelocity.y > 0.2f)
        {
            state = (jumps == 1) ? MovementState.doubleJumping : MovementState.jumping;
        }
        else if (rb.linearVelocity.y < -0.2f)
        {
            state = MovementState.falling;
        }

        anim.SetInteger("State", (int)state);
    }
}