using UnityEngine;

/// Put this on any object the player can grab. It needs a Rigidbody and a Collider.

[RequireComponent(typeof(Rigidbody))]
public class Holdable : MonoBehaviour, IHoldable
{
    [Tooltip("Color the object is tinted with while the hand can grab it.")]
    [SerializeField] private Color highlightColor = new Color(0.30f, 0.64f, 1f); // #4DA3FF

    private Rigidbody body;
    private Renderer[] renderers;
    private Color[] originalColors;

    public bool IsHeld { get; private set; }

    protected virtual void Awake()
    {
        body = GetComponent<Rigidbody>();

        renderers = GetComponentsInChildren<Renderer>();
        originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
            originalColors[i] = renderers[i].material.color;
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

    public virtual void SetHighlighted(bool highlighted)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].material.color = highlighted
                ? Color.Lerp(originalColors[i], highlightColor, 0.6f)
                : originalColors[i];
        }
    }
}