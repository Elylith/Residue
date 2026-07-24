using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{  
    public static GameManager Instance;

    public GameObject interactionIndecator;
    public Image blackScreen;

    public GameObject player;

    private void Awake()
    {
        Instance = this;
    }
}
