using UnityEngine;

public class TeamBotAI : MonoBehaviour
{
    public int team;
    public float moveSpeed = 2.8f;
    Transform target;
    float retarget;
    float pulseTimer;
    Renderer bodyRenderer;
    Material teamMaterial;

    public void Initialize(int teamId, Transform playerTarget, Material material)
    {
        team = teamId;
        target = team == 1 ? playerTarget : null;
        teamMaterial = material;
        bodyRenderer = GetComponentInChildren<Renderer>();
        if (bodyRenderer && teamMaterial) bodyRenderer.material = teamMaterial;
    }

    void Update()
    {
        retarget -= Time.deltaTime;
        pulseTimer -= Time.deltaTime;
        if (!target || retarget <= 0f)
        {
            retarget = 1.5f;
            TeamBotAI[] bots = FindObjectsOfType<TeamBotAI>();
            float best = float.MaxValue;
            foreach (TeamBotAI bot in bots)
            {
                if (bot == this || bot.team == team) continue;
                float distance = Vector3.Distance(transform.position, bot.transform.position);
                if (distance < best) { best = distance; target = bot.transform; }
            }
        }
        if (!target) return;
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.2f)
        {
            Quaternion look = Quaternion.LookRotation(direction.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 3f);
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
        }
        if (pulseTimer <= 0f && direction.magnitude < 24f)
        {
            pulseTimer = Random.Range(1.1f, 2.1f);
            Debug.DrawRay(transform.position + Vector3.up, transform.forward * 8f, Color.cyan, 0.2f);
        }
    }
}
