using System.Collections;
using UnityEngine;
using System.Runtime.InteropServices;

public class GpsService : MonoBehaviour
{
    public static GpsService Instance { get; private set; }

    public bool IsEnabled { get; private set; }
    public bool HasOrigin { get; private set; }
    public double OriginLat { get; private set; }
    public double OriginLon { get; private set; }
    public LocationInfo LastData { get; private set; }
    public float HorizontalAccuracy => LastData.horizontalAccuracy;
    public string StatusText { get; private set; } = "Initializing...";

#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void RequestGeolocationPermission(string goName, string methodName);
#endif

    public float updateInterval = 3f;  // saniye
    private Coroutine _pollRoutine;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    IEnumerator Start()
    {
        yield return RequestPermission();
        if (!IsEnabled)
            yield break;

        // Lokasyon servisini baþlat
        if (!Input.location.isEnabledByUser)
        {
            StatusText = "Location disabled by user.";
            yield break;
        }

        Input.location.Start(1f, 0.5f); // desiredAccuracyInMeters, updateDistanceInMeters
        int wait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && wait > 0)
        {
            StatusText = "Initializing GPS...";
            yield return new WaitForSeconds(1);
            wait--;
        }

        if (Input.location.status != LocationServiceStatus.Running)
        {
            StatusText = "GPS failed or denied.";
            yield break;
        }

        StatusText = "GPS running.";
        IsEnabled = true;

        // Ýlk veriyi origin yap
        LastData = Input.location.lastData;
        OriginLat = LastData.latitude;
        OriginLon = LastData.longitude;
        HasOrigin = true;

        // Periyodik güncelleme
        _pollRoutine = StartCoroutine(PollLoop());
    }

    IEnumerator PollLoop()
    {
        while (true)
        {
            LastData = Input.location.lastData;
            yield return new WaitForSeconds(updateInterval);
        }
    }

    public Vector3 GetUnityXZ()
    {
        if (!HasOrigin) return Vector3.zero;
        return GeoUtils.LatLonToUnityXZ(LastData.latitude, LastData.longitude, OriginLat, OriginLon);
    }

    public void ResetOriginToCurrent()
    {
        if (!IsEnabled) return;
        LastData = Input.location.lastData;
        OriginLat = LastData.latitude;
        OriginLon = LastData.longitude;
        HasOrigin = true;
    }

    IEnumerator RequestPermission()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // WebGL: tarayýcý izni
        gameObject.name = "GpsService";
        RequestGeolocationPermission(gameObject.name, "OnWebGLPermission");
        // Basit bekleme: sonuç gelene kadar bir süre dene
        float t = 0f;
        while (!IsEnabled && t < 15f && StatusText.StartsWith("Initializing"))
        {
            yield return null;
            t += Time.deltaTime;
        }
        yield break;
#else
        // Native (iOS/Android): Unity otomatik prompt gösterir (LocationService)
        IsEnabled = true; // kullanýcý OS seviyesinde verecek/vermeyecek
        yield return null;
#endif
    }

    // WebGL’den dönüþ
    public void OnWebGLPermission(string result)
    {
        if (result == "GRANTED")
        {
            IsEnabled = true;
            StatusText = "Permission granted.";
        }
        else if (result.StartsWith("DENIED"))
        {
            IsEnabled = false;
            StatusText = "Permission denied.";
        }
        else
        {
            IsEnabled = false;
            StatusText = "Geolocation unsupported.";
        }
    }
}
