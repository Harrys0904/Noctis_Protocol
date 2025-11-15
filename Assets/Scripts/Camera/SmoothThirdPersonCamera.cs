using UnityEngine;

public class SmoothThirdPersonCamera : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform target;             // Player target yang diikuti kamera
    public Vector3 offset = new Vector3(0, 2.5f, -5f);  // Posisi relatif kamera ke player

    [Header("Camera Movement")]
    public float smoothSpeed = 10f;      // Kehalusan gerakan kamera
    public float mouseSensitivity = 3f;  // Sensitivitas rotasi kamera dengan mouse
    public float minYAngle = -40f;       // Batas bawah rotasi vertikal
    public float maxYAngle = 80f;        // Batas atas rotasi vertikal

    private float yaw;  // Rotasi horizontal (X mouse)
    private float pitch; // Rotasi vertikal (Y mouse)

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // Kunci kursor di tengah layar
    }

    void LateUpdate()
{
    if (!target) return;

    // Rotasi mouse
    yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
    pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
    pitch = Mathf.Clamp(pitch, minYAngle, maxYAngle);

    // Hitung rotasi & posisi ideal kamera
    Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
    Vector3 desiredPosition = target.position + rotation * offset;

    // 💡 Perubahan utama:
    // Kamera langsung ke posisi player (responsif), tapi rotasi tetap smooth
    transform.position = desiredPosition;

    // Smooth hanya pada rotasi (biar gak bikin delay arah)
    Quaternion currentRot = Quaternion.Lerp(transform.rotation, rotation, smoothSpeed * Time.deltaTime);
    transform.rotation = currentRot;

    // Lihat ke target (sedikit offset biar natural)
    transform.LookAt(target.position + Vector3.up * 1.5f);
}
}
