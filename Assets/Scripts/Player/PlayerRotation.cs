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

    private InputAction lookAction;
    private InputAction recenterAction;
    private InputAction toggleCursorAction;
    private InputAction lockCursorAction;

    private void Awake()
    {
        lookAction = PlayerControls.Instance.Player.Look;
        recenterAction = PlayerControls.Instance.Player.Recenter;
        toggleCursorAction = PlayerControls.Instance.Player.ToggleCursor;
        lockCursorAction = PlayerControls.Instance.Player.LockCursor;
    }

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

    private void OnEnable()
    {
        lookAction?.Enable();

        if (recenterAction != null)
        {
            recenterAction.performed += OnRecenter;
            recenterAction.Enable();
        }

#if UNITY_EDITOR || UNITY_STANDALONE
        if (toggleCursorAction != null)
        {
            toggleCursorAction.performed += OnToggleCursor;
            toggleCursorAction.Enable();
        }

        if (lockCursorAction != null)
        {
            lockCursorAction.performed += OnLockCursor;
            lockCursorAction.Enable();
        }
#endif
    }

    private void OnDisable()
    {
        lookAction?.Disable();

        if (recenterAction != null)
            recenterAction.performed -= OnRecenter;

#if UNITY_EDITOR || UNITY_STANDALONE
        if (toggleCursorAction != null)
            toggleCursorAction.performed -= OnToggleCursor;

        if (lockCursorAction != null)
            lockCursorAction.performed -= OnLockCursor;
#endif
    }

    private void LateUpdate()
    {
        if (lookAction == null) return;

        Vector2 lookInput = lookAction.ReadValue<Vector2>();
        InputDevice device = lookAction.activeControl != null ? lookAction.activeControl.device : null;

        if (device is Gamepad || device is Joystick)
        {
            if (useSnapTurn)
            {
                HandleSnapTurn(lookInput.x);
            }
            else if (lookInput.sqrMagnitude > 0.01f)
            {
                ApplyRotation(
                    lookInput.x * gamepadSensitivity * Time.deltaTime,
                    lookInput.y * gamepadSensitivity * Time.deltaTime
                );
            }
        }
#if UNITY_EDITOR || UNITY_STANDALONE
        else if (Cursor.lockState == CursorLockMode.Locked)
        {
            ApplyRotation(lookInput.x * mouseSensitivity, lookInput.y * mouseSensitivity);
        }
#endif
    }

    private void OnRecenter(InputAction.CallbackContext ctx)
    {
        ResetView();
    }

#if UNITY_EDITOR || UNITY_STANDALONE
    private void OnToggleCursor(InputAction.CallbackContext ctx)
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnLockCursor(InputAction.CallbackContext ctx)
    {
        if (Cursor.lockState != CursorLockMode.None) return;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
#endif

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
