using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CharacterHealth : MonoBehaviour
{
    public const int MaxHealth = 200;
    public const int DamagePerHit = 25;
    public int team;
    public int CurrentHealth { get; private set; } = MaxHealth;
    public bool IsOut { get; private set; }

    Vector3 spawnPosition;
    Quaternion spawnRotation;
    Vector3 originalScale;
    CharacterController characterController;
    TeamBotAI botAI;
    ArcadeBlaster blaster;
    PlayerMotor playerMotor;
    Renderer[] renderers;
    Color[] originalColors;
    Canvas barCanvas;
    Image fill;
    Text valueText;
    bool initialized;

    public void Initialize(int teamId)
    {
        team = teamId;
        if (initialized) return;
        initialized = true;
        spawnPosition = transform.position;
        spawnRotation = transform.rotation;
        originalScale = transform.localScale;
        characterController = GetComponent<CharacterController>();
        botAI = GetComponent<TeamBotAI>();
        blaster = GetComponent<ArcadeBlaster>();
        playerMotor = GetComponent<PlayerMotor>();
        renderers = GetComponentsInChildren<Renderer>(true);
        originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
            originalColors[i] = renderers[i] && renderers[i].material ? renderers[i].material.color : Color.white;
        BuildHealthBar();
        RefreshBar();
    }

    public void SetSpawnPoint(Vector3 position, Quaternion rotation)
    {
        spawnPosition = position;
        spawnRotation = rotation;
    }

    void Start()
    {
        if (!initialized) Initialize(0);
    }

    public void TakeDamage(int amount, int attackerTeam)
    {
        if (IsOut || attackerTeam == team || amount <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        RefreshBar();
        if (CurrentHealth <= 0) StartCoroutine(KnockoutAndRespawn());
        else StartCoroutine(HitFlash());
    }

    IEnumerator HitFlash()
    {
        foreach (Renderer r in renderers)
            if (r) r.material.color = new Color(1f, 0.82f, 0.28f);
        yield return new WaitForSeconds(0.09f);
        if (!IsOut)
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i]) renderers[i].material.color = originalColors[i];
    }

    IEnumerator KnockoutAndRespawn()
    {
        IsOut = true;
        if (barCanvas) barCanvas.gameObject.SetActive(false);
        if (characterController) characterController.enabled = false;
        if (botAI) botAI.enabled = false;
        if (blaster) blaster.enabled = false;
        if (playerMotor) playerMotor.enabled = false;
        SpawnArcadeBurst();
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;
        Quaternion startRotation = transform.rotation;
        while (elapsed < 0.65f)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / 0.65f);
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            transform.rotation = startRotation * Quaternion.Euler(0, 0, Mathf.Lerp(0, 82, t));
            yield return null;
        }
        foreach (Renderer r in renderers) if (r) r.enabled = false;
        yield return new WaitForSeconds(2f);
        transform.position = spawnPosition;
        transform.rotation = spawnRotation;
        transform.localScale = originalScale;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i]) { renderers[i].enabled = true; renderers[i].material.color = originalColors[i]; }
        }
        CurrentHealth = MaxHealth;
        if (characterController) characterController.enabled = true;
        if (botAI) botAI.enabled = true;
        if (blaster) blaster.enabled = true;
        if (playerMotor) playerMotor.enabled = true;
        IsOut = false;
        if (barCanvas) barCanvas.gameObject.SetActive(true);
        RefreshBar();
    }

    void BuildHealthBar()
    {
        GameObject canvasObject = new GameObject("HealthBar_200", typeof(RectTransform), typeof(Canvas));
        canvasObject.transform.SetParent(transform, false);
        canvasObject.transform.localPosition = Vector3.up * 1.75f;
        barCanvas = canvasObject.GetComponent<Canvas>();
        barCanvas.renderMode = RenderMode.WorldSpace;
        barCanvas.sortingOrder = 30;
        RectTransform root = canvasObject.GetComponent<RectTransform>();
        root.sizeDelta = new Vector2(1.35f, 0.25f);
        GameObject background = new GameObject("BarBackground", typeof(RectTransform), typeof(Image));
        background.transform.SetParent(canvasObject.transform, false);
        RectTransform bg = background.GetComponent<RectTransform>();
        bg.anchorMin = Vector2.zero; bg.anchorMax = Vector2.one; bg.offsetMin = Vector2.zero; bg.offsetMax = Vector2.zero;
        background.GetComponent<Image>().color = new Color(0.08f, 0.08f, 0.1f, 0.9f);
        GameObject fillObject = new GameObject("YellowHealth", typeof(RectTransform), typeof(Image));
        fillObject.transform.SetParent(background.transform, false);
        RectTransform fr = fillObject.GetComponent<RectTransform>();
        fr.anchorMin = Vector2.zero; fr.anchorMax = Vector2.one; fr.pivot = new Vector2(0, 0.5f);
        fr.offsetMin = new Vector2(0.025f, 0.025f); fr.offsetMax = new Vector2(-0.025f, -0.025f);
        fill = fillObject.GetComponent<Image>();
        fill.color = new Color(1f, 0.82f, 0.05f);
        fill.type = Image.Type.Filled; fill.fillMethod = Image.FillMethod.Horizontal;
        GameObject label = new GameObject("HealthText", typeof(RectTransform), typeof(Text));
        label.transform.SetParent(canvasObject.transform, false);
        RectTransform lr = label.GetComponent<RectTransform>();
        lr.anchorMin = new Vector2(0.5f, 0.5f); lr.anchorMax = new Vector2(0.5f, 0.5f);
        lr.anchoredPosition = new Vector2(0, 0.23f); lr.sizeDelta = new Vector2(1.4f, 0.22f);
        valueText = label.GetComponent<Text>();
        valueText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        valueText.fontSize = 42; valueText.alignment = TextAnchor.MiddleCenter;
        valueText.fontStyle = FontStyle.Bold; valueText.color = Color.white;
        valueText.text = "200 / 200";
    }

    void LateUpdate()
    {
        if (barCanvas && Camera.main)
            barCanvas.transform.rotation = Quaternion.LookRotation(Camera.main.transform.position - barCanvas.transform.position);
    }

    void RefreshBar()
    {
        if (fill) fill.fillAmount = (float)CurrentHealth / MaxHealth;
        if (valueText) valueText.text = CurrentHealth + " / " + MaxHealth;
    }

    void SpawnArcadeBurst()
    {
        GameObject burst = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        burst.name = "ArcadeKnockoutBurst";
        burst.transform.position = transform.position + Vector3.up * 0.8f;
        burst.transform.localScale = Vector3.one * 0.35f;
        Collider col = burst.GetComponent<Collider>();
        if (col) Destroy(col);
        Renderer rend = burst.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.1f, 0.85f, 1f);
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", new Color(0.1f, 0.85f, 1f) * 2f);
        rend.material = mat;
        StartCoroutine(AnimateBurst(burst));
    }

    IEnumerator AnimateBurst(GameObject burst)
    {
        float elapsed = 0f;
        while (burst && elapsed < 0.55f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / 0.55f;
            burst.transform.localScale = Vector3.one * Mathf.Lerp(0.35f, 2.8f, t);
            yield return null;
        }
        if (burst) Destroy(burst);
    }
}
