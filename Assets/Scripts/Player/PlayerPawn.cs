using System;
using UnityEngine;
using UnityEngine.InputSystem;
#if UNITY_EDITOR
using UnityEditor;
#endif

public enum PlayerControlMode
{
    Hand,
    CameraRaycast
}

/// Coordinates whether the player interacts via the movable Hand or a camera raycast,
/// activating the corresponding HandController or RaycastController.
[ExecuteAlways]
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
    [Tooltip("Optional visual GameObject for the hand. If empty, Renderers under HandMover are toggled instead so Holder stays active.")]
    [SerializeField] private GameObject handVisual;

    [Header("Controllers (auto-found or added if empty)")]
    [SerializeField] private HandController handController;
    [SerializeField] private RaycastController raycastController;

    private Renderer[] handRenderers;
    private InputAction toggleModeAction;
    private Controller activeController;
    private PlayerControlMode appliedMode;
    private bool hasAppliedMode;
    private bool hasStarted;
    private bool isToggleSubscribed;

    public PlayerControlMode ControlMode => controlMode;
    public bool IsUsingHand => controlMode == PlayerControlMode.Hand;
    public Holder Holder => holder;
    public Controller ActiveController => activeController;
    public HandController HandController => handController;
    public RaycastController RaycastController => raycastController;

    public event Action<PlayerControlMode> ControlModeChanged;

    private void Awake()
    {
        ResolveReferences();

        if (Application.isPlaying)
            TryResolveToggleAction();
    }

    private void Start()
    {
        hasStarted = true;

        if (Application.isPlaying)
            SubscribeToToggleMode();

        ApplyControlMode(controlMode, notify: false);
    }

    private void OnEnable()
    {
        if (Application.isPlaying)
            SubscribeToToggleMode();

        if (hasStarted && activeController != null)
            activeController.Activate();
    }

    private void OnDisable()
    {
        UnsubscribeFromToggleMode();

        if (activeController != null)
            activeController.Deactivate();
    }

    private void Update()
    {
        if ((hasStarted || !Application.isPlaying) && (!hasAppliedMode || appliedMode != controlMode))
            ApplyControlMode(controlMode, notify: Application.isPlaying);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (Application.isPlaying) return;

        EditorApplication.delayCall -= ApplyEditorControlMode;
        EditorApplication.delayCall += ApplyEditorControlMode;
    }

    private void ApplyEditorControlMode()
    {
        if (this == null || Application.isPlaying) return;

        ResolveReferences();
        hasAppliedMode = false;
        SetControlMode(controlMode);
    }
#endif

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
        if ((hasStarted || !Application.isPlaying) && (!hasAppliedMode || appliedMode != controlMode))
            ApplyControlMode(controlMode, notify: Application.isPlaying);
    }

    private void ResolveReferences()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (handMover == null)
            handMover = GetComponentInChildren<HandMover>(true);

        if (holder == null)
            holder = GetComponentInChildren<Holder>(true);

        if (handVisual == null && handMover != null)
            handRenderers = handMover.GetComponentsInChildren<Renderer>(true);

        EnsureControllers();
    }

    private void EnsureControllers()
    {
        if (handController == null)
            handController = GetComponentInChildren<HandController>(true);
        if (handController == null && Application.isPlaying)
            handController = gameObject.AddComponent<HandController>();

        if (raycastController == null)
            raycastController = GetComponentInChildren<RaycastController>(true);
        if (raycastController == null && Application.isPlaying)
            raycastController = gameObject.AddComponent<RaycastController>();
    }

    private InputAction TryResolveToggleAction()
    {
        if (toggleModeAction == null && PlayerControls.Instance != null)
            toggleModeAction = PlayerControls.Instance.Player.ToggleMode;

        return toggleModeAction;
    }

    private void SubscribeToToggleMode()
    {
        if (isToggleSubscribed) return;

        InputAction action = TryResolveToggleAction();
        if (action == null) return;

        action.performed += OnToggleModePressed;
        action.Enable();
        isToggleSubscribed = true;
    }

    private void UnsubscribeFromToggleMode()
    {
        if (!isToggleSubscribed || toggleModeAction == null) return;

        toggleModeAction.performed -= OnToggleModePressed;
        isToggleSubscribed = false;
    }

    private void ApplyControlMode(PlayerControlMode mode, bool notify)
    {
        bool useHand = (mode == PlayerControlMode.Hand);
        appliedMode = mode;
        hasAppliedMode = true;

        ResolveReferences();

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

        if (holder != null)
        {
            if (handController != null)
                handController.SetHolder(holder);
            if (raycastController != null)
                raycastController.SetHolder(holder);
        }

        if (handMover != null && handController != null)
            handController.SetHand(handMover.transform, handMover.GetComponent<Collider>());

        if (cameraTransform != null && raycastController != null)
            raycastController.SetRayOrigin(cameraTransform);

        Controller nextController = useHand ? (Controller)handController : raycastController;
        SwitchController(nextController);

        if (notify)
            ControlModeChanged?.Invoke(mode);
    }

    private void SwitchController(Controller nextController)
    {
        if (handController != null && handController != nextController)
            handController.Deactivate();

        if (raycastController != null && raycastController != nextController)
            raycastController.Deactivate();

        activeController = nextController;

        if (activeController == null) return;

        if (enabled)
            activeController.Activate();
        else
            activeController.Deactivate();
    }
}