using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoopsController : MonoBehaviour
{
    public float maxLoops;
    public float currentLoops;

    public TMP_Text loopsText;

    private void Start()
    {
        currentLoops = maxLoops;
    }

    private void Update()
    {
        if (currentLoops <= 0)
        {
            //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            GameManager.Instance.lose = true;
        }

        loopsText.text = "Loops: " + currentLoops.ToString("F0");
    }
}
