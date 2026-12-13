using UnityEngine;

public class CharacterVisuals : MonoBehaviour
{
    public Transform leftArm;
    public Transform rightArm;
    public Transform leftLeg;
    public Transform rightLeg;
    Vector3 la, ra, ll, rl;
    float phase;

    void Start()
    {
        if (leftArm) la = leftArm.localEulerAngles;
        if (rightArm) ra = rightArm.localEulerAngles;
        if (leftLeg) ll = leftLeg.localEulerAngles;
        if (rightLeg) rl = rightLeg.localEulerAngles;
    }

    void Update()
    {
        Vector3 move = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        if (TouchInputState.Move.sqrMagnitude > move.sqrMagnitude)
            move = new Vector3(TouchInputState.Move.x, 0, TouchInputState.Move.y);
        float amount = Mathf.Clamp01(move.magnitude);
        bool running = TouchInputState.Sprint || Input.GetKey(KeyCode.LeftShift);
        phase += Time.deltaTime * (running ? 12f : 8f);
        float swing = Mathf.Sin(phase) * 32f * amount;
        if (leftArm) leftArm.localRotation = Quaternion.Euler(la.x + swing, la.y, la.z);
        if (rightArm) rightArm.localRotation = Quaternion.Euler(ra.x - swing, ra.y, ra.z);
        if (leftLeg) leftLeg.localRotation = Quaternion.Euler(ll.x - swing, ll.y, ll.z);
        if (rightLeg) rightLeg.localRotation = Quaternion.Euler(rl.x + swing, rl.y, rl.z);
    }
}
