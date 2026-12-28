using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum PlayerControlMode
{
    Hand,
    CameraRaycast
}

/// Coordinates whether the player interacts via the movable Hand or a camera raycast,
/// delegating Holder interaction commands to PlayerTool.
public class PlayerPawn : MonoBehaviour
{
    [Header("Control Mode")]
    [SerializeField] private PlayerControlMode controlMode = PlayerControlMode.Hand;
    [Tooltip("If enabled, press Tab (or Gamepad North) to toggle between Hand and CameraRaycast.")]
    [SerializeField] private bool allowModeToggle = true;

    [Header("References (auto-found if empty)")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private HandMover handMover;
    [SerializeField] private Holder holder;
    [SerializeField] private PlayerTool playerTool;
    [Tooltip("Optional visual GameObject for the hand. If empty, Renderers under HandMover are toggled instead so Holder stays active.")]
    [SerializeField] private GameObject handVisual;

    private Renderer[] handRenderers;
    private InputAction toggleModeAction;
    private PlayerControlMode appliedMode;
    private bool hasStarted;

    public PlayerControlMode ControlMode => controlMode;
    public bool IsUsingHand => controlMode == PlayerControlMode.Hand;

    public event Action<PlayerControlMode> ControlModeChanged;

    private void Awake()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (handMover == null)
            handMover = GetComponentInChildren<HandMover>(true);

        if (holder == null)
            holder = GetComponentInChildren<Holder>(true);

        if (playerTool == null)
            playerTool = GetComponentInChildren<PlayerTool>(true);

        if (handVisual == null && handMover != null)
            handRenderers = handMover.GetComponentsInChildren<Renderer>(true);

        toggleModeAction = PlayerControls.Instance.Player.ToggleMode;
    }

    private void Start()
    {
        hasStarted = true;
        ApplyControlMode(controlMode, notify: false);
    }

    private void OnEnable()
    {
        if (toggleModeAction == null)
            toggleModeAction = PlayerControls.Instance.Player.ToggleMode;

        if (toggleModeAction != null)
        {
            toggleModeAction.performed += OnToggleModePressed;
            toggleModeAction.Enable();
        }
    }

    private void OnDisable()
    {
        if (toggleModeAction != null)
        {
            toggleModeAction.performed -= OnToggleModePressed;
            toggleModeAction.Disable();
        }
    }

    private void Update()
    {
        if (hasStarted && appliedMode != controlMode)
            ApplyControlMode(controlMode, notify: true);
    }

    private void OnToggleModePressed(InputAction.CallbackContext ctx)
    {
        if (!allowModeToggle) return;
        ToggleControlMode();
    }

    public void ToggleControlMode()
    {
        SetControlMode(controlMode == PlayerControlMode.Hand
            ? PlayerControlMode.CameraRaycast
            : PlayerControlMode.Hand);
    }

    public void SetControlMode(PlayerControlMode mode)
    {
        controlMode = mode;
        if (hasStarted && appliedMode != controlMode)
            ApplyControlMode(controlMode, notify: true);
    }

    private void ApplyControlMode(PlayerControlMode mode, bool notify)
    {
        bool useHand = (mode == PlayerControlMode.Hand);
        appliedMode = mode;

        if (handMover != null)
            handMover.enabled = useHand;

        if (handVisual != null)
        {
            handVisual.SetActive(useHand);
        }
        else if (handRenderers != null)
        {
            for (int i = 0; i < handRenderers.Length; i++)
            {
                if (handRenderers[i] != null)
                    handRenderers[i].enabled = useHand;
            }
        }

        if (playerTool != null)
        {
            if (holder != null)
                playerTool.SetHolder(holder);

            if (handMover != null)
                playerTool.SetHand(handMover.transform, handMover.GetComponent<Collider>());

            if (cameraTransform != null)
                playerTool.SetRayOrigin(cameraTransform);

            playerTool.SetMode(mode);
        }
        else
        {
            Debug.LogWarning("PlayerPawn has no PlayerTool assigned or found in children.", this);
        }

        if (notify)
            ControlModeChanged?.Invoke(mode);
    }
}