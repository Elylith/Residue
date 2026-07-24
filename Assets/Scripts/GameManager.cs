using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{  
    public static GameManager Instance;

    public TMP_Text interactionText;

    public GameObject player;

    private void Awake()
    {
        Instance = this;
    }
}
