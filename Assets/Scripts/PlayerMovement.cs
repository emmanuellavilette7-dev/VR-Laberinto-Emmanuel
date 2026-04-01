using UnityEngine;

// Script sa pèmèt jwè a mache ak WASD
// epi vire ak sourit pou bay efè first-person.
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;       // Vitès mouvman
    public float mouseSensitivity = 2f; // Sansiblite sourit

    private Rigidbody rb;
    private float xRotation = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Kache curseur la pandan jwèt la ap mache
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Mouvman sourit sou bò gòch/dwat
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        transform.Rotate(0f, mouseX, 0f);

        // Mouvman sourit anlè/anba pou kamera a
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -70f, 70f);

        Camera.main.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    void FixedUpdate()
    {
        // Mouvman ak klavye
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        Vector3 newPosition = rb.position + move * moveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);
    }
}