using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour
{
    public float walkSpeed = 4.5f;
    public float runSpeed = 7f;
    public float jumpHeight = 1.35f;
    public float gravity = -22f;

    CharacterController controller;
    float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        Vector2 touch = TouchInputState.Move;
        Vector2 input = touch.sqrMagnitude > 0.001f ? touch : keyboard;
        input = Vector2.ClampMagnitude(input, 1f);

        Vector3 direction = transform.right * input.x + transform.forward * input.y;
        bool running = Input.GetKey(KeyCode.LeftShift) || TouchInputState.Sprint;
        float speed = running ? runSpeed : walkSpeed;

        bool touchJump = TouchInputState.ConsumeJump();
        bool jumpPressed = Input.GetButtonDown("Jump") || touchJump;
        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        if (controller.isGrounded && jumpPressed)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;
        Vector3 motion = direction * speed;
        motion.y = verticalVelocity;
        controller.Move(motion * Time.deltaTime);
    }
}
