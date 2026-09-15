using UnityEngine;

// Add alongside SidescrollingMovement.
[RequireComponent(typeof(Rigidbody2D))]
public class Dash : MonoBehaviour
{
    [Header("Dash")]
    public float dashSpeed = 20f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 1f;
    public KeyCode dashKey = KeyCode.LeftShift;

    [Header("Options")]
    public bool ignoreGravityWhileDashing = true;

    private Rigidbody2D rb;
    private Animator animator;
    private SidescrollingMovement movement;

    private bool isDashing;
    private float dashEndTime;
    private float nextDashTime;
    private float dashDirection;
    private float originalGravity;

    public bool IsDashing => isDashing;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        movement = GetComponent<SidescrollingMovement>();
    }

    void Update()
    {
        if (Input.GetKeyDown(dashKey) && Time.time >= nextDashTime && !isDashing)
            StartDash();

        if (isDashing && Time.time >= dashEndTime)
            EndDash();

        if (animator != null) animator.SetBool("IsDashing", isDashing);
    }

    void FixedUpdate()
    {
        if (!isDashing) return;

        rb.linearVelocity = new Vector2(dashDirection * dashSpeed, ignoreGravityWhileDashing ? 0f : rb.linearVelocity.y);
    }

    void StartDash()
    {
        isDashing = true;
        dashEndTime = Time.time + dashDuration;
        nextDashTime = Time.time + dashCooldown;

        // Dash the way we're facing, or the way we're holding
        float input = Input.GetAxisRaw("Horizontal");
        dashDirection = input != 0 ? Mathf.Sign(input) : Mathf.Sign(transform.localScale.x);

        if (ignoreGravityWhileDashing)
        {
            originalGravity = rb.gravityScale;
            rb.gravityScale = 0f;
        }

        // Stop normal movement fighting the dash
        if (movement != null) movement.enabled = false;
    }

    void EndDash()
    {
        isDashing = false;

        if (ignoreGravityWhileDashing) rb.gravityScale = originalGravity;
        if (movement != null) movement.enabled = true;
    }
}
