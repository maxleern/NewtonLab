using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// Singleton responsible for holding and releasing IHoldable objects.
/// Holdables inject themselves into this holder via AttachToHolder.
/// Controllers only move the holder / hold point; the holder keeps the held item attached.
public class Holder : MonoBehaviour
{
    public static Holder Instance { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInstance()
    {
        Instance = null;
    }

    [Tooltip("The point a held object follows. Can also be changed at runtime via SetHoldPoint.")]
    [SerializeField] private Transform holdPoint;

    private IHoldable hold;
    private InputAction interactAction;

    public bool IsHolding => hold != null;
    public IHoldable CurrentHold => hold;
    public Transform HoldPoint => holdPoint;

    public event Action<IHoldable> Picked;
    public event Action<IHoldable> Released;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Duplicate Holder found on " + name + ". Disabling it.", this);
            enabled = false;
            return;
        }

        Instance = this;
        if (holdPoint == null) holdPoint = transform;
    }

    private void OnEnable()
    {
        interactAction = PlayerControls.Instance.Player.Interact;

        if (interactAction == null) return;

        interactAction.canceled += OnInteractCanceled;
        interactAction.Enable();
    }

    private void OnDisable()
    {
        if (interactAction != null)
            interactAction.canceled -= OnInteractCanceled;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void SetHoldPoint(Transform point)
    {
        if (point != null)
            holdPoint = point;
    }

    /// Injects an item into this holder. Called by Holdable.AttachToHolder.
    public bool Attach(IHoldable item)
    {
        if (item == null) return false;
        if (hold == item) return true;
        if (hold != null) return false;

        hold = item;
        hold.OnHold(holdPoint);
        Picked?.Invoke(hold);
        return true;
    }

    public bool Pick(IHoldable item) => Attach(item);

    public IHoldable Release()
    {
        if (hold == null) return null;

        IHoldable released = hold;
        hold = null;
        released.OnRelease();
        Released?.Invoke(released);
        return released;
    }

    public IHoldable Detach() => Release();

    private void OnInteractCanceled(InputAction.CallbackContext ctx)
    {
        Release();
    }
}
