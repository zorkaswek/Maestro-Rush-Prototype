using UnityEngine;

public class FloatingImage : MonoBehaviour
{
    void LateUpdate()
    {
        if (Camera.main == null) return;

        transform.LookAt(
            transform.position + Camera.main.transform.rotation * Vector3.forward,
            Camera.main.transform.rotation * Vector3.up
        );

        Vector3 dir = Camera.main.transform.position - transform.position;
        dir.y = 0;
        if (dir == Vector3.zero) return;
        transform.rotation = Quaternion.LookRotation(-dir);
    }
}
