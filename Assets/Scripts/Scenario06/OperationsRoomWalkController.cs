using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>First-person movement for the 3D incident response room.</summary>
public sealed class OperationsRoomWalkController : MonoBehaviour
{
    public float walkSpeed = 2.5f;
    public float lookSensitivity = 0.12f;
    public float stepDistance = 0.55f;
    public float workstationInteractDistance = 4.2f;

    float yaw;
    float pitch;
    int activeTouchId = -1;
    Vector2 previousTouchPosition;
    OperationsRoomVirtualJoystick virtualJoystick;
    CharacterController characterController;
    Camera viewCamera;
    IncidentWorkstationScreen focusedScreen;

    void Awake()
    {
        var angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
        virtualJoystick = FindFirstObjectByType<OperationsRoomVirtualJoystick>();
        characterController = GetComponent<CharacterController>();
        viewCamera = GetComponent<Camera>();
    }

    void Update()
    {
        if (IncidentAppUI.SpatialConsoleIsOpen)
        {
            if (virtualJoystick != null)
                virtualJoystick.ResetStick();
            activeTouchId = -1;
            return;
        }

        ReadKeyboard();
        if (IncidentAppUI.SpatialConsoleIsOpen)
            return;
        ReadGamepad();
        if (IncidentAppUI.SpatialConsoleIsOpen)
            return;
        ReadJoystick();
        ReadMouseLook();
        ReadTouchLook();
        UpdateWorkstationFocus();
        ReadInteractionInput();
    }

    void ReadKeyboard()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        var move = Vector2.zero;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) move.y += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) move.y -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) move.x += 1f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) move.x -= 1f;
        if (move.sqrMagnitude > 1f)
            move.Normalize();
        if (move.sqrMagnitude > 0f)
            Move(move, walkSpeed * Time.deltaTime);

        if (keyboard.eKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame)
            InteractFocusedTarget();
    }

    void ReadGamepad()
    {
        var gamepad = Gamepad.current;
        if (gamepad == null)
            return;

        var move = gamepad.leftStick.ReadValue();
        if (move.sqrMagnitude > 0.01f)
            Move(move, walkSpeed * Time.deltaTime);

        var look = gamepad.rightStick.ReadValue();
        if (look.sqrMagnitude > 0.01f)
            Rotate(look * (300f * Time.deltaTime));

        // North is Triangle on PlayStation controllers; South (Cross) is an alternate confirm.
        if (gamepad.buttonNorth.wasPressedThisFrame || gamepad.buttonSouth.wasPressedThisFrame)
            InteractFocusedTarget();
    }

    void InteractFocusedTarget()
    {
        if (focusedScreen != null)
            focusedScreen.Interact();
        else if (IncidentAppUI.SpatialInstance != null)
            IncidentAppUI.SpatialInstance.OpenWorkstationConsole(-1);
    }

    void ReadJoystick()
    {
        if (virtualJoystick == null)
            virtualJoystick = FindFirstObjectByType<OperationsRoomVirtualJoystick>();
        if (virtualJoystick != null && virtualJoystick.Value.sqrMagnitude > 0f)
            Move(virtualJoystick.Value, walkSpeed * Time.deltaTime);
    }

    void ReadMouseLook()
    {
        var mouse = Mouse.current;
        if (mouse != null && mouse.rightButton.isPressed && !IsPointerOverUI())
            Rotate(mouse.delta.ReadValue());
    }

    void ReadTouchLook()
    {
        var touchscreen = Touchscreen.current;
        if (touchscreen == null)
            return;

        foreach (var touch in touchscreen.touches)
        {
            var id = touch.touchId.ReadValue();
            var position = touch.position.ReadValue();
            var insideLookArea = position.x > Screen.width * 0.52f &&
                                 position.y > Screen.height * 0.36f &&
                                 position.y < Screen.height * 0.92f;

            if (touch.press.wasPressedThisFrame && insideLookArea && !IsPointerOverUI(id))
            {
                activeTouchId = id;
                previousTouchPosition = position;
            }

            if (id == activeTouchId && touch.press.isPressed &&
                touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Moved)
            {
                Rotate(position - previousTouchPosition);
                previousTouchPosition = position;
            }

            if (id == activeTouchId && (touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Ended ||
                                         touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Canceled))
                activeTouchId = -1;
        }
    }

    void UpdateWorkstationFocus()
    {
        if (viewCamera == null)
            viewCamera = GetComponent<Camera>();

        IncidentWorkstationScreen nextTarget = null;
        if (viewCamera != null && Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward,
                out var hit, workstationInteractDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            nextTarget = hit.collider.GetComponentInParent<IncidentWorkstationScreen>();

        if (focusedScreen == nextTarget)
        {
            if (IncidentAppUI.SpatialInstance != null)
                IncidentAppUI.SpatialInstance.SetFocusedWorkstation(
                    focusedScreen != null ? focusedScreen.incidentIndex : -1,
                    focusedScreen != null ? focusedScreen.interactionPrompt : null);
            return;
        }

        if (focusedScreen != null)
            focusedScreen.SetFocused(false);
        focusedScreen = nextTarget;
        if (focusedScreen != null)
            focusedScreen.SetFocused(true);
        if (IncidentAppUI.SpatialInstance != null)
            IncidentAppUI.SpatialInstance.SetFocusedWorkstation(
                focusedScreen != null ? focusedScreen.incidentIndex : -1,
                focusedScreen != null ? focusedScreen.interactionPrompt : null);
    }

    void ReadInteractionInput()
    {
        var mouse = Mouse.current;
        if (focusedScreen != null && mouse != null && mouse.leftButton.wasPressedThisFrame && !IsPointerOverUI())
            focusedScreen.Interact();
    }

    static bool IsPointerOverUI(int pointerId = -1)
    {
        var eventSystem = EventSystem.current;
        return eventSystem != null && eventSystem.IsPointerOverGameObject(pointerId);
    }

    void Rotate(Vector2 delta)
    {
        yaw += delta.x * lookSensitivity;
        pitch = Mathf.Clamp(pitch - delta.y * lookSensitivity, -28f, 28f);
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    void Move(Vector2 direction, float distance)
    {
        if (direction.sqrMagnitude > 1f)
            direction.Normalize();
        var flatForward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        var flatRight = Vector3.ProjectOnPlane(transform.right, Vector3.up).normalized;
        var next = transform.position + (flatForward * direction.y + flatRight * direction.x) * distance;
        next.x = Mathf.Clamp(next.x, -5.55f, 5.55f);
        next.z = Mathf.Clamp(next.z, -4.30f, 4.25f);
        next.y = transform.position.y;
        if (characterController != null && characterController.enabled)
            characterController.Move(next - transform.position);
        else
            transform.position = next;
    }

    public void StepForward() => Move(Vector2.up, stepDistance);
    public void StepBackward() => Move(Vector2.down, stepDistance);
    public void StepLeft() => Move(Vector2.left, stepDistance);
    public void StepRight() => Move(Vector2.right, stepDistance);
}
