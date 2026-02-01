using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerInteractable : MonoBehaviour
{
    [SerializeField] private GameObject interactPromptUI;
    [SerializeField] private TextMeshProUGUI interactText;

    // Internal
    private Interactable currentInteractable;
    private List<Interactable> validInteractables = new List<Interactable>();

    public void OnInteractInput(InputAction.CallbackContext context)
    {
        if (context.canceled && currentInteractable != null)
        {
            // Callback to activate the interactionPromptUI when interaction is done
            currentInteractable.Interact(() => { if (currentInteractable != null) OnStepCompletion(); });
            interactPromptUI.SetActive(false);
        }
    }
    private void OnStepCompletion()
    {
        UpdateCurrentInteractable();
        interactPromptUI.SetActive(true);
    }
    // Add the interactable reference
    private void OnTriggerEnter(Collider other)
    {
        Interactable interactable = other.GetComponent<Interactable>();

        if (interactable != null && !validInteractables.Contains(interactable))
        {
            validInteractables.Add(interactable);
            UpdateCurrentInteractable();
        }
    }
    // Remove the interactable reference
    private void OnTriggerExit(Collider other)
    {
        Interactable interactable = other.GetComponent<Interactable>();
        
        if (interactable == currentInteractable)
        {
            validInteractables.Remove(interactable);
            UpdateCurrentInteractable();
        }
    }

    private void UpdateCurrentInteractable()
    {
        if (validInteractables.Count > 0)
        {
            // Pick the one we entered first
            currentInteractable = validInteractables[validInteractables.Count - 1];

            // Update UI
            interactText.text = currentInteractable.GetPrompt();
            interactPromptUI.SetActive(true);
        }
        else
        {
            // No interactables
            currentInteractable = null;
            interactPromptUI.SetActive(false);
        }
    }
}
