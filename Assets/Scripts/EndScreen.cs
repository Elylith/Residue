using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreen : MonoBehaviour
{
    public CanvasGroup completedCanvasGroup;
    public CanvasGroup loseCanvasGroup;

    private void Update()
    {
        if (GameManager.Instance.levelCompleted)
        {
            completedCanvasGroup.DOFade(1, 0.45f);
            completedCanvasGroup.gameObject.SetActive(true);
        }

        if (GameManager.Instance.lose)
        {
            loseCanvasGroup.DOFade(1, 0.45f);
            loseCanvasGroup.gameObject.SetActive(true);
        }
    }
    public void NextScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Menu()
    {
        SceneManager.LoadScene("Menu");
    }
}
