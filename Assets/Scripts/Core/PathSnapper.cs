using UnityEngine;

[RequireComponent(typeof(GpsFollower))]
public class PathSnapper : MonoBehaviour
{
    public PathPolyline[] paths;
    public float accuracyThresholdMeters = 8f;

    private GpsFollower _follower;
    private CharacterController _cc;

    void Awake()
    {
        _follower = GetComponent<GpsFollower>();
        _cc = GetComponent<CharacterController>();
    }

    void LateUpdate()
    {
        if (GpsService.Instance == null || !_follower) return;

        float acc = GpsService.Instance.HorizontalAccuracy;
        if (acc <= 0f) return;

        if (acc > accuracyThresholdMeters && paths != null && paths.Length > 0)
        {
            // mevcut pozisyona en yakýn path noktasýný bul ve nazikçe oraya çek
            Vector3 pos = transform.position;
            Vector3 best = pos;
            float bestSq = float.MaxValue;

            foreach (var p in paths)
            {
                if (p != null && p.TryClosestPoint(pos, out var c, out var d2))
                {
                    if (d2 < bestSq) { bestSq = d2; best = c; }
                }
            }

            Vector3 delta = best - pos;
            _cc.Move(delta * 0.5f); // yumuþatýlmýþ snap
        }
    }
}
