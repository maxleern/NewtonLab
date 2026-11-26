using UnityEngine;

namespace ArtificialPhysics
{
    public class VectorGizmos : MonoBehaviour
    {
        [SerializeField] private Transform head, headHolder, shaft;
        [SerializeField] private float shaftWidth = 0.02f, headWidth = 0.06f, headLength = 0.08f;
        [SerializeField] private float metersPerUnit = 0.2f;

        public void Set(Vector3 vector)
        {
            head.position = vector;
            shaft.localScale = new Vector3(shaftWidth, vector.magnitude * metersPerUnit, shaftWidth);
            head.localScale = new Vector3(headWidth, headLength, headWidth);

            head.position = new Vector3(0, vector.magnitude * metersPerUnit + headLength / 2, 0);

            headHolder.rotation = Quaternion.LookRotation(vector);
            shaft.rotation = Quaternion.LookRotation(vector);
        }
    }
}