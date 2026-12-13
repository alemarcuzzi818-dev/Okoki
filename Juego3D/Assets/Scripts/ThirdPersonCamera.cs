using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 2.3f, -4.5f);
    public float sensitivity = 2.2f;
    float yaw;
    float pitch = 12f;

    void LateUpdate()
    {
        if (!target) return;
        if (Input.GetMouseButton(1) || !Application.isMobilePlatform)
        {
            yaw += Input.GetAxis("Mouse X") * sensitivity * 3f;
            pitch -= Input.GetAxis("Mouse Y") * sensitivity * 2f;
            pitch = Mathf.Clamp(pitch, -12f, 55f);
        }
        target.rotation = Quaternion.Euler(0, yaw, 0);
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        transform.position = target.position + rotation * offset;
        transform.LookAt(target.position + Vector3.up * 1.35f);
    }
}
