using UnityEngine;

public class RotateObject : MonoBehaviour
{
    public float rotationSpeed;

    private void Update() 
    {
        transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);
    }
}
