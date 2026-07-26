using UnityEngine;

public class FinishSystem : MonoBehaviour
{
    private GameObject player;

    private Animator doorAnim;

    private bool isTrigger = false;

    public float openDoorDistance;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        doorAnim = GetComponent<Animator>();
    }

    private void Update()
    {
        float distance = Vector2.Distance(player.transform.position, transform.position);

        if (distance <= openDoorDistance)
        {
            doorAnim.SetBool("isOpen", true);
        }
        else
        {
            doorAnim.SetBool("isOpen", false);
            doorAnim.SetBool("isIdle", true);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isTrigger)
        {
            isTrigger = true;
            GameManager.Instance.levelCompleted = true;
        }
    }
}
