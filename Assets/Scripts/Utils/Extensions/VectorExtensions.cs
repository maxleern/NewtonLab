
using UnityEngine;

public static class VectorExtensions
{
    public static Vector3 Reciprocal(this Vector3 v)
    {
        return new Vector3 (
            v.x != 0f ? 1f / v.x : 0f,
            v.y != 0f ? 1f / v.y : 0f,
            v.z != 0f ? 1f / v.z : 0f
        );
    }
}