using System;
using UnityEngine;

/// Responsible only for holding, dragging, highlighting, and releasing IHoldable objects.
/// Controlled externally by a tool (e.g. PlayerTool).
public class Holder : MonoBehaviour
{
    [Tooltip("The point a held object follows. Can also be changed at runtime via SetHoldPoint.")]
    [SerializeField] private Transform holdPoint;

    private IHoldable hold;
    private IHoldable candidate;

    public bool IsHolding => hold != null;
    public IHoldable CurrentHold => hold;
    public IHoldable Candidate => candidate;
    public Transform HoldPoint => holdPoint;

    public event Action<IHoldable> Picked;
    public event Action<IHoldable> Released;

    private void Awake()
    {
        if (holdPoint == null) holdPoint = transform;
    }

    public void SetHoldPoint(Transform point)
    {
        if (point != null)
            holdPoint = point;
    }

    public void SetCandidate(IHoldable next)
    {
        if (candidate == next) return;
        candidate?.SetHighlighted(false);
        candidate = next;
        candidate?.SetHighlighted(true);
    }

    public bool Pick()
    {
        return Pick(candidate);
    }

    public bool Pick(IHoldable item)
    {
        if (hold != null || item == null) return false;

        SetCandidate(null);
        hold = item;
        hold.OnHold(holdPoint);
        Picked?.Invoke(hold);
        return true;
    }

    public void Drag()
    {
        if (hold != null && holdPoint != null)
            hold.Drag(holdPoint);
    }

    public IHoldable Release()
    {
        if (hold == null) return null;

        IHoldable released = hold;
        hold = null;
        released.OnRelease();
        Released?.Invoke(released);
        return released;
    }
}