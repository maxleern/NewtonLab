using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Rigidbody))]
public class WeightSizeAdjuster : MonoBehaviour
{
    [SerializeField] private Vector3 scaleRatio;
    private Rigidbody _rb;

    void OnEnable()
    {
        _rb = GetComponent<Rigidbody>();

    }

    private void Update()
    {
        if (_rb == null) return;
        transform.localScale = scaleRatio * Mathf.Sqrt(_rb.mass);
    }
}