using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirstPersonController : MonoBehaviour
{
    [Header("Mouse Look")]
    public float mouseSensitivity = 100f;
    public Transform playerBody;        // Player (Capsule)
    public Transform playerCamera;      // Camera con trong Player
    public Rigidbody rb;

    float xRotation = 0f;

    [Header("Movement")]
    public float speed = 5f;
    public float jumpForce = 10f;
    public float runMultiplier = 2f;    // tốc độ chạy khi Shift trái
    public float slowMultiplier = 0.5f; // tốc độ chậm khi Shift phải

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        MouseLook();
        MovePlayer();
    }

    void MouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // xoay dọc (pitch)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // xoay ngang (yaw)
        playerBody.Rotate(Vector3.up * mouseX);
    }

    void MovePlayer()
    {
        // base speed
        float currentSpeed = speed;

        // Shift trái => tăng tốc
        if (Input.GetKey(KeyCode.LeftShift))
            currentSpeed *= runMultiplier;

        // Shift phải => giảm tốc
        if (Input.GetKey(KeyCode.RightShift))
            currentSpeed *= slowMultiplier;

        // vector hướng di chuyển
        Vector3 direction = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
            direction += playerBody.forward;
        if (Input.GetKey(KeyCode.S))
            direction -= playerBody.forward;
        if (Input.GetKey(KeyCode.A))
            direction -= playerBody.right;
        if (Input.GetKey(KeyCode.D))
            direction += playerBody.right;

        rb.MovePosition(rb.position + direction.normalized * speed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.J))
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

        // Q = chéo trái (tiến + trái)
        if (Input.GetKey(KeyCode.Q))
            direction += (playerBody.forward - playerBody.right).normalized;

        // E = chéo phải (tiến + phải)
        if (Input.GetKey(KeyCode.E))
            direction += (playerBody.forward + playerBody.right).normalized;

        // di chuyển
        playerBody.position += direction.normalized * currentSpeed * Time.deltaTime;
    }
}
