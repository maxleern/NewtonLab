using UnityEngine;
using UnityEngine.InputSystem;

/// Interaction tool used by PlayerPawn to command a Holder.
/// Supports targeting and holding via either a physical hand collider (Hand mode)
/// or a raycast from the camera that behaves like a hand (CameraRaycast mode).
public class PlayerTool : MonoBehaviour
{
    [Header("References (auto-found if empty)")]
    [SerializeField] private Holder holder;
    [SerializeField] private Transform handHoldPoint;
    [SerializeField] private Collider handCollider;
    [SerializeField] private Transform rayOrigin;

    [Header("Detection Settings")]
    [SerializeField] private LayerMask interactionLayerMask = ~0;
    [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;
    [Tooltip("Fallback overlap radius if Hand Collider is not assigned.")]
    [SerializeField] private float fallbackHandRadius = 0.15f;

    [Header("Camera Raycast Mode")]
    [SerializeField] private float rayMaxDistance = 5f;
    [SerializeField] private float minRayHoldDistance = 0.5f;
    [Tooltip("If enabled, grabbed objects stay at their grab distance along the ray (clamped to min/max).")]
    [SerializeField] private bool preserveGrabDistance = true;
    [Tooltip("Hold distance used when Preserve Grab Distance is disabled.")]
    [SerializeField] private float fixedRayHoldDistance = 2f;

    [Header("Raycast Visual (Optional)")]
    [Tooltip("Optional LineRenderer shown in CameraRaycast mode.")]
    [SerializeField] private LineRenderer rayVisual;
    [SerializeField] private Color rayIdleColor = new Color(1f, 1f, 1f, 0.5f);
    [SerializeField] private Color rayHitColor = new Color(0.30f, 0.64f, 1f, 0.9f);

    private readonly Collider[] overlapBuffer = new Collider[16];

    private PlayerControlMode mode = PlayerControlMode.Hand;
    private Transform rayHoldPoint;
    private float currentRayHoldDistance;
    private float lastHitDistance;
    private Vector3 lastRayEndPoint;

    private InputAction grabAction;     // 1st button -> Select / Grab
    private InputAction releaseAction;  // 2nd button -> Release

    public PlayerControlMode Mode => mode;
    public Holder Holder => holder;

    private void Awake()
    {
        if (holder == null)
            holder = GetComponentInParent<Holder>();
        if (holder == null)
            holder = GetComponentInChildren<Holder>(true);

        if (handHoldPoint == null && holder != null)
            handHoldPoint = holder.HoldPoint != null ? holder.HoldPoint : holder.transform;

        if (handCollider == null && handHoldPoint != null)
            handCollider = handHoldPoint.GetComponent<Collider>();

        if (rayOrigin == null && Camera.main != null)
            rayOrigin = Camera.main.transform;

        GameObject holdPointObj = new GameObject("RayHoldPoint");
        rayHoldPoint = holdPointObj.transform;
        rayHoldPoint.SetParent(transform, false);

        grabAction = new InputAction("Grab", InputActionType.Button);
        grabAction.AddBinding("<Keyboard>/e");
        grabAction.AddBinding("<Gamepad>/buttonSouth");

        releaseAction = new InputAction("Release", InputActionType.Button);
        releaseAction.AddBinding("<Keyboard>/q");
        releaseAction.AddBinding("<Gamepad>/buttonEast");
    }

    private void Start()
    {
        ApplyMode(mode);
    }

    private void OnEnable()
    {
        grabAction.performed += OnGrabPressed;
        releaseAction.performed += OnReleasePressed;
        grabAction.Enable();
        releaseAction.Enable();
        UpdateRayVisualVisibility();
    }

    private void OnDisable()
    {
        grabAction.performed -= OnGrabPressed;
        releaseAction.performed -= OnReleasePressed;
        grabAction.Disable();
        releaseAction.Disable();

        if (rayVisual != null)
            rayVisual.enabled = false;
    }

    private void OnDestroy()
    {
        grabAction.Dispose();
        releaseAction.Dispose();
    }

    public void SetMode(PlayerControlMode newMode)
    {
        mode = newMode;
        ApplyMode(mode);
    }

    public void SetHolder(Holder targetHolder)
    {
        if (targetHolder == null || targetHolder == holder) return;
        holder = targetHolder;
        ApplyMode(mode);
    }

    public void SetHand(Transform holdPoint, Collider triggerCollider = null)
    {
        if (holdPoint != null)
            handHoldPoint = holdPoint;
        if (triggerCollider != null)
            handCollider = triggerCollider;

        if (mode == PlayerControlMode.Hand && holder != null && handHoldPoint != null)
            holder.SetHoldPoint(handHoldPoint);
    }

    public void SetRayOrigin(Transform origin)
    {
        if (origin != null)
            rayOrigin = origin;
    }

    private void ApplyMode(PlayerControlMode targetMode)
    {
        if (holder != null)
        {
            holder.Release();
            holder.SetCandidate(null);

            Transform activeHoldPoint = targetMode == PlayerControlMode.Hand
                ? handHoldPoint
                : rayHoldPoint;

            if (activeHoldPoint != null)
                holder.SetHoldPoint(activeHoldPoint);
        }

        if (handCollider != null && handCollider.isTrigger)
            handCollider.enabled = (targetMode == PlayerControlMode.Hand);

        UpdateRayVisualVisibility();
    }

    private void UpdateRayVisualVisibility()
    {
        if (rayVisual != null)
            rayVisual.enabled = enabled && mode == PlayerControlMode.CameraRaycast;
    }

    private Transform ResolveRayOrigin()
    {
        if (rayOrigin == null && Camera.main != null)
            rayOrigin = Camera.main.transform;
        return rayOrigin;
    }

    private void OnGrabPressed(InputAction.CallbackContext ctx)
    {
        if (holder == null || holder.IsHolding || holder.Candidate == null)
            return;

        if (mode == PlayerControlMode.CameraRaycast)
        {
            Transform origin = ResolveRayOrigin();
            float rawDistance = lastHitDistance;
            if (rawDistance <= 0f && origin != null)
                rawDistance = Vector3.Distance(origin.position, ((Component)holder.Candidate).transform.position);

            currentRayHoldDistance = preserveGrabDistance
                ? Mathf.Clamp(rawDistance, minRayHoldDistance, rayMaxDistance)
                : Mathf.Clamp(fixedRayHoldDistance, minRayHoldDistance, rayMaxDistance);

            UpdateRayHoldPoint();
            holder.SetHoldPoint(rayHoldPoint);
        }
        else if (handHoldPoint != null)
        {
            holder.SetHoldPoint(handHoldPoint);
        }

        holder.Pick();
    }

    private void OnReleasePressed(InputAction.CallbackContext ctx)
    {
        holder?.Release();
    }

    private void Update()
    {
        if (holder == null || holder.IsHolding) return;

        if (mode == PlayerControlMode.Hand)
            UpdateHandCandidate();
        else
            UpdateRaycastCandidate();
    }

    private void UpdateHandCandidate()
    {
        if (handHoldPoint == null)
        {
            holder.SetCandidate(null);
            return;
        }

        int hitCount = OverlapHand(out Vector3 searchCenter);
        IHoldable closest = null;
        float closestDistance = float.MaxValue;

        for (int i = 0; i < hitCount; i++)
        {
            Collider hit = overlapBuffer[i];
            if (hit == null || hit == handCollider) continue;

            IHoldable item = hit.GetComponentInParent<IHoldable>();
            if (item == null) continue;

            float dist = Vector3.Distance(searchCenter, ((Component)item).transform.position);
            if (dist < closestDistance)
            {
                closestDistance = dist;
                closest = item;
            }
        }

        holder.SetCandidate(closest);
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

    private void UpdateRaycastCandidate()
    {
        Transform origin = ResolveRayOrigin();
        if (origin == null)
        {
            holder.SetCandidate(null);
            return;
        }

        if (Physics.Raycast(origin.position, origin.forward, out RaycastHit hit,
                rayMaxDistance, interactionLayerMask, triggerInteraction))
        {
            lastRayEndPoint = hit.point;
            lastHitDistance = hit.distance;

            IHoldable item = hit.collider.GetComponentInParent<IHoldable>();
            holder.SetCandidate(item);
        }
        else
        {
            lastRayEndPoint = origin.position + origin.forward * rayMaxDistance;
            lastHitDistance = rayMaxDistance;
            holder.SetCandidate(null);
        }
    }

    private void UpdateRayHoldPoint()
    {
        Transform origin = ResolveRayOrigin();
        if (origin == null || rayHoldPoint == null) return;

        Vector3 targetPos = origin.position + origin.forward * currentRayHoldDistance;
        rayHoldPoint.SetPositionAndRotation(targetPos, origin.rotation);
        lastRayEndPoint = targetPos;
    }

    private void LateUpdate()
    {
        if (holder == null) return;

        if (mode == PlayerControlMode.CameraRaycast)
        {
            if (holder.IsHolding)
            {
                UpdateRayHoldPoint();
                holder.Drag();
            }

            UpdateRayVisual();
        }
        else if (holder.IsHolding)
        {
            holder.Drag();
        }
    }

    private void UpdateRayVisual()
    {
        if (rayVisual == null) return;

        Transform origin = ResolveRayOrigin();
        if (origin == null)
        {
            rayVisual.enabled = false;
            return;
        }

        rayVisual.enabled = true;
        rayVisual.positionCount = 2;
        rayVisual.SetPosition(0, origin.position);
        rayVisual.SetPosition(1, lastRayEndPoint);

        Color color = (holder.Candidate != null || holder.IsHolding) ? rayHitColor : rayIdleColor;
        rayVisual.startColor = color;
        rayVisual.endColor = color;
    }

    private void OnDrawGizmos()
    {
        if (mode != PlayerControlMode.CameraRaycast) return;

        Transform origin = rayOrigin != null ? rayOrigin : (Camera.main != null ? Camera.main.transform : null);
        if (origin == null) return;

        bool hasTarget = holder != null && (holder.Candidate != null || holder.IsHolding);
        Gizmos.color = hasTarget ? rayHitColor : rayIdleColor;
        Vector3 end = Application.isPlaying
            ? lastRayEndPoint
            : origin.position + origin.forward * rayMaxDistance;
        Gizmos.DrawLine(origin.position, end);
    }
}
