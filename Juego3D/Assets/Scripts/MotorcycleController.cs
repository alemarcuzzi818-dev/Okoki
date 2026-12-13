using UnityEngine;

public class MotorcycleController : MonoBehaviour
{
    public Transform rider;
    public Transform cameraTarget;
    public float acceleration = 16f;
    public float maxSpeed = 18f;
    public float turnSpeed = 85f;

    float speed;
    bool mounted;
    PlayerMotor playerMotor;
    ThirdPersonCamera followCamera;
    CharacterController bikeCollider;

    void Start()
    {
        bikeCollider = gameObject.AddComponent<CharacterController>();
        bikeCollider.height = 1.2f;
        bikeCollider.radius = 0.62f;
        bikeCollider.center = new Vector3(0, 0.6f, 0);
        bikeCollider.stepOffset = 0.25f;
        if (rider) playerMotor = rider.GetComponent<PlayerMotor>();
        if (Camera.main) followCamera = Camera.main.GetComponent<ThirdPersonCamera>();
    }

    void Update()
    {
        if (!rider) return;
        if (!mounted && Vector3.Distance(rider.position, transform.position) < 3f &&
            (Input.GetKeyDown(KeyCode.E) || TouchInputState.RideRequested))
        {
            TouchInputState.RideRequested = false;
            Mount();
        }
        if (!mounted) return;

        if (Input.GetKeyDown(KeyCode.E) || TouchInputState.RideRequested)
        {
            TouchInputState.RideRequested = false;
            Dismount();
            return;
        }

        Vector2 move = TouchInputState.Move.sqrMagnitude > 0.01f
            ? TouchInputState.Move
            : new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        speed = Mathf.MoveTowards(speed, move.y * maxSpeed, acceleration * Time.deltaTime);
        transform.Rotate(Vector3.up, move.x * turnSpeed * Mathf.Clamp01(Mathf.Abs(speed) / 5f) * Time.deltaTime);
        Vector3 motion = transform.forward * speed + Vector3.down * 3f;
        bikeCollider.Move(motion * Time.deltaTime);
        transform.position = new Vector3(transform.position.x, 0.65f, transform.position.z);
        if (playerMotor) rider.position = transform.position + Vector3.up * 0.85f;
        if (rider) rider.rotation = transform.rotation;
    }

    void Mount()
    {
        mounted = true;
        if (playerMotor) playerMotor.enabled = false;
        rider.position = transform.position + Vector3.up * 0.85f;
        rider.rotation = transform.rotation;
        if (followCamera) followCamera.target = transform;
    }

    void Dismount()
    {
        mounted = false;
        speed = 0f;
        rider.position = transform.position + transform.right * 1.5f + Vector3.up;
        if (playerMotor) playerMotor.enabled = true;
        if (followCamera) followCamera.target = rider;
    }
}
