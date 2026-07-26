using UnityEngine;

public class FinishSystem : MonoBehaviour
{
    private bool isTrigger = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isTrigger)
        {
            isTrigger = true;
            GameManager.Instance.levelCompleted = true;
        }
    }
}
