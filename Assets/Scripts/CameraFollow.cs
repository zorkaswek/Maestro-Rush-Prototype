using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    private Camera cam;
    public Transform player;
    [SerializeField] private float mouseSensitivity = 3f;
    private Vector2 accumulator = Vector2.zero;
    private Vector2 pitchAndYawScaled = Vector2.zero;
    public Vector2 MouseInput => pitchAndYawScaled;
    float pitch = 0; // Vertical rotation

    private void Start()
    {
        cam = GetComponent<Camera>();
    }

    public void CameraLook(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            accumulator += context.ReadValue<Vector2>();
        }
    }

    void LateUpdate()
    {
        pitchAndYawScaled = accumulator;

        // 1. Rotate the *player* horizontally (yaw)
        transform.parent.Rotate(Vector3.up * pitchAndYawScaled.x * mouseSensitivity);

        // 2. Rotate the *camera* vertically (pitch)
        pitch -= pitchAndYawScaled.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -85f, 85f);

        transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        accumulator = Vector2.zero;
    }

    public Vector3 GetLookDirection()
    {
        return transform.forward.normalized;
    }

    public void UpdateMouseSensitivity(float newSensitivity)
    {
        mouseSensitivity = newSensitivity;
    }
}
