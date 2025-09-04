using UnityEngine;

public static class GeoUtils
{
    const double MetersPerDegLat = 111320.0;

    public static Vector2 MetersPerDegree(double latDeg)
    {
        double latRad = latDeg * Mathf.Deg2Rad;
        double mPerDegLon = MetersPerDegLat * Mathf.Cos((float)latRad);
        return new Vector2((float)mPerDegLon, (float)MetersPerDegLat); // x: lon, y: lat
    }

    // lat0,lon0 => origin; dönen deðer: (x: east, z: north) metre
    public static Vector3 LatLonToUnityXZ(double lat, double lon, double lat0, double lon0)
    {
        var mPerDeg = MetersPerDegree(lat0);
        float dx = (float)((lon - lon0) * mPerDeg.x);
        float dz = (float)((lat - lat0) * mPerDeg.y);
        return new Vector3(dx, 0f, dz);
    }
}
