using System.Collections;
using UnityEngine;

public class DisappearObject : MonoBehaviour
{
    public float visibleTime;
    public float hiddenTime;

    public GameObject dissapearObject;

    private void Start()
    {
        StartCoroutine(DissappearObject());
    }

    private IEnumerator DissappearObject()
    {
        while (true)
        {
            yield return new WaitForSeconds(visibleTime);
            dissapearObject.SetActive(false);
            yield return new WaitForSeconds(hiddenTime);
            dissapearObject.SetActive(true);
        }
    }
}
