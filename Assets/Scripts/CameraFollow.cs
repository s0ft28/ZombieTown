using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;

    [Header("Map Limits (world units)")]
    public float minX = -10f;
    public float maxX = 10f;
    public float minY = -10f;
    public float maxY = 10f;

    Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Half of what the camera sees, in world units
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        // Follow the player
        Vector3 desired = new Vector3(target.position.x, target.position.y, transform.position.z);

        // Keep the camera's edges inside the map
        desired.x = Mathf.Clamp(desired.x, minX + halfWidth, maxX - halfWidth);
        desired.y = Mathf.Clamp(desired.y, minY + halfHeight, maxY - halfHeight);

        // Smooth movement
        transform.position = Vector3.Lerp(transform.position, desired, smoothSpeed * Time.deltaTime);
    }
}