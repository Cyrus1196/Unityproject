using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Follow Settings")]
    public float smoothSpeed = 8f;
    public Vector2 offset;

    [Header("Camera Bounds")]
    public float minY;   // bottom limit (road)

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (target == null || cam == null) return;

        float camHalfHeight = cam.orthographicSize;

        Vector3 targetPos = new Vector3(
            target.position.x + offset.x,
            target.position.y + offset.y,
            transform.position.z
        );

        // 🔒 Clamp ONLY the bottom (no top limit)
        float bottomLimit = minY + camHalfHeight;
        targetPos.y = Mathf.Max(targetPos.y, bottomLimit);

        transform.position = Vector3.Lerp(
            transform.position,
            targetPos,
            smoothSpeed * Time.deltaTime
        );
    }
}
    