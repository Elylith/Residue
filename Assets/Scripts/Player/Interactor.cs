using UnityEngine;
using UnityEngine.InputSystem;

public interface IInteractable
{
    void Interact();
    void OnTouchPlayer();
    void OnNotTouchPlayer();
}

public class Interactor : MonoBehaviour
{
    private IInteractable currentInteractable;

    public InputAction inputAction;

    private void OnEnable()
    {
        inputAction.Enable();
        inputAction.performed += OnInteractPerformed;
    }

    private void OnDisable()
    {
        inputAction.performed -= OnInteractPerformed;
        inputAction.Disable();
    }

    private void OnInteractPerformed(InputAction.CallbackContext context)
    {
        if (currentInteractable != null)
        {
            currentInteractable.Interact();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IInteractable interactable = collision.GetComponent<IInteractable>();

        if (interactable != null)
        {
            currentInteractable = interactable;
            currentInteractable.OnTouchPlayer();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        IInteractable interactable = collision.GetComponent<IInteractable>();

        if (interactable != null && interactable == currentInteractable)
        {
            currentInteractable.OnNotTouchPlayer();
            currentInteractable = null;
        }
    }
}
