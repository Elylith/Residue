using UnityEngine;

public class LeverSystem : MonoBehaviour, IInteractable
{
    private bool canInteract = true;
    private float interactCooldown = 1f;

    private bool isPulled;

    public void Interact()
    {
        if (!canInteract)
            return;

        if (!isPulled)
        {
            StartLever();
            GameManager.Instance.interactionText.gameObject.SetActive(false);
        }
    }

    public void OnNotTouchPlayer()
    {
        GameManager.Instance.interactionText.gameObject.SetActive(false);
    }

    public void OnTouchPlayer()
    {
        if (!isPulled)
        {
            GameManager.Instance.interactionText.gameObject.SetActive(true);
        }
    }

    private void StartLever()
    {
        Debug.Log("WORKING!");
        isPulled = true;
    }
}
