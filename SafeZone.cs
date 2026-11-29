using UnityEngine;

public class SafeZone : MonoBehaviour
{
    public Transform center;
    public float startRadius = 75f;
    public float endRadius = 12f;
    public float shrinkDuration = 240f;
    public float outsideTagPerSecond = 4f;
    public float CurrentRadius { get; private set; }
    float elapsed;

    void Start() { CurrentRadius = startRadius; }

    void Update()
    {
        elapsed += Time.deltaTime;
        CurrentRadius = Mathf.Lerp(startRadius, endRadius, Mathf.Clamp01(elapsed / shrinkDuration));
        if (center == null) return;

        Health[] actors = FindObjectsOfType<Health>();
        foreach (Health actor in actors)
        {
            if (actor.currentHealth > 0 &&
                Vector3.Distance(actor.transform.position, center.position) > CurrentRadius)
                actor.ApplyTag(outsideTagPerSecond * Time.deltaTime);
        }
        transform.localScale = new Vector3(CurrentRadius * 2f, 0.15f, CurrentRadius * 2f);
    }
}
