using UnityEngine;

public class FixedZoomCamera : MonoBehaviour
{
    [SerializeField] private Transform target;

    [Header("Camera Offsets")]
    [SerializeField] private Vector3 zoomOutOffset = new Vector3(0, 2f, -6f);
    [SerializeField] private Vector3 zoomInOffset = new Vector3(0, 2f, -1.5f);

    [Header("Zoom Settings")]
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float minZoom = 0f;
    [SerializeField] private float maxZoom = 1f;

    private float zoomT = 1f;

    private void LateUpdate()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            zoomT -= scroll * zoomSpeed;
            zoomT = Mathf.Clamp(zoomT, minZoom, maxZoom);
        }

        Vector3 currentOffset = Vector3.Lerp(zoomInOffset, zoomOutOffset, zoomT);

        transform.position = target.position + target.rotation * currentOffset;

        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}
