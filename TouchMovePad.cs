using UnityEngine;
using UnityEngine.EventSystems;

// Attach to a UI Image. Drag within the pad to move; release to stop.
public class TouchMovePad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public PlayerController player;
    public float radius = 65f;
    RectTransform rect;

    void Awake() { rect = transform as RectTransform; }
    public void OnPointerDown(PointerEventData e) { OnDrag(e); }
    public void OnDrag(PointerEventData e)
    {
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, e.position, e.pressEventCamera, out local);
        Vector2 normalized = Vector2.ClampMagnitude(local / Mathf.Max(1f, radius), 1f);
        if (player != null) player.SetMoveInput(normalized);
    }
    public void OnPointerUp(PointerEventData e)
    {
        if (player != null) player.SetMoveInput(Vector2.zero);
    }
}
