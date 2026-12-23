using TMPro;
using UnityEngine;

namespace Visualization
{
    public class VectorGizmo : MonoBehaviour
    {
        [SerializeField] private GameObject gizmoPrefab;
        private Transform head, headHolder, shaftHolder, magnitudeTextHolder, magnitudeText;
        [SerializeField] private float shaftWidth = 0.02f, maxShaftLength = 1f, headWidth = 0.06f, headLength = 0.08f, textFloatingOffset = 0.1f;
        [SerializeField] private float metersPerUnit = 0.2f;
        [SerializeField] private Color color;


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
            shaftHolder = gizmo.GetChild(0);
            headHolder = gizmo.GetChild(1);
            head = headHolder.GetChild(0);

            if (!head || !headHolder || !shaftHolder)
            {
                Debug.LogError("Failed to find gizmo parts");
            }

            head.localScale = new Vector3(headWidth, headWidth, headLength);

            var shaft = shaftHolder.GetChild(0);

            shaft.GetComponent<MeshRenderer>().material.color = color;
            head.GetComponent<MeshRenderer>().material.color = color;

            magnitudeTextHolder = gizmo.GetChild(2);
            magnitudeText = magnitudeTextHolder.GetChild(0);
            magnitudeText.GetComponent<TextMeshPro>().color = color;

            Set(Vector3.zero);
        }

        public void Set(Vector3 vector)
        {
            var shaftLength = Mathf.Min(vector.magnitude * metersPerUnit, maxShaftLength);
            
            shaftHolder.localScale = new Vector3(shaftWidth, shaftWidth, shaftLength);

            head.localPosition = new Vector3(0, 0, shaftLength);
            magnitudeText.localPosition = new Vector3(0, textFloatingOffset, shaftLength);

            headHolder.rotation = Quaternion.LookRotation(vector);
            shaftHolder.rotation = Quaternion.LookRotation(vector);
            magnitudeTextHolder.rotation = Quaternion.LookRotation(vector);

            magnitudeText.GetComponent<TextMeshPro>().text = vector.magnitude.ToString("F2");
        }
    }
}