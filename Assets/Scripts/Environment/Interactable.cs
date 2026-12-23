using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class Interactable : MonoBehaviour
{
    [SerializeField] private InputAction inputAction;
    [SerializeField] private UnityEvent interactionCallback;
    [SerializeField] private Color hoverColor;
    [SerializeField] private Renderer renderer;

    private Color defaultColor;

    private void Start()
    {
        defaultColor = renderer.material.color;
    }

    public void Interact()
    {
        OnHover();
        inputAction.performed += OnInputAction;
    }

    public void Uninteract()
    {
        renderer.material.color = defaultColor;
        inputAction.performed -= OnInputAction;
    }

    private void OnHover()
    {
        renderer.material.color = hoverColor;
    }

    private void OnInputAction(CallbackContext context)
    {
        interactionCallback.Invoke();
    }
}