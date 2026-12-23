using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;

public class Interactable : MonoBehaviour
{
    [SerializeField] private InputAction inputAction;
    [SerializeField] private UnityEvent unityEvent;

    private void OnTriggerStay(Collider other)
    {
        inputAction.performed += OnInputAction;
    }

    private void OnInputAction(CallbackContext context)
    {
        
    }
}