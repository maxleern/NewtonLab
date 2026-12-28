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
        if (!_touchingSlot && _slot != null) return;

        transform.SetParent(_slot, false);
    }
}