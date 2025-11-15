using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovementNew : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;

    [Header("Animation")]
    public Animator animator; // tambahkan animator di inspector

    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        // Ambil arah kamera
        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;

        // Biar gak miring ke atas/bawah
        camForward.y = 0f;
        camRight.y = 0f;

           // Arah gerak berdasarkan kamera
        Vector3 move = camForward.normalized * moveZ + camRight.normalized * moveX;
        move.Normalize();

        // Kecepatan (jalan/lari)
        float targetSpeed = isRunning ? runSpeed : walkSpeed;
        controller.Move(move * targetSpeed * Time.deltaTime);

        // Ground check + lompat
        bool grounded = controller.isGrounded || velocity.y < 0.05f;
        if (grounded && velocity.y < 0)
            velocity.y = -2f;

        if (Input.GetButtonDown("Jump") && grounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            if (animator != null)
                animator.SetTrigger("Jump");
        }

        // Gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Player otomatis ngadep arah gerak
        if (move != Vector3.zero)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), 0.15f);

        // 🔥 Update animasi (Idle / Jalan / Lari)
        if (animator != null)
        {
            Vector3 horizontalVelocity = new Vector3(controller.velocity.x, 0, controller.velocity.z);
            float speedPercent = horizontalVelocity.magnitude / runSpeed;
            animator.SetFloat("Speed", speedPercent, 0.1f, Time.deltaTime);
        }
    }
}
