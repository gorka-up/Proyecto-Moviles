using UnityEngine;

public class ControlNave : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float minX = -4f;
    [SerializeField] private float maxX = 4f;

    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    private void Update()
    {
        bool pointerDown = false;
        Vector3 screenPos = Vector3.zero;

        if (Input.touchCount > 0)
        {
            pointerDown = true;
            screenPos = Input.GetTouch(0).position;
        }
        else if (Input.GetMouseButton(0))
        {
            pointerDown = true;
            screenPos = Input.mousePosition;
        }

        if (!pointerDown || targetCamera == null) return;

        // Distancia desde la cámara hasta el plano Z (o distancia al frente) donde está la nave
        float depth = Mathf.Abs(transform.position.z - targetCamera.transform.position.z);
        Vector3 worldPoint = targetCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, depth));

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(worldPoint.x, minX, maxX);
        transform.position = pos;
    }
}
