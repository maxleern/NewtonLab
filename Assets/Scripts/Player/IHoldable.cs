using UnityEngine;

public interface IHoldable
{
    void OnHold(Transform holderOrientation);
    Transform Drag(Transform holderOrientation);
    void OnRelease();
    void SetHighlighted(bool highlighted);
}