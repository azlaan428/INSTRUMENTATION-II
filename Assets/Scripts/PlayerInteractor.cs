using TMPro;
using UnityEngine;

// Put this on the Main Camera (or Player). Looks straight ahead for Interactables
// within range and lets the player press a key to trigger them.
public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private TMP_Text promptText; // optional, shows "[E] Talk to Remy"

    private Interactable currentTarget;

    void Update()
    {
        CheckForInteractable();

        if (currentTarget != null && Input.GetKeyDown(interactKey))
            currentTarget.OnInteract();
    }

    private void CheckForInteractable()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            var interactable = hit.collider.GetComponentInParent<Interactable>();
            if (interactable != null)
            {
                currentTarget = interactable;
                if (promptText != null)
                {
                    promptText.gameObject.SetActive(true);
                    promptText.text = "[" + interactKey + "] " + interactable.promptText;
                }
                return;
            }
        }

        currentTarget = null;
        if (promptText != null)
            promptText.gameObject.SetActive(false);
    }
}
