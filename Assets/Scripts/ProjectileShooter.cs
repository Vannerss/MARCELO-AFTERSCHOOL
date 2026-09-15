using UnityEngine;

// Put this on the player.
public class ProjectileShooter : MonoBehaviour
{
    public enum AimMode { MousePosition, FacingDirection }

    [Header("Aim")]
    public AimMode aimMode = AimMode.MousePosition;

    [Header("Shooting")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireRate = 0.3f;
    public KeyCode fireKey = KeyCode.Mouse0;
    public bool holdToFire = true;

    [Header("Target")]
    public string targetTag = "Enemy";

    private Animator animator;
    private float nextFireTime;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (firePoint == null) firePoint = transform;
    }

    void Update()
    {
        bool pressed = holdToFire ? Input.GetKey(fireKey) : Input.GetKeyDown(fireKey);

        if (pressed && Time.time >= nextFireTime)
            Shoot();
    }

    void Shoot()
    {
        if (projectilePrefab == null) return;

        nextFireTime = Time.time + fireRate;

        Vector2 direction = GetAimDirection();

        GameObject bullet = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        var proj = bullet.GetComponent<Projectile>();
        if (proj != null)
        {
            proj.SetTarget(targetTag);
            proj.Launch(direction);
        }

        if (animator != null) animator.SetTrigger("Shoot");
    }

    Vector2 GetAimDirection()
    {
        if (aimMode == AimMode.MousePosition)
        {
            Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouse.z = 0f;
            return (mouse - firePoint.position).normalized;
        }

        // Facing direction, based on sprite flip
        return new Vector2(Mathf.Sign(transform.localScale.x), 0f);
    }
}
