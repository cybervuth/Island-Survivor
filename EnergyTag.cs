using UnityEngine;

// A colorful arcade-style tag orb; deliberately not modeled on a real weapon.
public class EnergyTag : MonoBehaviour
{
    public float speed = 22f;
    public float lifetime = 2.5f;
    public float tagPoints = 25f;
    public Transform owner;

    void Start() { Destroy(gameObject, lifetime); }

    void Update() { transform.position += transform.forward * speed * Time.deltaTime; }

    void OnTriggerEnter(Collider other)
    {
        if (owner != null && (other.transform == owner || other.transform.IsChildOf(owner))) return;
        Health health = other.GetComponentInParent<Health>();
        if (health != null && (owner == null || health.transform != owner))
        {
            health.ApplyTag(tagPoints);
            Destroy(gameObject);
        }
        else if (!other.isTrigger) Destroy(gameObject);
    }
}
