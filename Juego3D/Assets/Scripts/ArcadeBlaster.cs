using UnityEngine;

public class ArcadeBlaster : MonoBehaviour
{
    public float pulseRange = 35f;
    Camera viewCamera;
    float cooldown;

    void Start() { viewCamera = Camera.main; }

    void Update()
    {
        cooldown -= Time.deltaTime;
        if (Input.GetMouseButtonDown(0) && cooldown <= 0f)
        {
            cooldown = 0.25f;
            FirePulse();
        }
    }

    void FirePulse()
    {
        if (!viewCamera) viewCamera = Camera.main;
        if (Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward, out RaycastHit hit, pulseRange))
        {
            var target = hit.collider.GetComponent<TargetDummy>();
            if (target) target.RegisterHit();
        }
    }
}
