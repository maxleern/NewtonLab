using UnityEngine;
using UnityEngine.InputSystem;
/// Test controls:  W A S D / left stick = move the hand
///                 R / F or shoulder buttons = hand up / down

public class HandMover : MonoBehaviour
{
    [Tooltip("The player's camera. The hand moves relative to where it is looking.")]
    [SerializeField] private Transform head;

    [SerializeField] private float speed = 1.5f;     
    [SerializeField] private float maxReach = 1.2f;  //how far the hand can go from the head

    private InputAction moveAction;
    private InputAction verticalAction;

    private void Awake()
    {
        if (head == null && Camera.main != null) head = Camera.main.transform;

        moveAction = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moveAction.AddBinding("<Gamepad>/leftStick");

        verticalAction = new InputAction("Vertical", InputActionType.Value, expectedControlType: "Axis");
        verticalAction.AddCompositeBinding("1DAxis")
            .With("Positive", "<Keyboard>/r")
            .With("Negative", "<Keyboard>/f");
        verticalAction.AddCompositeBinding("1DAxis")
            .With("Positive", "<Gamepad>/rightShoulder")
            .With("Negative", "<Gamepad>/leftShoulder");
    }

    private void OnEnable()
    {
        moveAction.Enable();
        verticalAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        verticalAction.Disable();
    }

    private void OnDestroy()
    {
        moveAction.Dispose();
        verticalAction.Dispose();
    }

    private void Update()
    {
        if (head == null) return;

        Vector2 stick = moveAction.ReadValue<Vector2>();
        float vertical = verticalAction.ReadValue<float>();

        Vector3 forward = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(head.right, Vector3.up).normalized;

        Vector3 delta = (right * stick.x + forward * stick.y + Vector3.up * vertical)
                        * speed * Time.deltaTime;
        Vector3 target = transform.position + delta;

        Vector3 offset = target - head.position;
        if (offset.magnitude > maxReach)
            target = head.position + offset.normalized * maxReach;

        transform.position = target;
    }
}