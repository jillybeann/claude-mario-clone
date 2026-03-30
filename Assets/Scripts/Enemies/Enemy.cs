using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float stompBounce = 10f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;

    private Rigidbody2D rb;
    private float direction = -1f;
    private bool isDead;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (isDead) return;

        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);

        // Reverse direction at walls or ledge edges
        if (HitsWall() || AtLedge())
            direction *= -1f;
    }

    private bool HitsWall()
    {
        Vector2 origin = new Vector2(
            direction > 0 ? GetComponent<Collider2D>().bounds.max.x : GetComponent<Collider2D>().bounds.min.x,
            GetComponent<Collider2D>().bounds.center.y);
        return Physics2D.Raycast(origin, Vector2.right * direction, 0.1f, wallLayer);
    }

    private bool AtLedge()
    {
        Vector2 origin = new Vector2(
            direction > 0 ? GetComponent<Collider2D>().bounds.max.x : GetComponent<Collider2D>().bounds.min.x,
            GetComponent<Collider2D>().bounds.min.y);
        return !Physics2D.Raycast(origin, Vector2.down, 0.5f, groundLayer);
    }

    // Called when the player stomps this enemy
    public void GetStomped(Rigidbody2D playerRb)
    {
        if (isDead) return;
        isDead = true;

        playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, stompBounce);
        GameManager.Instance.AddScore(100);

        GetComponent<Collider2D>().enabled = false;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;

        Destroy(gameObject, 0.2f);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (isDead) return;

        PlayerController player = other.gameObject.GetComponent<PlayerController>();
        if (player == null) return;

        // Check if player is falling onto the enemy (stomp)
        bool isStomp = other.relativeVelocity.y > 1f;
        if (isStomp)
            GetStomped(other.gameObject.GetComponent<Rigidbody2D>());
        else
            player.Die();
    }
}
