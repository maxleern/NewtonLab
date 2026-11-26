using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class PlayerRotation : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Assign the Main Camera Transform here")]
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
    private float initialYaw = 0f;
    private bool canSnap = true;

    private void Start()
    {
        // Save the starting horizontal angle so we can reset to it later
        initialYaw = transform.eulerAngles.y;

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
        // Rotate player body horizontally around the Y-axis
        transform.Rotate(Vector3.up * yaw);

        // Rotate camera vertically around the X-axis
        if (cameraTransform != null)
        {
            xRotation -= pitch;
            xRotation = Mathf.Clamp(xRotation, -verticalClamp, verticalClamp);
            cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }
    }

    private void HandleSnapTurn(float horizontalInput)
    {
        if (Mathf.Abs(horizontalInput) > 0.7f && canSnap)
        {
            float direction = Mathf.Sign(horizontalInput);
            transform.Rotate(Vector3.up * (direction * snapAngle));
            canSnap = false;
        }
        else if (Mathf.Abs(horizontalInput) < 0.2f)
        {
            canSnap = true;
        }
    }

    public void ResetView()
    {
        // Reset horizontal body rotation to initial lab forward direction
        Vector3 currentEuler = transform.eulerAngles;
        transform.eulerAngles = new Vector3(currentEuler.x, initialYaw, currentEuler.z);

        // Reset vertical camera pitch to level horizon
        xRotation = 0f;
        if (cameraTransform != null)
        {
            cameraTransform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        }
    }
}