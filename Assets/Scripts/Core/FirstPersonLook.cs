using UnityEngine;

public class FirstPersonLook : MonoBehaviour
{
    public float sensX = 120f;
    public float sensY = 120f;

    float yaw;
    float pitch;

    void Start()
    {
        var e = transform.localEulerAngles;
        yaw = e.y; pitch = e.x;
    }

    void Update()
    {
        // Mobil webde dokunmayý mouselike ele almak için basit yaklaþým:
        float dx = Input.GetAxis("Mouse X");
        float dy = Input.GetAxis("Mouse Y");

        yaw += dx * sensX * Time.deltaTime;
        pitch -= dy * sensY * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -85f, 85f);

        transform.localEulerAngles = new Vector3(pitch, yaw, 0f);
    }
}
