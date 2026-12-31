using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 4f, -6f);
    public float smoothTime = 0.15f;
    float velocityX;

    void LateUpdate()
    {
        if (target == null) return;
        // Hanya sumbu X yang dihaluskan agar kamera tidak tertinggal jauh
        float x = Mathf.SmoothDamp(transform.position.x, target.position.x * 0.7f, ref velocityX, smoothTime);
        transform.position = new Vector3(x, offset.y, target.position.z + offset.z);
    }
}
