using DG.Tweening;
using FirstGearGames.SmoothCameraShaker;
using UnityEngine;

public class ButtonTrigger : MonoBehaviour
{
    private bool isPressed = false;

    public bool isSliding;
    public Vector2 slidingPos;
    public float slideTime;

    public GameObject triggerObject;
    public ShakeData slidingShake;

    private Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isPressed)
        {
            isPressed = true;
            anim.SetTrigger("isPressed");

            if (isSliding)
            {
                triggerObject.transform.DOMove(slidingPos, slideTime);
                CameraShakerHandler.Shake(slidingShake);
            }
        }
    }
}
