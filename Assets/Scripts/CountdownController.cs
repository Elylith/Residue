using System.Collections;
using TMPro;
using UnityEngine;
using DG.Tweening;

public class CountdownController : MonoBehaviour
{
    public float maxTime;
    private float currentTime;

    [SerializeField] private TMP_Text countdownText;
    [SerializeField] private Vector2 playerStartPos;

    private bool isTeleporting = false;

    private LoopsController loopsController;
    public PlayerHealth playerHealth;
    public PlayerMovement playerMovement;

    public Animator playerAnim;

    private void Awake()
    {
        loopsController = GetComponent<LoopsController>();
    }

    private void Start()
    {
        currentTime = maxTime;
    }

    private void Update()
    {
        if (currentTime > 0.6f && playerMovement.isWalked)
        {
            currentTime -= Time.deltaTime;
        }
        countdownText.text = currentTime.ToString("F0");

        if (currentTime <= 0.6f && !isTeleporting || playerHealth.currentHealth <= 0 && !isTeleporting)
        {
            StartCoroutine(TeleportingPlayer());
            loopsController.currentLoops--;
            //playerAnim.SetTrigger("isDeath");
        }
    }

    private IEnumerator TeleportingPlayer()
    {
        GameManager.Instance.blackScreen.DOFade(1, 0.25f);
        isTeleporting = true;

        yield return new WaitForSeconds(0.25f);
        GameManager.Instance.player.transform.position = playerStartPos;

        yield return new WaitForSeconds(1);
        GameManager.Instance.blackScreen.DOFade(0, 1);

        isTeleporting = false;
        currentTime = maxTime;

        playerHealth.currentHealth = playerHealth.maxHealth;
    }
}
