#if UNITY_EDITOR
using UnityEditor;
#endif

using UnityEngine;
using UnityEngine.Events;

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
    
#if UNITY_EDITOR
    protected virtual void OnValidate()
    {
        EditorApplication.delayCall += EnsurePersistentListener;
    }

    private void EnsurePersistentListener()
    {
        if (this == null || EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (interactCallback != null)
        {
            for (int i = 0; i < interactCallback.GetPersistentEventCount(); i++)
            {
                if (interactCallback.GetPersistentTarget(i) == this &&
                    interactCallback.GetPersistentMethodName(i) == nameof(OnInteraction))
                    return;
            }
        }

        Undo.RecordObject(this, "Attach interact listener");
        interactCallback ??= new UnityEvent();
        UnityEditor.Events.UnityEventTools.AddPersistentListener(interactCallback, OnInteraction);
        PrefabUtility.RecordPrefabInstancePropertyModifications(this);
        EditorUtility.SetDirty(this);
    }
#endif

    private void OnInteraction()
    {
        Holder holder = Holder.Instance;
        AttachToHolder(holder != null ? holder.HoldPoint : null);
    }

    public virtual void OnHold(Transform holderOrientation)
    {
        IsHeld = true;
        body.isKinematic = true;
    }

    public virtual Transform AttachToHolder(Transform holderOrientation)
    {
        Holder holder = Holder.Instance;
        if (holder == null || !holder.Attach(this))
            return transform;

        Transform target = holderOrientation != null ? holderOrientation : holder.HoldPoint;
        if (target == null) target = holder.transform;

        transform.SetParent(target, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        return transform;
    }

    public virtual void OnRelease()
    {
        IsHeld = false;
        transform.SetParent(null, true);

        if (body != null)
            body.isKinematic = false;
    }
}
