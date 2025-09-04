using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIHud : MonoBehaviour
{
    public TMP_Text txtCoords;
    public TMP_Text txtAccuracy;
    public TMP_Text txtStatus;
    public Toggle tglFollow;
    public GpsFollower follower;

    void Start()
    {
        if (tglFollow != null && follower != null)
        {
            tglFollow.isOn = follower.followUpdates;
            tglFollow.onValueChanged.AddListener(val => follower.followUpdates = val);
        }
    }

    void Update()
    {
        if (GpsService.Instance == null)
        {
            txtStatus.text = "GPS not initialized.";
            return;
        }

        txtStatus.text = GpsService.Instance.StatusText;

        if (GpsService.Instance.IsEnabled && GpsService.Instance.HasOrigin)
        {
            var d = GpsService.Instance.LastData;
            txtCoords.text = $"LAT: {d.latitude:F6}\nLON: {d.longitude:F6}";
            txtAccuracy.text = $"ACC: ±{d.horizontalAccuracy:F1} m\nALT: {d.altitude:F1} m";
        }
    }

    // UI butonu ile "set start here" yapmak isterseniz:
    public void OnResetOrigin()
    {
        GpsService.Instance?.ResetOriginToCurrent();
    }
}
