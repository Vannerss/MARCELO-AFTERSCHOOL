using UnityEngine;

// Put this on enemies that should shoot at the player.
// Works with or without EnemyMovement.
public class EnemyShooter : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public string targetTag = "Player";

    [Header("Shooting")]
    public GameObject projectilePrefab;
    public GameObject secondLvlProj;
    public Transform firePoint;
    public float fireRate = 1.5f;
    public float shootingRange = 8f;

    [Header("Options")]
    public bool requireLineOfSight = false;
    public LayerMask obstacleLayer;

    private Animator animator;
    private float nextFireTime;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (firePoint == null) firePoint = transform;
    }

    void Start()
    {
        if (target == null)
        {
            var found = GameObject.FindGameObjectWithTag(targetTag);
            if (found != null) target = found.transform;
        }
    }

    void Update()
    {
        if (target == null || projectilePrefab == null) return;

        float distance = Vector2.Distance(transform.position, target.position);
        if (distance > shootingRange) return;

        if (requireLineOfSight && !HasLineOfSight()) return;

        if (Time.time >= nextFireTime)
            Shoot();
    }

    void Shoot()
    {
        fireRate = Random.Range(0.2f, 2f);
        nextFireTime = Time.time + fireRate;

        Vector2 direction = ((Vector2)target.position - (Vector2)firePoint.position).normalized;

        var projectile = GameManager.instance.level == 1 ? projectilePrefab : secondLvlProj;
        GameObject bullet = Instantiate(projectile, firePoint.position, Quaternion.identity);
        var proj = bullet.GetComponent<Projectile>();
        if (proj != null)
        {
            proj.SetTarget(targetTag);
            proj.Launch(direction);
        }

        if (animator != null) animator.SetTrigger("Shoot");
    }

    bool HasLineOfSight()
    {
        Vector2 direction = (Vector2)target.position - (Vector2)firePoint.position;
        RaycastHit2D hit = Physics2D.Raycast(firePoint.position, direction.normalized, direction.magnitude, obstacleLayer);
        return hit.collider == null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, shootingRange);
    }
}
