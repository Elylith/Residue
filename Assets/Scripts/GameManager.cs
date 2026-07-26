using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{  
    public static GameManager Instance;

    public GameObject interactionIndecator;
    public Image blackScreen;

    public GameObject player;

    public bool levelCompleted;
    public bool lose;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        blackScreen.gameObject.SetActive(true);
        blackScreen.DOFade(0, 2f);
    }
}
