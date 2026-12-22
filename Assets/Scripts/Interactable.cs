using UnityEngine;

// Base class for anything the player can interact with (Remy, a station, etc).
// Put this (or something that inherits from it) on an object with a Collider.
public class Interactable : MonoBehaviour
{
    [Tooltip("Shown on screen when the player is looking at this, e.g. \"Talk to Remy\"")]
    public string promptText = "Interact";

    // Override this in a subclass to do something specific.
    public virtual void OnInteract()
    {
        Debug.Log("Interacted with " + gameObject.name);
    }
}
