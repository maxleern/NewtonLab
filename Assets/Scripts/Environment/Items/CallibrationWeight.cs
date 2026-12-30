using UnityEngine;

public class CallibrationWeight : Holdable
{
    private bool _touchingSlot;
    private Transform _slot;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("CallibrationSlot"))
        {
            _touchingSlot = true;
            _slot = other.transform;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("CallibrationSlot"))
        {
            _touchingSlot = false;
            _slot = null;
        }
    }

    public override void OnRelease()
    {
        base.OnRelease();
        if (!_touchingSlot || _slot == null) return;

        if (_slot.TryGetComponent<FixedJoint>(out var joint))
        {
            joint.connectedBody = body;
        }
    }

    public override Transform AttachToHolder(Transform holderOrientation)
    {
        if (_slot && _slot.TryGetComponent<FixedJoint>(out var joint))
        {
            joint.connectedBody = null;
        }
        
        var output = base.AttachToHolder(holderOrientation);
        return output;
    }
}