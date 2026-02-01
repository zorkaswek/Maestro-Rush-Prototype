using UnityEngine;
public class SpinObject : MonoBehaviour
{
    [Header("Settings")]
    public float rotationSpeed = 60f;

    void Update()
    {
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }
}