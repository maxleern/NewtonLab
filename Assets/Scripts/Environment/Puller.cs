using UnityEngine;

public class Puller : MonoBehaviour
{
    [SerializeField] private Rigidbody targetBody;
    [SerializeField] private float maxPullForce;
    [SerializeField] private float pullForce;

    public float PullForce { get; private set; }

    public void SetPullForce(float newForce)
    {
        if (newForce < 0 || newForce > maxPullForce) return;
        pullForce = newForce;
    }

    public void Pull()
    {
        var direction = (transform.position - targetBody.transform.position).normalized;
    }
} 