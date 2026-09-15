using UnityEngine;

// Requires a Rigidbody2D on the same GameObject.
// Animator is optional — attach one to enable animation support.
[RequireComponent(typeof(Rigidbody2D))]
public class TopDownMovement : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Animator animator; // null-safe, won't crash if missing
    private Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Prevent physics rotation
        rb.freezeRotation = true;
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        // Normalize so diagonal movement isn't faster
        moveInput = new Vector2(x, y).normalized;

        UpdateAnimations();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
        // Unity < 6: use rb.velocity instead of rb.linearVelocity
    }

    // --- Animation Hook ---
    // Animator parameters to set up (all optional):
    //   Float  "MoveX"  — horizontal input (-1, 0, 1)
    //   Float  "MoveY"  — vertical input   (-1, 0, 1)
    //   Float  "Speed"  — 0 when idle, 1 when moving
    void UpdateAnimations()
    {
        if (animator == null) return;

        animator.SetFloat("MoveX", moveInput.x);
        animator.SetFloat("MoveY", moveInput.y);
        animator.SetFloat("Speed", moveInput.magnitude);
    }
}
