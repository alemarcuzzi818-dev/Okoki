using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SettingsMenuUI : MonoBehaviour
{
    public static SettingsMenuUI Active;
    GameObject panel;
    Text editLabel;
    Font font;
    bool editing;

    public void Build(Transform parent)
    {
        Active = this;
        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        panel = new GameObject("SettingsOverlay", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        RectTransform p = panel.GetComponent<RectTransform>();
        p.anchorMin = new Vector2(0.5f, 0.5f); p.anchorMax = new Vector2(0.5f, 0.5f);
        p.sizeDelta = new Vector2(760, 650);
        panel.GetComponent<Image>().color = new Color(0.018f, 0.055f, 0.09f, 0.98f);
        AddText(panel.transform, "AJUSTES", new Vector2(0, 270), new Vector2(650, 55), 34);
        AddText(panel.transform, "SENSIBILIDAD DE CÁMARA", new Vector2(-190, 205), new Vector2(360, 38), 21);
        AddSlider(panel.transform, "Sensibilidad general", "NF_Sens", new Vector2(0, 145), 0.5f, 4f, 2.2f);
        AddSlider(panel.transform, "Sensibilidad al apuntar", "NF_AimSens", new Vector2(0, 55), 0.5f, 4f, 1.5f);
        AddSlider(panel.transform, "Tamaño de controles", "NF_ControlScale", new Vector2(0, -35), 0.75f, 1.4f, 1f);
        editLabel = AddButton(panel.transform, "EDITAR CONTROLES: NO", new Vector2(0, -130), () => ToggleEditing());
        AddText(panel.transform, "Activa la edición y arrastra los botones del HUD a tu gusto.", new Vector2(0, -185), new Vector2(680, 38), 16);
        AddButton(panel.transform, "RESTABLECER CONTROLES", new Vector2(0, -235), () => ResetControls());
        AddButton(panel.transform, "CERRAR", new Vector2(0, -290), () => Close());
        panel.SetActive(false);
    }

    void AddSlider(Transform parent, string caption, string key, Vector2 pos, float min, float max, float fallback)
    {
        AddText(parent, caption, pos + new Vector2(-205, 25), new Vector2(400, 34), 18);
        GameObject go = new GameObject(caption + " Slider", typeof(RectTransform), typeof(Slider));
        go.transform.SetParent(parent, false);
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.sizeDelta = new Vector2(400, 24); r.anchoredPosition = pos + new Vector2(130, -10);
        Image track = go.AddComponent<Image>(); track.color = new Color(0.15f, 0.27f, 0.34f);
        Slider slider = go.GetComponent<Slider>(); slider.minValue = min; slider.maxValue = max;
        slider.value = PlayerPrefs.GetFloat(key, fallback);
        GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image)); fill.transform.SetParent(go.transform, false);
        RectTransform fr = fill.GetComponent<RectTransform>(); fr.anchorMin = Vector2.zero; fr.anchorMax = Vector2.one; fr.offsetMin = Vector2.zero; fr.offsetMax = Vector2.zero;
        fill.GetComponent<Image>().color = new Color(0.05f, 0.72f, 0.88f);
        slider.fillRect = fr;
        GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(Image)); handle.transform.SetParent(go.transform, false);
        RectTransform hr = handle.GetComponent<RectTransform>(); hr.sizeDelta = new Vector2(28, 34);
        handle.GetComponent<Image>().color = Color.white; slider.handleRect = hr;
        slider.targetGraphic = handle.GetComponent<Image>();
        slider.onValueChanged.AddListener(v => {
            PlayerPrefs.SetFloat(key, v); PlayerPrefs.Save();
            if (key == "NF_Sens" || key == "NF_AimSens") {
                ThirdPersonCamera cam = FindObjectOfType<ThirdPersonCamera>();
                if (cam) { if (key == "NF_Sens") cam.sensitivity = v; else cam.aimSensitivity = v; }
            }
            if (key == "NF_ControlScale") {
                foreach (DraggableControl c in FindObjectsOfType<DraggableControl>()) c.SetScale(v);
            }
        });
    }

    Text AddText(Transform parent, string value, Vector2 pos, Vector2 size, int fontSize)
    {
        GameObject go = new GameObject(value, typeof(RectTransform), typeof(Text)); go.transform.SetParent(parent, false);
        RectTransform r = go.GetComponent<RectTransform>(); r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.anchoredPosition = pos; r.sizeDelta = size;
        Text t = go.GetComponent<Text>(); t.font = font; t.text = value; t.fontSize = fontSize; t.fontStyle = FontStyle.Bold; t.alignment = TextAnchor.MiddleCenter; t.color = Color.white;
        return t;
    }

    Text AddButton(Transform parent, string caption, Vector2 pos, UnityEngine.Events.UnityAction action)
    {
        GameObject go = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button)); go.transform.SetParent(parent, false);
        RectTransform r = go.GetComponent<RectTransform>(); r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.anchoredPosition = pos; r.sizeDelta = new Vector2(430, 48);
        go.GetComponent<Image>().color = new Color(0.04f, 0.34f, 0.46f);
        go.GetComponent<Button>().onClick.AddListener(action);
        Text t = AddText(go.transform, caption, Vector2.zero, new Vector2(420, 44), 18); return t;
    }

    void ToggleEditing()
    {
        editing = !editing;
        editLabel.text = "EDITAR CONTROLES: " + (editing ? "SÍ" : "NO");
        DraggableControl.Editing = editing;
    }
    void ResetControls()
    {
        foreach (DraggableControl c in FindObjectsOfType<DraggableControl>()) c.ResetPosition();
    }
    public void Toggle() { if (panel) panel.SetActive(!panel.activeSelf); }
    public void Close() { if (panel) panel.SetActive(false); editing = false; DraggableControl.Editing = false; if (editLabel) editLabel.text = "EDITAR CONTROLES: NO"; }
}
