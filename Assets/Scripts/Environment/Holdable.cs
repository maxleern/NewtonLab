using UnityEngine;

/// Put this on any object the player can grab. It needs a Rigidbody and a Collider.
[RequireComponent(typeof(Rigidbody))]
public class Holdable : Interactable, IHoldable
{
    private Rigidbody body;

    public bool IsHeld { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        body = GetComponent<Rigidbody>();
    }

    public virtual void OnHold(Transform holderOrientation)
    {
        IsHeld = true;
        body.isKinematic = true;
    }

    public virtual Transform Drag(Transform holderOrientation)
    {
        transform.SetPositionAndRotation(holderOrientation.position, holderOrientation.rotation);
        return transform;
    }

    public virtual void OnRelease()
    {
        IsHeld = false;
        body.isKinematic = false;
    }
}
