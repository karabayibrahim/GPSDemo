using UnityEngine;

public class PathPolyline : MonoBehaviour
{
    public Transform[] points;

    public bool TryClosestPoint(Vector3 worldPos, out Vector3 closest, out float sqDist)
    {
        closest = worldPos;
        sqDist = float.MaxValue;
        if (points == null || points.Length < 2) return false;

        for (int i = 0; i < points.Length - 1; i++)
        {
            Vector3 a = points[i].position;
            Vector3 b = points[i + 1].position;
            Vector3 p = ClosestPointOnSegment(a, b, worldPos);
            float d = (p - worldPos).sqrMagnitude;
            if (d < sqDist) { sqDist = d; closest = p; }
        }
        return true;
    }

    static Vector3 ClosestPointOnSegment(Vector3 a, Vector3 b, Vector3 p)
    {
        Vector3 ab = b - a;
        float t = Vector3.Dot(p - a, ab) / ab.sqrMagnitude;
        t = Mathf.Clamp01(t);
        return a + ab * t;
    }

#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        if (points == null || points.Length < 2) return;
        for (int i = 0; i < points.Length - 1; i++)
        {
            Gizmos.DrawLine(points[i].position, points[i + 1].position);
        }
    }
#endif
}
