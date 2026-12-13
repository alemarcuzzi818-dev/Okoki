using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 2.3f, -4.5f);
    [Range(0.5f, 4f)] public float sensitivity = 2.2f;
    [Range(0.5f, 4f)] public float aimSensitivity = 1.5f;
    float yaw;
    float pitch = 12f;
    Camera viewCamera;

    void Awake()
    {
        viewCamera = GetComponent<Camera>();
        sensitivity = PlayerPrefs.GetFloat("NF_Sens", sensitivity);
        aimSensitivity = PlayerPrefs.GetFloat("NF_AimSens", aimSensitivity);
    }

    void LateUpdate()
    {
        if (!target) return;
        Vector2 touchLook = TouchInputState.ConsumeLook();
        bool aiming = TouchInputState.AimEnabled || Input.GetMouseButton(1);
        float activeSensitivity = aiming ? aimSensitivity : sensitivity;
        if (Application.isMobilePlatform)
        {
            yaw += touchLook.x * activeSensitivity * 0.11f;
            pitch -= touchLook.y * activeSensitivity * 0.11f;
        }
        else
        {
            yaw += Input.GetAxis("Mouse X") * activeSensitivity * 3f;
            pitch -= Input.GetAxis("Mouse Y") * activeSensitivity * 2f;
        }
        pitch = Mathf.Clamp(pitch, -12f, 55f);
        target.rotation = Quaternion.Euler(0f, yaw, 0f);
        float desiredFov = aiming ? 48f : 68f;
        viewCamera.fieldOfView = Mathf.Lerp(viewCamera.fieldOfView, desiredFov, Time.deltaTime * 9f);
        Vector3 cameraOffset = aiming ? new Vector3(0.75f, 1.9f, -3.7f) : offset;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.position = target.position + rotation * cameraOffset;
        transform.LookAt(target.position + Vector3.up * (aiming ? 1.25f : 1.35f));
    }
}
