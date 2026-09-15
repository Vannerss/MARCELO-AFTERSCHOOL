using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    public Transform groundPoint;
    public LayerMask groundLayer;
    public bool IsGrounded;

    void Update()
    {
        IsGrounded = Physics2D.OverlapCircle(groundPoint.position, 0.2f, groundLayer);
    }
}
