using UnityEngine;
using UnityEngine.Events;

public class HealthSystem : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Invincibility")]
    public float invincibilityTime = 0.5f;

    [Header("Events")]
    public UnityEvent onDamaged;
    public UnityEvent onHealed;
    public UnityEvent onDeath;

    private float lastHitTime = -999f;
    private bool isDead;

    public bool IsDead => isDead;
    public float HealthPercent => (float)currentHealth / maxHealth;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;
        if (Time.time < lastHitTime + invincibilityTime) return;

        lastHitTime = Time.time;
        currentHealth -= amount;
        onDamaged.Invoke();

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        onHealed.Invoke();
    }

    public void Kill()
    {
        if (isDead) return;

        currentHealth = 0;
        Die();
    }

    void Die()
    {
        GameManager.instance.playerIsDead = true;
        Destroy(gameObject);
        isDead = true;
        onDeath.Invoke();
    }

    // Call to bring the object back (respawn)
    public void ResetHealth()
    {
        isDead = false;
        currentHealth = maxHealth;
        lastHitTime = -999f;
    }
}
