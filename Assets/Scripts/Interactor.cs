using UnityEngine;
using System.Collections.Generic;

// Put this on the player.
public class Interactor : MonoBehaviour
{
    [Header("Input")]
    public KeyCode interactKey = KeyCode.E;

    [Header("Detection")]
    public float range = 1.5f;
    public LayerMask interactableLayer = ~0;

    private Interactable current;

    public Interactable Current => current;

    void Update()
    {
        current = FindClosest();

        if (current != null && Input.GetKeyDown(interactKey))
            current.Interact(gameObject);
    }

    Interactable FindClosest()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range, interactableLayer);

        Interactable closest = null;
        float closestDist = float.MaxValue;

        foreach (var hit in hits)
        {
            var interactable = hit.GetComponent<Interactable>();
            if (interactable == null || !interactable.CanInteract) continue;

            float dist = Vector2.Distance(transform.position, hit.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                closest = interactable;
            }
        }

        return closest;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
