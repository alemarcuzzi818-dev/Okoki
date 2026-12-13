using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileHUD : MonoBehaviour
{
    static Sprite circleSprite;

    public void Build(Canvas canvas)
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            var eventObject = new GameObject("EventSystem");
            eventObject.AddComponent<EventSystem>();
            eventObject.AddComponent<StandaloneInputModule>();
        }

        RectTransform dragArea = MakeRect("CameraTouchArea", canvas.transform);
        Stretch(dragArea, new Vector2(0.42f, 0.12f), new Vector2(1f, 0.94f));
        Image dragImage = dragArea.gameObject.AddComponent<Image>();
        dragImage.color = new Color(1, 1, 1, 0.01f);
        dragImage.raycastTarget = true;
        dragArea.gameObject.AddComponent<TouchLookArea>();

        RectTransform joystick = MakeRect("MovementJoystick", canvas.transform);
        Place(joystick, Vector2.zero, Vector2.zero, new Vector2(48, 46), new Vector2(164, 164));
        Image baseImage = joystick.gameObject.AddComponent<Image>();
        baseImage.sprite = GetCircle();
        baseImage.color = new Color(0.12f, 0.2f, 0.26f, 0.7f);
        baseImage.raycastTarget = true;
        var stick = joystick.gameObject.AddComponent<VirtualJoystick>();\n        joystick.gameObject.AddComponent<DraggableControl>();

        RectTransform knob = MakeRect("JoystickKnob", joystick);
        Place(knob, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(66, 66));
        Image knobImage = knob.gameObject.AddComponent<Image>();
        knobImage.sprite = GetCircle();
        knobImage.color = new Color(0.25f, 0.85f, 0.95f, 0.92f);
        knobImage.raycastTarget = false;
        stick.knob = knob;

        AddAction(canvas.transform, "BOTÓN DISPARO", "PULSO", TouchActionButton.ActionKind.Fire,
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(-78, 160), new Vector2(108, 108));
        AddAction(canvas.transform, "BOTÓN CORRER", "CORRER", TouchActionButton.ActionKind.Sprint,
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(-194, 65), new Vector2(82, 82));
        AddAction(canvas.transform, "BOTÓN SALTAR", "SALTAR", TouchActionButton.ActionKind.Jump,
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(-68, 55), new Vector2(82, 82));
        AddAction(canvas.transform, "BOTÓN APUNTAR", "MIRA", TouchActionButton.ActionKind.Aim,
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(-190, 282), new Vector2(76, 76));
        AddAction(canvas.transform, "BOTÓN MOTO", "MOTO", TouchActionButton.ActionKind.Ride,
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(-292, 165), new Vector2(76, 76));

        AddAction(canvas.transform, "BOTÓN AJUSTES", "⚙", TouchActionButton.ActionKind.Aim, new Vector2(0, 1), new Vector2(0, 1), new Vector2(62, -62), new Vector2(66, 66));\n        AddText(canvas.transform, "TRAINING HUD", "ZONA DE ENTRENAMIENTO  •  CONTROLES ACTIVOS",
            new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -20), new Vector2(750, 42), 22,
            TextAnchor.MiddleCenter, Color.white);
        AddText(canvas.transform, "CONTROL HINT",
            "PC: WASD · SHIFT correr · ESPACIO saltar · clic para pulso     |     Móvil: joystick + botones",
            new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 12), new Vector2(1000, 30), 15,
            TextAnchor.MiddleCenter, new Color(0.83f, 0.93f, 0.98f));

        RectTransform crosshair = MakeRect("Crosshair", canvas.transform);
        Place(crosshair, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(12, 12));
        Image crosshairImage = crosshair.gameObject.AddComponent<Image>();
        crosshairImage.sprite = GetCircle();
        crosshairImage.color = new Color(0.35f, 0.95f, 1f, 0.9f);
        crosshairImage.raycastTarget = false;
    }

    void AddAction(Transform parent, string objectName, string caption, TouchActionButton.ActionKind action,
        Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        RectTransform rect = MakeRect(objectName, parent);
        Place(rect, anchor, pivot, position, size);
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = GetCircle();
        image.color = new Color(0.05f, 0.22f, 0.3f, 0.78f);
        image.raycastTarget = true;
        var button = rect.gameObject.AddComponent<TouchActionButton>();
        button.action = action;\n        rect.gameObject.AddComponent<DraggableControl>();\n        if (objectName == "BOTÓN AJUSTES") { button.enabled = false; Button uiButton = rect.gameObject.AddComponent<Button>(); uiButton.onClick.AddListener(() => { if (SettingsMenuUI.Active) SettingsMenuUI.Active.Toggle(); }); }

        RectTransform labelRect = MakeRect("Label", rect);
        Stretch(labelRect, Vector2.zero, Vector2.one);
        Text label = labelRect.gameObject.AddComponent<Text>();
        label.text = caption;
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = caption == "PULSO" ? 17 : 14;
        label.fontStyle = FontStyle.Bold;
        label.color = Color.white;
        label.alignment = TextAnchor.MiddleCenter;
        label.raycastTarget = false;
    }

    void AddText(Transform parent, string objectName, string value, Vector2 anchor, Vector2 pivot,
        Vector2 position, Vector2 size, int fontSize, TextAnchor alignment, Color color)
    {
        RectTransform rect = MakeRect(objectName, parent);
        Place(rect, anchor, pivot, position, size);
        Text text = rect.gameObject.AddComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.color = color;
        text.alignment = alignment;
        text.raycastTarget = false;
    }

    RectTransform MakeRect(string objectName, Transform parent)
    {
        var go = new GameObject(objectName, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    void Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    void Stretch(RectTransform rect, Vector2 min, Vector2 max)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    Sprite GetCircle()
    {
        if (circleSprite) return circleSprite;
        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = "RuntimeUICircle";
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = (x + 0.5f - size * 0.5f) / (size * 0.5f);
            float dy = (y + 0.5f - size * 0.5f) / (size * 0.5f);
            float distance = Mathf.Sqrt(dx * dx + dy * dy);
            float alpha = Mathf.Clamp01((1f - distance) * 8f);
            texture.SetPixel(x, y, new Color(1, 1, 1, alpha));
        }
        texture.Apply();
        circleSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100);
        return circleSprite;
    }
}
