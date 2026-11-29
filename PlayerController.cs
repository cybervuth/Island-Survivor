using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5.5f;
    public float jumpHeight = 1.5f;
    public float gravity = -22f;
    public Transform cameraTransform;
    CharacterController controller;
    Vector2 mobileMove;
    float verticalVelocity;
    float yaw;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        yaw = transform.eulerAngles.y;
    }

    void Update()
    {
        Vector2 input = mobileMove;
        if (Mathf.Abs(input.x) < 0.01f && Mathf.Abs(input.y) < 0.01f)
            input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        if (cameraTransform != null)
        {
            Vector3 forward = cameraTransform.forward; forward.y = 0; forward.Normalize();
            Vector3 right = cameraTransform.right; right.y = 0; right.Normalize();
            Vector3 move = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);
            controller.Move(move * moveSpeed * Time.deltaTime);
        }
        else
        {
            Vector3 move = new Vector3(input.x, 0, input.y);
            controller.Move(move * moveSpeed * Time.deltaTime);
        }

        if (controller.isGrounded && verticalVelocity < 0) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);
    }

    public void SetMoveInput(Vector2 value) { mobileMove = Vector2.ClampMagnitude(value, 1f); }

    public void Jump()
    {
        if (controller.isGrounded) verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }
}
