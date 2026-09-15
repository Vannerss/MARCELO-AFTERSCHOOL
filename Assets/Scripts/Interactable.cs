using UnityEngine;
using UnityEngine.Events;

// Inherit from this to make custom interactables, or use it as-is with the UnityEvent.
// Collider2D must have Is Trigger checked.
public class Interactable : MonoBehaviour
{
    [Header("Prompt")]
    public string promptText = "Press E";

    [Header("Behaviour")]
    public bool onceOnly = false;

    [Header("Events")]
    public UnityEvent onInteract;

    private bool used;

    public bool CanInteract => !used;

    // Override this in child classes for custom behaviour
    public virtual void Interact(GameObject interactor)
    {
        if (used) return;

        onInteract.Invoke();
        if (onceOnly) used = true;
    }
}
