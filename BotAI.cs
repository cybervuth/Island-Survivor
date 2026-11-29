using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class BotAI : MonoBehaviour
{
    public Transform target;
    public float wanderRadius = 12f;
    public float moveSpeed = 2.2f;
    public float tagRange = 9f;
    public float tagCooldown = 2.2f;
    CharacterController controller;
    Vector3 destination;
    float nextTag;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        PickDestination();
    }

    void Update()
    {
        if (target == null) return;
        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0;
        if (toTarget.magnitude < tagRange)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(toTarget), 5f * Time.deltaTime);
            if (Time.time >= nextTag)
            {
                nextTag = Time.time + tagCooldown;
                Health playerHealth = target.GetComponent<Health>();
                if (playerHealth != null) playerHealth.ApplyTag(8f);
            }
            return;
        }

        Vector3 toPoint = destination - transform.position;
        toPoint.y = 0;
        if (toPoint.magnitude < 1.5f) PickDestination();
        else
        {
            Vector3 dir = toPoint.normalized;
            controller.Move(dir * moveSpeed * Time.deltaTime + Vector3.down * 9f * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 4f * Time.deltaTime);
        }
    }

    void PickDestination()
    {
        Vector2 p = Random.insideUnitCircle * wanderRadius;
        destination = transform.position + new Vector3(p.x, 0, p.y);
    }
}
