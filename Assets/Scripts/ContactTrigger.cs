using UnityEngine;
using UnityEngine.Events;

// Put this on spikes, lava, finish lines, pickups, anything the player touches.
// Collider2D must have Is Trigger checked.
public class ContactTrigger : MonoBehaviour
{
    public enum Outcome { Damage, Kill, Finish, Custom }

    [Header("Outcome")]
    public Outcome outcome = Outcome.Damage;
    public int damageAmount = 10;

    [Header("Filter")]
    public string requiredTag = "Player";

    [Header("Behaviour")]
    public bool onceOnly = false;
    public bool destroySelfOnTrigger = false;

    [Header("Events")]
    public UnityEvent onTriggered;

    private bool used;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;
        if (!string.IsNullOrEmpty(requiredTag) && !other.CompareTag(requiredTag)) return;

        switch (outcome)
        {
            case Outcome.Damage:
                var hp = other.GetComponent<HealthSystem>();
                if (hp != null) hp.TakeDamage(damageAmount);
                break;

            case Outcome.Kill:
                var hpKill = other.GetComponent<HealthSystem>();
                if (hpKill != null) hpKill.Kill();
                break;

            case Outcome.Finish:
            case Outcome.Custom:
                break;
        }

        onTriggered.Invoke();

        if (onceOnly) used = true;
        if (destroySelfOnTrigger) Destroy(gameObject);
    }
}
