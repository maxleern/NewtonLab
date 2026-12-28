using UnityEngine;

public interface IHoldable
{
    void OnHold(Transform holderOrientation);
    Transform AttachToHolder(Transform holderOrientation);
    void OnRelease();
}
