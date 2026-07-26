using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{  
    public static GameManager Instance;

    public GameObject interactionIndecator;
    public Image blackScreen;

    public GameObject player;

    public bool levelCompleted;

    private void Awake()
    {
        Instance = this;
    }
}
