using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Touch joystick used by the mobile SOC walkthrough.</summary>
public sealed class OperationsRoomVirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform handle;
    [Range(0f, 0.4f)] public float deadZone = 0.08f;

    RectTransform joystickRect;
    public Vector2 Value { get; private set; }

    void Awake()
    {
        joystickRect = transform as RectTransform;
        ResetStick();
    }

    public void OnPointerDown(PointerEventData eventData) => UpdateStick(eventData);
    public void OnDrag(PointerEventData eventData) => UpdateStick(eventData);

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetStick();
    }

    public void ResetStick()
    {
        Value = Vector2.zero;
        if (handle != null)
            handle.anchoredPosition = Vector2.zero;
    }

    void UpdateStick(PointerEventData eventData)
    {
        if (joystickRect == null)
            joystickRect = transform as RectTransform;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                joystickRect, eventData.position, eventData.pressEventCamera, out var localPoint))
            return;

        var radius = Mathf.Min(joystickRect.rect.width, joystickRect.rect.height) * 0.38f;
        if (radius <= 0f)
            return;

        Value = Vector2.ClampMagnitude(localPoint / radius, 1f);
        if (Value.magnitude < deadZone)
            Value = Vector2.zero;
        if (handle != null)
            handle.anchoredPosition = Value * radius;
    }
}
