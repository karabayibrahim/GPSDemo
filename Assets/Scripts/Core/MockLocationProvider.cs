#if UNITY_EDITOR
using UnityEngine;

public class MockLocationProvider : MonoBehaviour
{
    public double lat0 = 41.015137;   // örnek: Ýstanbul
    public double lon0 = 28.979530;
    public float radiusMeters = 20f;
    public float speed = 0.5f;

    void Update()
    {
        if (GpsService.Instance == null) return;
        // Editor'de Input.location çalýþmayacaðýndan "LastData"yý yamamak pratik deðil;
        // Ancak test için Origin'i biliyorsak GpsFollower GetUnityXZ yerine buraya alternatif yazabilirsiniz.
        // Basitçe Player'ý dairesel hareket ettiririz:
        float t = Time.time * speed;
        float x = Mathf.Cos(t) * radiusMeters;
        float z = Mathf.Sin(t) * radiusMeters;

        // ModelRoot varsa onun uzayýnda gezin
        var follower = FindObjectOfType<GpsFollower>();
        if (follower != null)
        {
            Vector3 world = (follower.modelRoot != null)
                ? follower.modelRoot.TransformPoint(new Vector3(x, 0, z))
                : new Vector3(x, 0, z);

            var cc = follower.GetComponent<CharacterController>();
            if (cc) cc.Move((world - follower.transform.position) * Time.deltaTime);
        }
    }
}
#endif
