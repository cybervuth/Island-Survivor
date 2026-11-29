using UnityEngine;

public class Blaster : MonoBehaviour
{
    public Camera aimCamera;
    public Transform spawnPoint;
    public EnergyTag tagPrefab;
    public float cooldown = 0.35f;
    float nextAllowed;

    public void TryFire()
    {
        if (Time.time < nextAllowed) return;
        nextAllowed = Time.time + cooldown;

        Vector3 origin = spawnPoint != null ? spawnPoint.position :
            (aimCamera != null ? aimCamera.transform.position + aimCamera.transform.forward * 0.8f : transform.position + transform.forward);
        Vector3 direction = aimCamera != null ? aimCamera.transform.forward : transform.forward;

        GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        orb.name = "Energy Tag";
        orb.transform.position = origin;
        orb.transform.localScale = Vector3.one * 0.22f;
        Collider col = orb.GetComponent<Collider>();
        col.isTrigger = true;
        Rigidbody rb = orb.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        EnergyTag tag = orb.AddComponent<EnergyTag>();
        tag.owner = transform.root;
        orb.GetComponent<Renderer>().material.color = new Color(0.2f, 0.85f, 1f);
        orb.transform.rotation = Quaternion.LookRotation(direction);
    }
}
