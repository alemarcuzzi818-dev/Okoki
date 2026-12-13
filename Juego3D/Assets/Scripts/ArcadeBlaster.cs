using UnityEngine;

public class ArcadeBlaster : MonoBehaviour
{
    public float pulseRange = 35f;
    public float pulseInterval = 0.25f;
    public int damage = CharacterHealth.DamagePerHit;
    Camera viewCamera;
    float cooldown;
    static Material pulseMaterial;

    void Start()
    {
        viewCamera = Camera.main;
        if (!pulseMaterial)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader) pulseMaterial = new Material(shader);
        }
    }

    void Update()
    {
        cooldown -= Time.deltaTime;
        bool firing = Application.isMobilePlatform ? TouchInputState.Fire : Input.GetMouseButton(0);
        if (firing && cooldown <= 0f)
        {
            cooldown = pulseInterval;
            FirePulse();
        }
    }

    void FirePulse()
    {
        if (!viewCamera) viewCamera = Camera.main;
        if (!viewCamera) return;
        Vector3 origin = viewCamera.transform.position;
        Vector3 end = origin + viewCamera.transform.forward * pulseRange;
        if (Physics.Raycast(origin, viewCamera.transform.forward, out RaycastHit hit, pulseRange))
        {
            end = hit.point;
            CharacterHealth health = hit.collider.GetComponentInParent<CharacterHealth>();
            CharacterHealth ownHealth = GetComponent<CharacterHealth>();
            if (health && ownHealth) health.TakeDamage(damage, ownHealth.team);
            TargetDummy target = hit.collider.GetComponentInParent<TargetDummy>();
            if (target) target.RegisterHit();
        }
        ShowPulse(origin, end);
    }

    void ShowPulse(Vector3 start, Vector3 end)
    {
        if (!pulseMaterial) return;
        GameObject effect = new GameObject("EnergyPulseEffect");
        LineRenderer line = effect.AddComponent<LineRenderer>();
        line.positionCount = 2; line.useWorldSpace = true;
        line.SetPosition(0, start); line.SetPosition(1, end);
        line.startWidth = 0.045f; line.endWidth = 0.012f;
        line.material = pulseMaterial;
        line.startColor = new Color(0.25f, 0.95f, 1f, 1f);
        line.endColor = new Color(0.25f, 0.95f, 1f, 0.15f);
        Destroy(effect, 0.075f);
    }
}
