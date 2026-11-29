using UnityEngine;

public class SupplyPickup : MonoBehaviour
{
    public float restoreAmount = 30f;
    public float spinSpeed = 65f;

    void Update() { transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World); }

    void OnTriggerEnter(Collider other)
    {
        Health health = other.GetComponentInParent<Health>();
        if (health != null && health.isPlayer)
        {
            health.Restore(restoreAmount);
            Destroy(gameObject);
        }
    }
}
