using UnityEngine;

public class RaycastController : Controller
{
    [Header("Raycast References")]
    [SerializeField] private Transform rayOrigin;

    [Header("Raycast Settings")]
    [SerializeField] private float rayMaxDistance = 5f;
    [SerializeField] private float minRayHoldDistance = 0.5f;
    [Tooltip("If enabled, grabbed objects stay at their grab distance along the ray (clamped to min/max).")]
    [SerializeField] private bool preserveGrabDistance = true;
    [Tooltip("Hold distance used when Preserve Grab Distance is disabled.")]
    [SerializeField] private float fixedRayHoldDistance = 2f;

    [Header("Raycast Visual")]
    [Tooltip("Optional LineRenderer shown while this controller is active. Auto-created if left empty.")]
    [SerializeField] private LineRenderer rayVisual;
    [SerializeField] private float rayWidth = 0.01f;
    [SerializeField] private Vector3 cameraVisualOffset = new Vector3(0.12f, -0.1f, 0.15f);
    [SerializeField] private Color rayIdleColor = new Color(1f, 1f, 1f, 0.5f);
    [SerializeField] private Color rayHitColor = new Color(0.30f, 0.64f, 1f, 0.9f);

    private Transform rayHoldPoint;
    private Material runtimeRayMaterial;
    private bool usingCustomMaterial;
    private float currentRayHoldDistance;
    private float lastHitDistance;
    private Vector3 lastRayEndPoint;
    private bool hasRayEndPoint;

    public Transform RayOrigin => rayOrigin;

    protected override void Awake()
    {
        base.Awake();

        if (rayOrigin == null && Camera.main != null)
            rayOrigin = Camera.main.transform;

        EnsureRayHoldPoint();
        EnsureRayVisual();

        currentRayHoldDistance = Mathf.Clamp(fixedRayHoldDistance, minRayHoldDistance, rayMaxDistance);
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if (rayVisual != null)
            rayVisual.enabled = false;
    }

    private void OnDestroy()
    {
        if (runtimeRayMaterial != null)
            Destroy(runtimeRayMaterial);
    }

    public void SetRayOrigin(Transform origin)
    {
        if (origin != null)
            rayOrigin = origin;
    }

    public override void Activate()
    {
        EnsureRayHoldPoint();
        EnsureRayVisual();

        UpdateRayHoldPoint();
        ApplyHolderPose();

        base.Activate();

        UpdateRaycastTargets();
        UpdateRayVisual();
    }

    public override void Deactivate()
    {
        base.Deactivate();

        if (rayVisual != null)
            rayVisual.enabled = false;
    }

    private void Update()
    {
        if (holder != null && holder.IsHolding)
        {
            SetHover(null);
            return;
        }

        UpdateRaycastTargets();
    }

    private void LateUpdate()
    {
        UpdateRayHoldPoint();
        ApplyHolderPose();
        UpdateRayVisual();
    }

    private void ApplyHolderPose()
    {
        if (holder == null || rayHoldPoint == null) return;

        holder.SetHoldPoint(rayHoldPoint);

        if (holder.transform != rayHoldPoint && !rayHoldPoint.IsChildOf(holder.transform))
            holder.transform.SetPositionAndRotation(rayHoldPoint.position, rayHoldPoint.rotation);
    }

    protected override void Hover(Interactable target)
    {
        if (target != null)
            target.SetAsCandidate();
    }

    protected override void Hold(Holdable target)
    {
        if (holder == null || target == null) return;

        EnsureRayHoldPoint();

        Transform origin = ResolveRayOrigin();
        float rawDistance = lastHitDistance;
        if (rawDistance <= 0f && origin != null)
            rawDistance = Vector3.Distance(origin.position, target.transform.position);

        currentRayHoldDistance = preserveGrabDistance
            ? Mathf.Clamp(rawDistance, minRayHoldDistance, rayMaxDistance)
            : Mathf.Clamp(fixedRayHoldDistance, minRayHoldDistance, rayMaxDistance);

        UpdateRayHoldPoint();
        ApplyHolderPose();
        SetHover(null);
        target.AttachToHolder(holder.HoldPoint);
    }

    private void EnsureRayHoldPoint()
    {
        if (rayHoldPoint != null) return;

        GameObject holdPointObj = new GameObject("RayHoldPoint");
        rayHoldPoint = holdPointObj.transform;
        rayHoldPoint.SetParent(transform, false);
    }

    private void EnsureRayVisual()
    {
        if (rayVisual == null)
            rayVisual = GetComponent<LineRenderer>();

        if (rayVisual == null)
        {
            GameObject visualObj = new GameObject("RayVisual");
            visualObj.transform.SetParent(transform, false);
            rayVisual = visualObj.AddComponent<LineRenderer>();
            rayVisual.useWorldSpace = true;
            rayVisual.positionCount = 2;
            rayVisual.startWidth = rayWidth;
            rayVisual.endWidth = rayWidth;
            rayVisual.numCapVertices = 2;
            rayVisual.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rayVisual.receiveShadows = false;
            rayVisual.alignment = LineAlignment.View;

            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
                shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
                shader = Shader.Find("Unlit/Color");

            if (shader != null)
            {
                runtimeRayMaterial = new Material(shader);
                rayVisual.material = runtimeRayMaterial;
                usingCustomMaterial = shader.name != "Sprites/Default";
            }
        }

        rayVisual.enabled = enabled;
    }

    private Transform ResolveRayOrigin()
    {
        if (rayOrigin == null && Camera.main != null)
            rayOrigin = Camera.main.transform;
        return rayOrigin;
    }

    private Vector3 GetVisualStartPoint(Transform origin)
    {
        Camera mainCam = Camera.main;
        if (mainCam != null && origin == mainCam.transform)
            return origin.TransformPoint(cameraVisualOffset);

        return origin.position;
    }

    private void UpdateRaycastTargets()
    {
        Transform origin = ResolveRayOrigin();
        if (origin == null)
        {
            SetHover(null);
            return;
        }

        if (Physics.Raycast(origin.position, origin.forward, out RaycastHit hit,
                rayMaxDistance, interactionLayerMask, triggerInteraction))
        {
            lastRayEndPoint = hit.point;
            lastHitDistance = hit.distance;
            hasRayEndPoint = true;

            Interactable interactable = hit.collider.GetComponentInParent<Interactable>();
            SetHover(interactable);
        }
        else
        {
            lastRayEndPoint = origin.position + origin.forward * rayMaxDistance;
            lastHitDistance = rayMaxDistance;
            hasRayEndPoint = true;

            SetHover(null);
        }
    }

    private void UpdateRayHoldPoint()
    {
        Transform origin = ResolveRayOrigin();
        if (origin == null || rayHoldPoint == null) return;

        Vector3 targetPos = origin.position + origin.forward * currentRayHoldDistance;
        rayHoldPoint.SetPositionAndRotation(targetPos, origin.rotation);
        lastRayEndPoint = targetPos;
        hasRayEndPoint = true;
    }

    private void UpdateRayVisual()
    {
        EnsureRayVisual();
        if (rayVisual == null) return;

        Transform origin = ResolveRayOrigin();
        if (origin == null)
        {
            rayVisual.enabled = false;
            return;
        }

        Vector3 endPoint = hasRayEndPoint
            ? lastRayEndPoint
            : origin.position + origin.forward * rayMaxDistance;

        rayVisual.enabled = true;
        rayVisual.positionCount = 2;
        rayVisual.SetPosition(0, GetVisualStartPoint(origin));
        rayVisual.SetPosition(1, endPoint);

        bool hasTarget = (holder != null && holder.IsHolding) || currentHovered != null;
        Color color = hasTarget ? rayHitColor : rayIdleColor;
        rayVisual.startColor = color;
        rayVisual.endColor = color;

        if (usingCustomMaterial && runtimeRayMaterial != null)
            runtimeRayMaterial.color = color;
    }

    private void OnDrawGizmos()
    {
        if (!enabled) return;

        Transform origin = rayOrigin != null ? rayOrigin : (Camera.main != null ? Camera.main.transform : null);
        if (origin == null) return;

        bool hasTarget = (holder != null && holder.IsHolding) || currentHovered != null;
        Gizmos.color = hasTarget ? rayHitColor : rayIdleColor;
        Vector3 end = Application.isPlaying
            ? lastRayEndPoint
            : origin.position + origin.forward * rayMaxDistance;
        Gizmos.DrawLine(origin.position, end);
    }
}
