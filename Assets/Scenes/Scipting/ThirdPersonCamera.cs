using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform player;
    public float sensitivity = 2f;
    private float rotationY = 0f;

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        rotationY -= mouseY;
        rotationY = Mathf.Clamp(rotationY, -30f, 60f);

        transform.localRotation = Quaternion.Euler(rotationY, 0f, 0f);
        player.Rotate(Vector3.up * mouseX);
    }
}