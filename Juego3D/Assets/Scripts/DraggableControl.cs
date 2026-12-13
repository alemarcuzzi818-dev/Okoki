using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableControl : MonoBehaviour, IBeginDragHandler, IDragHandler
{
    public static bool Editing;
    RectTransform rect;
    Vector2 originalPosition;
    Vector3 originalScale;
    string saveKey;
    void Awake()
    {
        rect = transform as RectTransform;
        if (!rect) return;
        saveKey = "NF_Control_" + gameObject.name;
        originalPosition = rect.anchoredPosition;
        originalScale = rect.localScale;
        if (PlayerPrefs.HasKey(saveKey + "_X"))
            rect.anchoredPosition = new Vector2(PlayerPrefs.GetFloat(saveKey + "_X"), PlayerPrefs.GetFloat(saveKey + "_Y"));
        float scale = PlayerPrefs.GetFloat("NF_ControlScale", 1f);
        SetScale(scale);
    }
    public void OnBeginDrag(PointerEventData e) { if (!Editing) e.pointerDrag = null; }
    public void OnDrag(PointerEventData e)
    {
        if (!Editing || !rect) return;
        rect.anchoredPosition += e.delta / Mathf.Max(0.5f, GetComponentInParent<Canvas>().scaleFactor);
        PlayerPrefs.SetFloat(saveKey + "_X", rect.anchoredPosition.x);
        PlayerPrefs.SetFloat(saveKey + "_Y", rect.anchoredPosition.y);
        PlayerPrefs.Save();
    }
    public void SetScale(float value) { if (rect) rect.localScale = originalScale * value; }
    public void ResetPosition()
    {
        if (!rect) return;
        rect.anchoredPosition = originalPosition;
        PlayerPrefs.DeleteKey(saveKey + "_X"); PlayerPrefs.DeleteKey(saveKey + "_Y");
    }
}
