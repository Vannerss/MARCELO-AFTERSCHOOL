using UnityEngine;

// Requires a Rigidbody2D on the same GameObject.
// Animator is optional — attach one to enable animation support.
//
// SETUP:
//   1. Create an empty child GameObject named "GroundCheck"
//   2. Position it at the bottom of the sprite (feet level)
//   3. Assign it to the groundCheck field in the Inspector
//   4. Set groundLayer to whichever layer your ground uses
[RequireComponent(typeof(Rigidbody2D))]
public class SidescrollingMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator animator; // null-safe, won't crash if missing
    private float moveInput;
    private bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        // Small circle at feet to detect ground contact
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            Jump();
        }

        HandleFlip();
        UpdateAnimations();
    }

    void FixedUpdate()
    {
        // Preserve vertical velocity (gravity) while overriding horizontal
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        // Unity < 6: use rb.velocity instead of rb.linearVelocity
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        // Unity < 6: use rb.velocity instead of rb.linearVelocity
    }

    // Flip sprite by scaling X instead of rotating — keeps children aligned
    void HandleFlip()
    {
        if (moveInput > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }

    // --- Animation Hook ---
    // Animator parameters to set up (all optional):
    //   Float  "Speed"           — 0 idle, 1 running
    //   Bool   "IsGrounded"      — true while on the ground
    //   Float  "VerticalVelocity"— positive = rising, negative = falling
    void UpdateAnimations()
    {
        if (animator == null) return;

        animator.SetFloat("Speed", Mathf.Abs(moveInput));
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetFloat("VerticalVelocity", rb.linearVelocity.y);
        // Unity < 6: use rb.velocity.y instead of rb.linearVelocity.y
    }

    // Visualize the ground check in Scene view (editor only)
    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
