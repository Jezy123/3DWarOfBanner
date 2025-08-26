using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float zoomSpeed = 10f;
    public float rotationSpeed = 5f;

    public float minFOV = 4f;
    public float maxFOV = 60f;

    private float yaw = 0f; // Rotación horizontal
    private float pitch = 0f; // Rotación vertical (opcional)

    void Update()
    {
        // Movimiento en plano XZ
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 moveDir = transform.right * moveX + transform.forward * moveZ;
        moveDir.y = 0f;
        transform.position += moveDir.normalized * moveSpeed * Time.deltaTime;

        // Zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        Camera cam = GetComponent<Camera>();
        cam.fieldOfView -= scroll * zoomSpeed;
        cam.fieldOfView = Mathf.Clamp(cam.fieldOfView, minFOV, maxFOV);

        // Rotación con clic derecho
        if (Input.GetMouseButton(1)) // Botón derecho
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            yaw += mouseX * rotationSpeed;
           
            transform.rotation = Quaternion.Euler(65f, yaw, 0f);
        }
    }
}