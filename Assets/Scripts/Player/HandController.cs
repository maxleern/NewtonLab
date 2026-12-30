using UnityEngine;

/// Controller that detects and interacts with Holdable and Interactable objects
/// within a physical hand collider or fallback overlap sphere.
public class HandController : Controller
{
    [Header("Hand References")]
    [SerializeField] private Transform handHoldPoint;
    [SerializeField] private Collider handCollider;

    [Header("Hand Detection")]
    [Tooltip("Fallback overlap radius if Hand Collider is not assigned.")]
    [SerializeField] private float fallbackHandRadius = 0.15f;

    private readonly Collider[] overlapBuffer = new Collider[16];

    public Transform HandHoldPoint => handHoldPoint;
    public Collider HandCollider => handCollider;

    protected override void Awake()
    {
        base.Awake();

        if (handHoldPoint == null && holder != null)
            handHoldPoint = holder.HoldPoint != null ? holder.HoldPoint : holder.transform;

        if (handCollider == null && handHoldPoint != null)
            handCollider = handHoldPoint.GetComponent<Collider>();
    }

    public void SetHand(Transform holdPoint, Collider triggerCollider = null)
    {
        if (holdPoint != null)
            handHoldPoint = holdPoint;
        if (triggerCollider != null)
            handCollider = triggerCollider;

        if (enabled && holder != null && handHoldPoint != null)
            holder.SetHoldPoint(handHoldPoint);

        if (handCollider != null && handCollider.isTrigger)
            handCollider.enabled = enabled;
    }

    public override void Activate()
    {
        if (Application.isPlaying)
            ApplyHolderPose();

        if (handCollider != null && handCollider.isTrigger)
            handCollider.enabled = true;

        base.Activate();
    }

    public override void Deactivate()
    {
        base.Deactivate();

        if (handCollider != null && handCollider.isTrigger)
            handCollider.enabled = false;
    }

    private void Update()
    {
        if (holder == null) return;

        if (holder.IsHolding)
        {
            SetHover(null);
            return;
        }

        UpdateHandTargets();
    }

    private void LateUpdate()
    {
        ApplyHolderPose();
    }

    private void ApplyHolderPose()
    {
        if (holder == null || handHoldPoint == null) return;

        holder.SetHoldPoint(handHoldPoint);

        if (holder.transform != handHoldPoint && !handHoldPoint.IsChildOf(holder.transform))
            holder.transform.SetPositionAndRotation(handHoldPoint.position, handHoldPoint.rotation);
    }

    protected override void Hover(Interactable target)
    {
        if (target != null)
            target.SetAsCandidate();
    }

    protected override void Hold(Holdable target)
    {
        if (holder == null || target == null) return;

        ApplyHolderPose();
        SetHover(null);
        target.AttachToHolder(holder.HoldPoint);
    }

    private void UpdateHandTargets()
    {
        if (handHoldPoint == null)
        {
            SetHover(null);
            return;
        }

        int hitCount = OverlapHand(out Vector3 searchCenter);
        Interactable closestInteractable = null;
        float closestInteractableDist = float.MaxValue;

        for (int i = 0; i < hitCount; i++)
        {
            Collider hit = overlapBuffer[i];
            if (hit == null || hit == handCollider) continue;

            Interactable interactable = hit.GetComponentInParent<Interactable>();
            if (interactable != null)
            {
                float dist = Vector3.Distance(searchCenter, interactable.transform.position);
                if (dist < closestInteractableDist)
                {
                    closestInteractableDist = dist;
                    closestInteractable = interactable;
                }
            }
        }

        SetHover(closestInteractable);
    }

    private int OverlapHand(out Vector3 center)
    {
        if (handCollider is BoxCollider box)
        {
            Transform t = box.transform;
            Vector3 scale = t.lossyScale;
            Vector3 absScale = new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
            center = t.TransformPoint(box.center);
            Vector3 halfExtents = Vector3.Scale(box.size * 0.5f, absScale);
            return Physics.OverlapBoxNonAlloc(
                center, halfExtents, overlapBuffer, t.rotation, interactionLayerMask, triggerInteraction);
        }

        if (handCollider is SphereCollider sphere)
        {
            Transform t = sphere.transform;
            Vector3 scale = t.lossyScale;
            float maxScale = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
            center = t.TransformPoint(sphere.center);
            return Physics.OverlapSphereNonAlloc(
                center, sphere.radius * maxScale, overlapBuffer, interactionLayerMask, triggerInteraction);
        }

        center = handHoldPoint.position;
        return Physics.OverlapSphereNonAlloc(
            center, fallbackHandRadius, overlapBuffer, interactionLayerMask, triggerInteraction);
    }
}
