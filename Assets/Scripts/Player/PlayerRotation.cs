using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class PlayerRotation : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Assign the Main Camera Transform here (optional for TrackedPoseDriver toggle)")]
    [SerializeField] private Transform cameraTransform;

    [Header("Sensitivity Settings")]
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float gamepadSensitivity = 120f;
    [SerializeField] private float verticalClamp = 85f;

    [Header("VR Comfort Options (Optional)")]
    [Tooltip("If enabled, the right analog stick rotates in discrete angles instead of smooth turning")]
    [SerializeField] private bool useSnapTurn = false;
    [SerializeField] private float snapAngle = 45f;

    private float xRotation = 0f;
    private float yRotation = 0f;
    private float initialYaw = 0f;
    private bool canSnap = true;

    private void Start()
    {
        // Save starting angles
        initialYaw = transform.eulerAngles.y;
        yRotation = initialYaw;
        xRotation = 0f;

        // Automatically toggle Tracked Pose Driver based on target platform (PC Editor vs Mobile VR)
        if (cameraTransform != null && cameraTransform.TryGetComponent(out TrackedPoseDriver poseDriver))
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            poseDriver.enabled = false;
#else
            poseDriver.enabled = true;
#endif
        }

#if UNITY_EDITOR || UNITY_STANDALONE
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
#endif
    }

    private void LateUpdate()
    {
        // 1. Mouse Look (PC / Editor only)
#if UNITY_EDITOR || UNITY_STANDALONE
        if (Mouse.current != null && Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            ApplyRotation(mouseDelta.x * mouseSensitivity, mouseDelta.y * mouseSensitivity);
        }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState == CursorLockMode.None)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // Press R on keyboard to recenter view
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            ResetView();
        }
#endif

        // 2. Bluetooth Gamepad Rotation & Recenter
        if (Gamepad.current != null)
        {
            Vector2 stickInput = Gamepad.current.rightStick.ReadValue();

            if (useSnapTurn)
            {
                HandleSnapTurn(stickInput.x);
            }
            else if (stickInput.sqrMagnitude > 0.01f)
            {
                ApplyRotation(
                    stickInput.x * gamepadSensitivity * Time.deltaTime,
                    stickInput.y * gamepadSensitivity * Time.deltaTime
                );
            }

            // Press Right Stick (R3) on Bluetooth controller to recenter view
            if (Gamepad.current.rightStickButton.wasPressedThisFrame)
            {
                ResetView();
            }
        }
    }

    private void ApplyRotation(float yaw, float pitch)
    {
        // Update both horizontal (Y) and vertical (X) on the Player itself
        yRotation += yaw;
        xRotation -= pitch;
        xRotation = Mathf.Clamp(xRotation, -verticalClamp, verticalClamp);

        // Apply directly to the Player's transform
        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }

    private void HandleSnapTurn(float horizontalInput)
    {
        if (Mathf.Abs(horizontalInput) > 0.7f && canSnap)
        {
            float direction = Mathf.Sign(horizontalInput);
            yRotation += direction * snapAngle;
            transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
            canSnap = false;
        }
        else if (Mathf.Abs(horizontalInput) < 0.2f)
        {
            canSnap = true;
        }
    }

    public void ResetView()
    {
        // Reset both horizontal and vertical rotation to forward horizon
        yRotation = initialYaw;
        xRotation = 0f;
        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }
}