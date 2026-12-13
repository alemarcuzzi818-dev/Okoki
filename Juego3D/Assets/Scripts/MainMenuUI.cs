using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class MainMenuUI : MonoBehaviour
{
    GameBootstrap game;
    GameObject panel;
    Font font;

    public void Build(Canvas canvas, GameBootstrap bootstrap)
    {
        game = bootstrap;
        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        panel = new GameObject("MainMenuPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas.transform, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.025f, 0.06f, 0.1f, 0.94f);

        AddText(panel.transform, "NOVA FRONTIER", 42, new Vector2(0.5f, 0.82f), new Vector2(680, 70), new Color(0.25f, 0.9f, 1f));
        AddText(panel.transform, "ENTRENAMIENTO Y COMBATE POR EQUIPOS", 18, new Vector2(0.5f, 0.74f), new Vector2(700, 42), Color.white);
        AddButton(panel.transform, "ENTRENAMIENTO", "Practica movimientos y objetivos", new Vector2(0.5f, 0.56f), () => game.StartTraining());
        AddButton(panel.transform, "DUELO 5 VS 5", "Partida local con equipos y bots", new Vector2(0.5f, 0.37f), () => game.StartDuel());
        AddText(panel.transform, "DOS MOTOS DISPONIBLES EN EL CAMPO · ACÉRCATE Y PULSA E / MOTO", 15,
            new Vector2(0.5f, 0.16f), new Vector2(900, 36), new Color(0.7f, 0.85f, 0.9f));
    }

    void AddText(Transform parent, string value, int size, Vector2 anchor, Vector2 dimensions, Color color)
    {
        GameObject go = new GameObject(value, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor; rect.anchorMax = anchor; rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = dimensions;
        Text text = go.GetComponent<Text>();
        text.font = font; text.text = value; text.fontSize = size;
        text.alignment = TextAnchor.MiddleCenter; text.fontStyle = FontStyle.Bold;
        text.color = color; text.raycastTarget = false;
    }

    void AddButton(Transform parent, string caption, string subtitle, Vector2 anchor, UnityAction action)
    {
        GameObject go = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor; rect.anchorMax = anchor; rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(440, 100);
        Image image = go.GetComponent<Image>();
        image.color = new Color(0.04f, 0.35f, 0.48f, 1f);
        Button button = go.GetComponent<Button>();
        button.onClick.AddListener(action);

        GameObject label = new GameObject("Label", typeof(RectTransform), typeof(Text));
        label.transform.SetParent(go.transform, false);
        RectTransform lr = label.GetComponent<RectTransform>();
        lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one; lr.offsetMin = new Vector2(8, 4); lr.offsetMax = new Vector2(-8, -4);
        Text text = label.GetComponent<Text>();
        text.font = font; text.text = caption + "\n" + subtitle;
        text.fontSize = 22; text.alignment = TextAnchor.MiddleCenter; text.fontStyle = FontStyle.Bold;
        text.color = Color.white; text.raycastTarget = false;
    }

    public void Close() { if (panel) panel.SetActive(false); }
}
