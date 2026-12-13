using UnityEngine;

public class TeamBotAI : MonoBehaviour
{
    public int team;
    public float moveSpeed = 2.8f;
    Transform target;
    float retarget;
    float pulseTimer;

    public void Initialize(int teamId, Transform playerTarget, Material material)
    {
        team = teamId;
        target = team == 1 ? playerTarget : null;
        Renderer bodyRenderer = GetComponentInChildren<Renderer>();
        if (bodyRenderer && material) bodyRenderer.material = material;
        CharacterHealth health = GetComponent<CharacterHealth>();
        if (!health) health = gameObject.AddComponent<CharacterHealth>();
        health.Initialize(team);
    }

    void Update()
    {
        retarget -= Time.deltaTime;
        pulseTimer -= Time.deltaTime;
        if (!target || retarget <= 0f)
        {
            retarget = 1f;
            CharacterHealth[] characters = FindObjectsOfType<CharacterHealth>();
            float best = float.MaxValue;
            foreach (CharacterHealth candidate in characters)
            {
                if (candidate == GetComponent<CharacterHealth>() || candidate.team == team || candidate.IsOut) continue;
                float distance = Vector3.Distance(transform.position, candidate.transform.position);
                if (distance < best) { best = distance; target = candidate.transform; }
            }
        }
        if (!target) return;
        CharacterHealth targetHealth = target.GetComponent<CharacterHealth>();
        if (!targetHealth || targetHealth.IsOut) { target = null; return; }
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;
        float distanceToTarget = direction.magnitude;
        if (distanceToTarget > 9f && direction.sqrMagnitude > 0.2f)
        {
            Quaternion look = Quaternion.LookRotation(direction.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 3f);
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
        }
        if (pulseTimer <= 0f && distanceToTarget < 24f)
        {
            pulseTimer = Random.Range(1.1f, 2.1f);
            Vector3 origin = transform.position + Vector3.up * 0.75f;
            Vector3 aimPoint = target.position + Vector3.up * 0.7f;
            Vector3 shotDirection = (aimPoint - origin).normalized;
            if (Physics.Raycast(origin, shotDirection, out RaycastHit hit, 26f))
            {
                CharacterHealth hitHealth = hit.collider.GetComponentInParent<CharacterHealth>();
                if (hitHealth && hitHealth.team != team)
                    hitHealth.TakeDamage(CharacterHealth.DamagePerHit, team);
            }
            Debug.DrawRay(origin, shotDirection * 8f, Color.cyan, 0.2f);
        }
    }
}
