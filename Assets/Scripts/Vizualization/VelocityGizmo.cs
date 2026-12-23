using UnityEngine;

namespace Visualization
{
    [RequireComponent(typeof(Rigidbody))]
    public class VelocityGizmo : VectorGizmo
    {
        [SerializeField] private Rigidbody _rb;
        
        private void LateUpdate()
        {
            Set(_rb.linearVelocity);
        }
    }
}