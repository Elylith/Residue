using DG.Tweening;
using UnityEngine;

public class LeverSystem : MonoBehaviour, IInteractable
{
    private bool canInteract = true;

    public GameObject movingObject;
    public Vector2 moveObjectPos;
    public float moveTime;

    public void Interact()
    {
        if (!canInteract)
            return;

        StartLever();
        GameManager.Instance.interactionIndecator.SetActive(false);
    }

    public void OnNotTouchPlayer()
    {
        GameManager.Instance.interactionIndecator.SetActive(false);
    }

    public void OnTouchPlayer()
    {
        if (canInteract)
        {
            GameManager.Instance.interactionIndecator.SetActive(true);
        }
    }

    private void StartLever()
    {
        movingObject.transform.DOMove(moveObjectPos, moveTime);
        canInteract = false;
    }
}
