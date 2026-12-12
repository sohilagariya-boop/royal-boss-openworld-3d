using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController3D : MonoBehaviour
{
    [Header("Movement Tuning")]
    public float walkSpeed = 6f;
    public float sprintSpeed = 10.5f;
    public float jumpHeight = 1.6f;
    public float gravity = -22f;
    public float turnSmoothTime = 0.1f;

    [Header("Optional UI / Mobile Input")]
    public Vector2 mobileMoveInput;
    public bool isSprinting = false;

    private CharacterController controller;
    private Vector3 velocity;
    private float turnSmoothVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        bool isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        float horiz = Mathf.Abs(mobileMoveInput.x) > 0.01f ? mobileMoveInput.x : Input.GetAxisRaw("Horizontal");
        float vert = Mathf.Abs(mobileMoveInput.y) > 0.01f ? mobileMoveInput.y : Input.GetAxisRaw("Vertical");

        Vector3 inputDir = new Vector3(horiz, 0f, vert).normalized;
        float speed = isSprinting ? sprintSpeed : walkSpeed;

        if (inputDir.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            controller.Move(moveDir.normalized * speed * Time.deltaTime);
        }

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    public void SetMobileMove(Vector2 input) => mobileMoveInput = Vector2.ClampMagnitude(input, 1f);
    public void SetSprint(bool sprinting) => isSprinting = sprinting;

    public void TriggerJump()
    {
        if (controller != null && controller.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }
}
