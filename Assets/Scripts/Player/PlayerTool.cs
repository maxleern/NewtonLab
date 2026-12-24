using UnityEngine;
using UnityEngine.InputSystem;

/// Interaction tool used by PlayerPawn to command a Holder through swappable Controller implementations
/// (HandController and RaycastController).
public class PlayerTool : MonoBehaviour
{
    [Header("References (auto-found if empty)")]
    [SerializeField] private Holder holder;

    [Header("Controllers (auto-found or added if empty)")]
    [SerializeField] private HandController handController;
    [SerializeField] private RaycastController raycastController;

    private Controller activeController;
    private PlayerControlMode mode = PlayerControlMode.Hand;
    private bool modeInitialized;

    private InputAction grabAction;     // 1st button -> Select / Grab
    private InputAction releaseAction;  // 2nd button -> Release

    public PlayerControlMode Mode => mode;
    public Holder Holder => holder;
    public Controller ActiveController => activeController;
    public HandController HandController => handController;
    public RaycastController RaycastController => raycastController;

    private void Awake()
    {
        if (holder == null)
            holder = GetComponentInParent<Holder>();
        if (holder == null)
            holder = GetComponentInChildren<Holder>(true);

        EnsureControllers();

        grabAction = new InputAction("Grab", InputActionType.Button);
        grabAction.AddBinding("<Keyboard>/e");
        grabAction.AddBinding("<Gamepad>/buttonSouth");

        releaseAction = new InputAction("Release", InputActionType.Button);
        releaseAction.AddBinding("<Keyboard>/q");
        releaseAction.AddBinding("<Gamepad>/buttonEast");
    }

    private void Start()
    {
        if (!modeInitialized)
            ApplyMode(mode);
    }

    private void OnEnable()
    {
        grabAction.performed += OnGrabPressed;
        releaseAction.performed += OnReleasePressed;
        grabAction.Enable();
        releaseAction.Enable();

        if (activeController != null)
            activeController.Activate();
    }

    private void OnDisable()
    {
        grabAction.performed -= OnGrabPressed;
        releaseAction.performed -= OnReleasePressed;
        grabAction.Disable();
        releaseAction.Disable();

        if (activeController != null)
            activeController.Deactivate();
    }

    private void OnDestroy()
    {
        grabAction.Dispose();
        releaseAction.Dispose();
    }

    public void SetMode(PlayerControlMode newMode)
    {
        mode = newMode;
        modeInitialized = true;
        ApplyMode(mode);
    }

    public void SwitchController(Controller nextController)
    {
        if (nextController == null) return;

        if (holder != null)
            nextController.SetHolder(holder);

        if (activeController != null && activeController != nextController)
            activeController.Deactivate();

        activeController = nextController;
        modeInitialized = true;

        if (nextController == handController)
            mode = PlayerControlMode.Hand;
        else if (nextController == raycastController)
            mode = PlayerControlMode.CameraRaycast;

        if (enabled)
            activeController.Activate();
        else
            activeController.Deactivate();
    }

    public void SetHolder(Holder targetHolder)
    {
        if (targetHolder == null || targetHolder == holder) return;
        holder = targetHolder;

        if (handController != null)
            handController.SetHolder(holder);
        if (raycastController != null)
            raycastController.SetHolder(holder);
    }

    public void SetHand(Transform holdPoint, Collider triggerCollider = null)
    {
        EnsureControllers();
        handController.SetHand(holdPoint, triggerCollider);
    }

    public void SetRayOrigin(Transform origin)
    {
        EnsureControllers();
        raycastController.SetRayOrigin(origin);
    }

    private void EnsureControllers()
    {
        if (handController == null)
            handController = GetComponentInChildren<HandController>(true);
        if (handController == null)
            handController = gameObject.AddComponent<HandController>();

        if (raycastController == null)
            raycastController = GetComponentInChildren<RaycastController>(true);
        if (raycastController == null)
            raycastController = gameObject.AddComponent<RaycastController>();

        if (holder != null)
        {
            handController.SetHolder(holder);
            raycastController.SetHolder(holder);
        }

        if (activeController == null)
        {
            handController.Deactivate();
            raycastController.Deactivate();
        }
    }

    private void ApplyMode(PlayerControlMode targetMode)
    {
        EnsureControllers();

        Controller next = targetMode == PlayerControlMode.Hand
            ? (Controller)handController
            : raycastController;

        if (next != null)
            SwitchController(next);
    }

    private void OnGrabPressed(InputAction.CallbackContext ctx)
    {
        activeController?.TryGrab();
    }

    private void OnReleasePressed(InputAction.CallbackContext ctx)
    {
        activeController?.Release();
    }
}
