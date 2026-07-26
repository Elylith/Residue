using DG.Tweening;
using FirstGearGames.SmoothCameraShaker;
using UnityEngine;

public class PlatformTrigger : MonoBehaviour
{
    [SerializeField] Transform destination;
    [SerializeField] float timeToGo;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("MovingPlatform"))
        {
            collision.transform.DOMove(destination.position, timeToGo);
        }
    }
}
