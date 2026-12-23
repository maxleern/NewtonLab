using UnityEngine;

namespace Configs
{
    public class PlayerSettings : MonoBehaviour
    {
        [SerializeField] private float maxPullForce;
        [SerializeField] private float pullForce;

        public float PullForce { get; private set; }

        public void SetPullForce(float newForce)
        {
            if (newForce < 0 || newForce > maxPullForce) return;
            pullForce = newForce;
        }
    }
}