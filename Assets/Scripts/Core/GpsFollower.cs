using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class GpsFollower : MonoBehaviour
{
    public Transform modelRoot;       // Model kökünü (Environment veya ModelRoot) referans verin
    public bool autoAlignToModelArrow = true;
    public Transform modelArrow;      // Modelde baþlangýç oku (Inspector’dan atayýn)
    public bool followUpdates = true; // UI Toggle ile baðlayacaðýz

    public float smoothing = 0.25f;   // hareket yumuþatma
    public float headingSmooth = 0.2f;

    private CharacterController _cc;
    private Vector3 _targetPos;

    void Awake()
    {
        _cc = GetComponent<CharacterController>();
    }

    void Start()
    {
        // Ýlk pozisyon: ilk GPS verisi origin oldu; Player baþlangýcýný origin = modelArrow konumuna "haritalayacaðýz".
        if (autoAlignToModelArrow && modelArrow != null)
        {
            transform.position = modelArrow.position + Vector3.up * 0.1f;
        }
    }

    void Update()
    {
        if (GpsService.Instance == null || !GpsService.Instance.IsEnabled || !GpsService.Instance.HasOrigin) return;

        if (followUpdates)
        {
            // GPS'ten Unity XZ pozisyonunu al
            Vector3 localXZ = GpsService.Instance.GetUnityXZ(); // model originine göre (0,0) baþlangýç
            // Bu localXZ'yi modelin dünyadaki konumuna taþý
            Vector3 worldXZ = (modelRoot != null) ? modelRoot.TransformPoint(localXZ) : localXZ;

            _targetPos = new Vector3(worldXZ.x, transform.position.y, worldXZ.z);

            // Yumuþatýlmýþ taþýma
            Vector3 delta = _targetPos - transform.position;
            Vector3 step = delta * Mathf.Clamp01(Time.deltaTime / Mathf.Max(0.0001f, smoothing));
            _cc.Move(step);

            // Basit yönelim: hareket yönüne dön
            Vector3 flatDir = new Vector3(delta.x, 0f, delta.z);
            if (flatDir.sqrMagnitude > 0.001f)
            {
                Quaternion look = Quaternion.LookRotation(flatDir.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, 1f - Mathf.Exp(-Time.deltaTime / headingSmooth));
            }
        }
    }
}
