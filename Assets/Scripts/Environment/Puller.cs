using UnityEngine;

public class Puller : MonoBehaviour
{
    [SerializeField] private Rigidbody targetBody;
    [SerializeField] private float maxPullForce = 100f;
    [SerializeField] private float pullForce = 10f;

    private bool isPulling;

    public float PullForce => pullForce;

    public void SetPullForce(float newForce)
    {
        if (newForce < 0 || newForce > maxPullForce) return;
        pullForce = newForce;
    }

    public void StartPull() => isPulling = true;
    public void StopPull() => isPulling = false;

    private void FixedUpdate()
    {
        if (!isPulling) return;


        Vector3 direction = (transform.position - targetBody.position).normalized;
        float appliedForce = Mathf.Min(pullForce, maxPullForce);
        
        Debug.Log($"Pulling {targetBody.name} with {appliedForce}N");

        targetBody.AddForce(appliedForce * direction, ForceMode.Force);
    }
}