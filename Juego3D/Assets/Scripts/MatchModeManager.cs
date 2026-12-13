using UnityEngine;
using UnityEngine.UI;

public class MatchModeManager : MonoBehaviour
{
    public Transform player;
    public Text statusText;
    Material blueTeam, orangeTeam;
    int blueScore, orangeScore;
    float roundTime = 180f;
    bool started;\n    bool rewardPaid;
    Canvas matchCanvas;

    public void StartDuel()
    {
        if (started) return;
        started = true;
        roundTime = 180f;
        CreateMatchHud();
        blueTeam = new Material(Shader.Find("Standard"));
        blueTeam.color = new Color(0.1f, 0.65f, 1f);
        orangeTeam = new Material(Shader.Find("Standard"));
        orangeTeam.color = new Color(1f, 0.38f, 0.08f);

        if (player)
        {
            player.position = new Vector3(-12, 1, -12);
            player.rotation = Quaternion.Euler(0, 45, 0);
            CharacterHealth playerHealth = player.GetComponent<CharacterHealth>();
            if (playerHealth) playerHealth.SetSpawnPoint(player.position, player.rotation);
        }

        for (int i = 0; i < 4; i++)
            SpawnBot("Aliado " + (i + 2), 0, new Vector3(-16 + i * 2.5f, 1, -10 - i * 2f), orangeTeam);
        for (int i = 0; i < 5; i++)
            SpawnBot("Rival " + (i + 1), 1, new Vector3(10 + (i % 3) * 3f, 1, 10 + (i / 3) * 3f), blueTeam);

        if (statusText) statusText.text = "DUELO 5 VS 5  |  AZUL 0  -  0 NARANJA";
    }

    void CreateMatchHud()
    {
        GameObject canvasObject = new GameObject("DuelMatchHUD");
        matchCanvas = canvasObject.AddComponent<Canvas>();
        matchCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        matchCanvas.sortingOrder = 16;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.AddComponent<GraphicRaycaster>();
        GameObject labelObject = new GameObject("MatchStatus", typeof(RectTransform), typeof(Text));
        labelObject.transform.SetParent(canvasObject.transform, false);
        RectTransform rect = labelObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0, -16);
        rect.sizeDelta = new Vector2(800, 52);
        statusText = labelObject.GetComponent<Text>();
        statusText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        statusText.fontSize = 24;
        statusText.fontStyle = FontStyle.Bold;
        statusText.alignment = TextAnchor.MiddleCenter;
        statusText.color = Color.white;
    }

    void SpawnBot(string botName, int team, Vector3 position, Material material)
    {
        GameObject bot = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        bot.name = botName;
        bot.transform.position = position;
        bot.transform.localScale = new Vector3(0.85f, 1f, 0.85f);
        bot.AddComponent<TeamBotAI>().Initialize(team, player, material);
    }

    void Update()
    {
        if (roundTime <= 0f) return;
        roundTime -= Time.deltaTime;
        if (roundTime <= 0f && !rewardPaid)
        {
            rewardPaid = true;
            PlayerWallet.AddGold(100);
            if (statusText) statusText.text = "PARTIDA COMPLETADA · +100 ORO";
            return;
        }
        if (statusText && roundTime > 0f)
            statusText.text = "DUELO 5 VS 5  |  5 ALIADOS  VS  5 RIVALES IA  |  " + Mathf.CeilToInt(roundTime) + " s";
    }
}
