using System;
using UnityEngine;

namespace Visualization
{
    public class VectorGizmo : MonoBehaviour
    {
        [SerializeField] private GameObject gizmoPrefab;
        private Transform head, headHolder, shaft;
        [SerializeField] private float shaftWidth = 0.02f, maxShaftLength = 1f, headWidth = 0.06f, headLength = 0.08f;
        [SerializeField] private float metersPerUnit = 0.2f;

        private void Awake()
        {
            var gizmo = Instantiate(gizmoPrefab, transform);
            gizmo.transform.localPosition = Vector3.zero;
            gizmo.transform.localRotation = Quaternion.identity;
        }

        private void Start()
        {
            var gizmo = transform.GetChild(0);
            if (!gizmo)
            {
                Debug.LogError("Failed to find gizmo");
            }
            shaft = gizmo.GetChild(0);
            headHolder = gizmo.GetChild(1);
            head = headHolder.GetChild(0);

            if (!head || !headHolder || !shaft)
            {
                Debug.LogError("Failed to find gizmo parts");
            }

            Set(Vector3.zero);
        }

        public void Set(Vector3 vector)
        {
            head.position = vector;
            var shaftLength = Mathf.Min(vector.magnitude * metersPerUnit, maxShaftLength);
            shaft.localScale = new Vector3(shaftWidth, shaftWidth, shaftLength);
            head.localScale = new Vector3(headWidth, headWidth, headLength);

            head.localPosition = new Vector3(0, 0, shaftLength);

            headHolder.rotation = Quaternion.LookRotation(vector);
            shaft.rotation = Quaternion.LookRotation(vector);
        }
    }
}