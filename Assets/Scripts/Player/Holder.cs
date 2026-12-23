using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// The player's hand. Put it on the Hand object  which also needs:
///   - a Collider with "Is Trigger" ticked (this is the grab range)
///   - a Rigidbody with "Is Kinematic" ticked and "Use Gravity" off

[RequireComponent(typeof(Collider))]
public class Holder : MonoBehaviour
{
    [Tooltip("The point a held object follows. Leave empty to use this object.")]
    [SerializeField] private Transform holdPoint;

    private IHoldable hold;     
    private IHoldable candidate; 

    private InputAction grabAction;     //1st button -> Select / Grab
    private InputAction releaseAction;  //2nd button -> Release

    public bool IsHolding => hold != null;

    public event Action<IHoldable> Picked;
    public event Action<IHoldable> Released;

    private void Awake()
    {
        if (holdPoint == null) holdPoint = transform;

        grabAction = new InputAction("Grab", InputActionType.Button);
        grabAction.AddBinding("<Keyboard>/e");
        grabAction.AddBinding("<Gamepad>/buttonSouth");

        releaseAction = new InputAction("Release", InputActionType.Button);
        releaseAction.AddBinding("<Keyboard>/q");
        releaseAction.AddBinding("<Gamepad>/buttonEast");
    }

    private void OnEnable()
    {
        grabAction.performed += OnGrabPressed;
        releaseAction.performed += OnReleasePressed;
        grabAction.Enable();
        releaseAction.Enable();
    }

    private void OnDisable()
    {
        grabAction.performed -= OnGrabPressed;
        releaseAction.performed -= OnReleasePressed;
        grabAction.Disable();
        releaseAction.Disable();
    }

    private void OnDestroy()
    {
        grabAction.Dispose();
        releaseAction.Dispose();
    }

    private void OnGrabPressed(InputAction.CallbackContext ctx)
    {
        if (hold == null && candidate != null)
            Pick(candidate);
    }

    private void OnReleasePressed(InputAction.CallbackContext ctx)
    {
        Release();
    }

    private void OnTriggerStay(Collider other)
    {
        if (hold != null) return; //one object at a time

        IHoldable item = other.GetComponentInParent<IHoldable>();
        if (item == null) return; //not grabbable

        //If several objects are in range, prefer the closest one.
        if (candidate != null && candidate != item && DistanceTo(item) >= DistanceTo(candidate))
            return;

        SetCandidate(item);
    }

    private void OnTriggerExit(Collider other)
    {
        IHoldable item = other.GetComponentInParent<IHoldable>();
        if (item != null && item == candidate)
            SetCandidate(null);
    }

    private void SetCandidate(IHoldable next)
    {
        if (candidate == next) return;
        candidate?.SetHighlighted(false);
        candidate = next;
        candidate?.SetHighlighted(true);
    }

    private float DistanceTo(IHoldable item)
    {
        return Vector3.Distance(holdPoint.position, ((Component)item).transform.position);
    }

    private void Pick(IHoldable item)
    {
        SetCandidate(null);   
        hold = item;
        hold.OnHold(holdPoint);
        Picked?.Invoke(hold);
    }

    private IHoldable Release()
    {
        if (hold == null) return null;

        IHoldable released = hold;
        hold = null;
        released.OnRelease();
        Released?.Invoke(released);
        return released;
    }

    private void LateUpdate()
    {
        if (hold != null)
            hold.Drag(holdPoint);
    }
}