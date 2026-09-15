using UnityEngine;

// Put this on the bullet prefab.
// Needs a Collider2D with Is Trigger checked.
public class Projectile : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 10f;
    public float lifetime = 3f;

    [Header("Damage")]
    public int damage = 10;
    public string targetTag = "Enemy";

    [Header("Impact")]
    public bool destroyOnAnyCollision = true;
    public GameObject impactEffect;

    private Vector2 direction = Vector2.right;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    // Called by the shooter right after spawning
    public void Launch(Vector2 dir)
    {
        direction = dir.normalized;

        // Point the sprite the way it's flying
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    public void SetTarget(string tag)
    {
        targetTag = tag;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(targetTag))
        {
            var hp = other.GetComponent<HealthSystem>();
            if (hp != null) hp.TakeDamage(damage);

            Impact();
            return;
        }

        if (destroyOnAnyCollision && !other.isTrigger)
            Impact();
    }

    void Impact()
    {
        if (impactEffect != null) Instantiate(impactEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
