using UnityEngine;

/// Base class for player interaction controllers (e.g. HandController, RaycastController).
public abstract class Controller : MonoBehaviour
{
    [Header("Controller References")]
    [SerializeField] protected Holder holder;

    [Header("Detection Settings")]
    [SerializeField] protected LayerMask interactionLayerMask = ~0;
    [SerializeField] protected QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;

    protected Interactable currentHovered;

    public Holder Holder => holder;
    public Interactable CurrentHovered => currentHovered;

    protected virtual void Awake()
    {
        if (holder == null)
            holder = GetComponentInParent<Holder>();
        if (holder == null)
            holder = GetComponentInChildren<Holder>(true);
        if (holder == null)
            holder = Holder.Instance;
    }

    protected virtual void OnDisable()
    {
        SetHover(null);
    }

    public virtual void SetHolder(Holder targetHolder)
    {
        if (targetHolder == null || targetHolder == holder) return;
        holder = targetHolder;
    }

    public virtual void Activate()
    {
        enabled = true;
    }

    public virtual void Deactivate()
    {
        SetHover(null);
        holder?.Release();
        enabled = false;
    }

    public virtual bool TryGrab()
    {
        if (holder == null || holder.IsHolding || currentHovered == null)
            return false;

        Holdable holdable = currentHovered.GetComponentInParent<Holdable>();
        if (holdable != null)
        {
            Hold(holdable);
            return holder.IsHolding;
        }

        IHoldable item = currentHovered.GetComponentInParent<IHoldable>();
        if (item != null)
        {
            SetHover(null);
            item.AttachToHolder(holder.HoldPoint);
            return holder.IsHolding;
        }

        return false;
    }

    public virtual void Release()
    {
        holder?.Release();
    }

    protected void SetHover(Interactable target)
    {
        if (currentHovered == target) return;

        if (currentHovered != null)
            currentHovered.ClearCandidate();

        currentHovered = target;

        if (currentHovered != null)
            Hover(currentHovered);
    }

    protected abstract void Hover(Interactable target);
    protected abstract void Hold(Holdable target);
}
