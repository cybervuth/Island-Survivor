using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 3.2f, -5.5f);
    public float sensitivity = 2.2f;
    public float followSmooth = 12f;
    float yaw;
    float pitch = 12f;
    Vector2 lookInput;

    void Start()
    {
        if (target != null) yaw = target.eulerAngles.y;
    }

    void LateUpdate()
    {
        if (target == null) return;

        if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * sensitivity * 3f;
            pitch -= Input.GetAxis("Mouse Y") * sensitivity * 2f;
        }
        yaw += lookInput.x * sensitivity * Time.deltaTime * 80f;
        pitch -= lookInput.y * sensitivity * Time.deltaTime * 55f;
        pitch = Mathf.Clamp(pitch, -5f, 55f);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 desired = target.position + rotation * offset;
        transform.position = Vector3.Lerp(transform.position, desired, followSmooth * Time.deltaTime);
        transform.rotation = Quaternion.LookRotation(target.position + Vector3.up * 1.2f - transform.position);
    }

    public void SetLookInput(Vector2 value) { lookInput = value; }
}
