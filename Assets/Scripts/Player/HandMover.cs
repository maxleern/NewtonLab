using UnityEngine;
/// Test controls:  W A S D / left stick = move the hand
///                 R / F or shoulder buttons = hand up / down

public class HandMover : MonoBehaviour
{
    [Tooltip("The player's camera. The hand moves relative to where it is looking.")]
    [SerializeField] private Transform head;

    [SerializeField] private float speed = 1.5f;     
    [SerializeField] private float maxReach = 1.2f;  //how far the hand can go from the head

    private void Awake()
    {
        if (head == null && Camera.main != null) head = Camera.main.transform;
    }

    private void OnEnable()
    {
        PlayerControls.Instance.Player.Move?.Enable();
        PlayerControls.Instance.Player.HandVertical?.Enable();
    }

    private void OnDisable()
    {
        PlayerControls.Instance.Player.Move?.Disable();
        PlayerControls.Instance.Player.HandVertical?.Disable();
    }

    private void Update()
    {
        if (head == null) return;

        Vector2 stick = PlayerControls.Instance.Player.Move?.ReadValue<Vector2>() ?? Vector2.zero;
        float vertical = PlayerControls.Instance.Player.HandVertical?.ReadValue<float>() ?? 0f;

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