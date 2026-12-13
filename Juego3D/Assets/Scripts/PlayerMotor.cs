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

    void Awake() { controller = GetComponent<CharacterController>(); }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 input = Vector3.ClampMagnitude(new Vector3(x, 0, z), 1f);
        Vector3 direction = transform.right * input.x + transform.forward * input.z;
        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
        if (controller.isGrounded && Input.GetButtonDown("Jump"))
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;
        Vector3 motion = direction * speed;
        motion.y = verticalVelocity;
        controller.Move(motion * Time.deltaTime);
    }
}
