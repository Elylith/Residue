using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionTrigger : MonoBehaviour
{
    public PlayerInput playerInput;
    private InputAction moveAction;

    private Vector2 moveInput;

    private void Awake()
    {
        moveAction = playerInput.actions["Move"];
    }

    private void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponentInChildren<Animator>().SetBool("isInteraction", Mathf.Abs(moveInput.x) > 0.1f);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponentInChildren<Animator>().SetBool("isInteraction", false);
        }
    }
}
