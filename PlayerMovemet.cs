using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 2f;

    [Header("Mouse Settings")]
    public float mouseSensitivity = 200f;

    [Header("Camera")]
    public Transform cameraTransform;

    private CharacterController controller;
    private float xRotation = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        MouseLook();
        Movement();
    }

    void MouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // 🔹 V / H → Look Up / Down
        float keyLook = 0f;
        if (Input.GetKey(KeyCode.V)) keyLook = 1f;
        if (Input.GetKey(KeyCode.H)) keyLook = -1f;

        // 🔹 L / R → Turn Left / Right
        float keyTurn = 0f;
        if (Input.GetKey(KeyCode.L)) keyTurn = -1f;
        if (Input.GetKey(KeyCode.R)) keyTurn = 1f;

        // Vertical rotation (camera)
        xRotation -= (mouseY + keyLook * 80f * Time.deltaTime);
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Horizontal rotation (mouse + keyboard)
        float totalTurn = mouseX + keyTurn * 100f * Time.deltaTime;
        transform.Rotate(Vector3.up * totalTurn);
    }

    void Movement()
    {
        float x = 0f;
        float z = 0f;

        // Arrow keys
        if (Input.GetKey(KeyCode.LeftArrow)) x = -1;
        if (Input.GetKey(KeyCode.RightArrow)) x = 1;
        if (Input.GetKey(KeyCode.UpArrow)) z = 1;
        if (Input.GetKey(KeyCode.DownArrow)) z = -1;

        // WASD keys
        if (Input.GetKey(KeyCode.A)) x = -1;
        if (Input.GetKey(KeyCode.D)) x = 1;
        if (Input.GetKey(KeyCode.W)) z = 1;
        if (Input.GetKey(KeyCode.S)) z = -1;

        Vector3 move = (transform.right * x + transform.forward * z).normalized;

        // slower backward movement
        if (z < 0)
        {
            move *= 0.7f;
        }

        controller.Move(move * walkSpeed * Time.deltaTime);
    }
}