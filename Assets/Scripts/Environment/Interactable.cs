using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class Interactable : MonoBehaviour
{
    private const string InteractActionName = "Player/Interact";

    [SerializeField] private UnityEvent interactCallback, uninteractCallback;
    [SerializeField] private Color hoverColor = new Color(0.30f, 0.64f, 1f);
    [SerializeField] private new Renderer renderer;

    private InputAction interactAction;
    private Color defaultColor;
    private bool hasDefaultColor;
    private bool isSubscribed;

    protected virtual void Awake()
    {
        if (renderer == null)
            renderer = GetComponentInChildren<Renderer>();

        ResolveInteractAction();
    }

    protected virtual void Start()
    {
        CacheDefaultColor();
    }

    protected virtual void OnDisable()
    {
        ClearCandidate();
    }

    public virtual void SetAsCandidate()
    {
        OnHover();

        if (!isSubscribed)
        {
            InputAction action = ResolveInteractAction();
            if (action != null)
            {
                Debug.Log("Object subscribed to " + action.name);
                action.performed += OnInputAction;
                action.canceled += OnInputCanceled;
                action.Enable();
                isSubscribed = true;
            }
            else
            {
                Debug.LogWarning("Interaction input action is null");
            }
        }
    }

    public virtual void ClearCandidate()
    {
        if (renderer != null && hasDefaultColor)
            renderer.material.color = defaultColor;

        if (isSubscribed && interactAction != null)
        {
            Debug.Log("Object unsubscribed of " + interactAction.name);
            interactAction.performed -= OnInputAction;
            interactAction.canceled -= OnInputCanceled;
            isSubscribed = false;
        }
    }

    protected virtual void OnHover()
    {
        CacheDefaultColor();

        if (renderer != null)
            renderer.material.color = hoverColor;
    }

    private InputAction ResolveInteractAction()
    {
        if (interactAction == null && InputSystem.actions != null)
            interactAction = InputSystem.actions.FindAction(InteractActionName);

        return interactAction;
    }

    private void CacheDefaultColor()
    {
        if (hasDefaultColor || renderer == null) return;

        defaultColor = renderer.material.color;
        hasDefaultColor = true;
    }

    private void OnInputAction(CallbackContext context)
    {
        Debug.Log("Interaction on object " + gameObject.name);
        interactCallback?.Invoke();
    }

    private void OnInputCanceled(CallbackContext context)
    {
        Debug.Log("Deinteraction on object " + gameObject.name);
        uninteractCallback?.Invoke();
    }
}
