using UnityEngine;
using UnityEngine.UI;

public class MatchModeManager : MonoBehaviour
{
    public Transform player;
    public Text statusText;
    Material blueTeam, orangeTeam;
    int blueScore, orangeScore;
    float roundTime = 180f;

    public void StartDuel()
    {
        blueTeam = new Material(Shader.Find("Standard"));
        blueTeam.color = new Color(0.1f, 0.65f, 1f);
        orangeTeam = new Material(Shader.Find("Standard"));
        orangeTeam.color = new Color(1f, 0.38f, 0.08f);

        if (player)
        {
            player.position = new Vector3(-12, 1, -12);
            player.rotation = Quaternion.Euler(0, 45, 0);
        }

        for (int i = 0; i < 4; i++)
            SpawnBot("Aliado " + (i + 2), 0, new Vector3(-16 + i * 2.5f, 1, -10 - i * 2f), orangeTeam);
        for (int i = 0; i < 5; i++)
            SpawnBot("Rival " + (i + 1), 1, new Vector3(10 + (i % 3) * 3f, 1, 10 + (i / 3) * 3f), blueTeam);

        if (statusText) statusText.text = "DUELO 5 VS 5  |  AZUL 0  -  0 NARANJA";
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
        if (statusText && roundTime > 0f)
            statusText.text = "DUELO 5 VS 5  |  " + Mathf.CeilToInt(roundTime) + " s";
    }
}
