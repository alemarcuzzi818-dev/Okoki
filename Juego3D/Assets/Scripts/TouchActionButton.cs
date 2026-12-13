using UnityEngine;
using UnityEngine.EventSystems;

public class TouchActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum ActionKind { Sprint, Jump, Fire, Aim }
    public ActionKind action;
    bool held;

    public void OnPointerDown(PointerEventData eventData)
    {
        held = true;
        Apply(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        held = false;
        Apply(false);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!held) return;
        held = false;
        Apply(false);
    }

    void Apply(bool pressed)
    {
        switch (action)
        {
            case ActionKind.Sprint:
                TouchInputState.Sprint = pressed;
                break;
            case ActionKind.Jump:
                if (pressed) TouchInputState.JumpRequested = true;
                break;
            case ActionKind.Fire:
                TouchInputState.Fire = pressed;
                break;
            case ActionKind.Aim:
                if (pressed) TouchInputState.AimEnabled = !TouchInputState.AimEnabled;
                break;
        }
    }

    void OnDisable()
    {
        if (held) Apply(false);
        held = false;
    }
}
