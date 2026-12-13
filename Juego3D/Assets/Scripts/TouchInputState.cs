using UnityEngine;

public static class TouchInputState
{
    public static Vector2 Move;
    public static Vector2 LookDelta;
    public static bool Sprint;
    public static bool Fire;
    public static bool JumpRequested;
    public static bool AimEnabled;
    public static bool RideRequested;

    public static bool ConsumeJump()
    {
        bool pressed = JumpRequested;
        JumpRequested = false;
        return pressed;
    }

    public static Vector2 ConsumeLook()
    {
        Vector2 delta = LookDelta;
        LookDelta = Vector2.zero;
        return delta;
    }
}
