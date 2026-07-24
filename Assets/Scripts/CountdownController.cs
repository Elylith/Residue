using System.Collections;
using TMPro;
using UnityEngine;

public class CountdownController : MonoBehaviour
{
    public float maxTime;
    private float currentTime;

    [SerializeField] private Vector2 playerStartPos;
    [SerializeField] private TMP_Text countdownText;

    private bool isTeleporting = false;

    private void Start()
    {
        currentTime = maxTime;
    }

    private void Update()
    {
        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
        }
        countdownText.text = "Countdown: " + currentTime.ToString("F2");

        if (currentTime <= 0 && !isTeleporting)
        {
            StartCoroutine(TeleportingPlayer());
        }
    }

    private IEnumerator TeleportingPlayer()
    {
        isTeleporting = true;
        GameManager.Instance.player.transform.position = playerStartPos;
        Debug.Log("You have been teleported!");
        yield return new WaitForSeconds(1);
        //isTeleporting = false;
    }
}
