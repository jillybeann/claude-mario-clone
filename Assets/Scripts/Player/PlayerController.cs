using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpForce = 14f;
    [SerializeField] private float groundCheckDistance = 0.08f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;

    [Header("Jump Feel")]
    [SerializeField] private float fallGravityMultiplier = 3.5f;
    [SerializeField] private float lowJumpGravityMultiplier = 2.8f;
    [SerializeField] private float coyoteTime = 0.12f;
    [SerializeField] private float jumpBufferTime = 0.12f;
    [SerializeField] private float maxFallSpeed = -22f;

    private Rigidbody2D rb;
    private BoxCollider2D col;
    private bool isGrounded;
    private bool isDead;
    private float coyoteTimer;
    private float jumpBufferTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        if (isDead) return;

        CheckGrounded();

        // Tick timers
        coyoteTimer    -= Time.deltaTime;
        jumpBufferTimer -= Time.deltaTime;

        if (isGrounded) coyoteTimer = coyoteTime;
        if (Input.GetButtonDown("Jump")) jumpBufferTimer = jumpBufferTime;

        // Jump: coyote window + buffer
        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            coyoteTimer    = 0f;
            jumpBufferTimer = 0f;
        }

        // Variable height: cut velocity when button released mid-rise
        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0f)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.45f);
    }

    void FixedUpdate()
    {
        if (isDead) return;

        HandleMovement();
        ApplyGravityMultiplier();
    }

    private void CheckGrounded()
    {
        Vector2 origin = new Vector2(col.bounds.center.x, col.bounds.min.y);
        LayerMask solidLayers = groundLayer | wallLayer;
        isGrounded = Physics2D.BoxCast(origin, new Vector2(col.bounds.size.x * 0.85f, 0.05f),
            0f, Vector2.down, groundCheckDistance, solidLayers);
    }

    private void HandleMovement()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y);

        if (horizontal != 0)
            transform.localScale = new Vector3(Mathf.Sign(horizontal), 1f, 1f);
    }

    private void ApplyGravityMultiplier()
    {
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallGravityMultiplier - 1) * Time.fixedDeltaTime;
            // Cap fall speed
            if (rb.linearVelocity.y < maxFallSpeed)
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxFallSpeed);
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetButton("Jump"))
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpGravityMultiplier - 1) * Time.fixedDeltaTime;
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        rb.linearVelocity = new Vector2(0f, jumpForce * 0.8f);
        col.enabled = false;
        GameManager.Instance.OnPlayerDied();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("DeathZone"))
            Die();
    }
}
