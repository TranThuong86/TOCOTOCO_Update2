using UnityEngine;
using UnityEngine.UI;

public class FanController : MonoBehaviour
{
    [Header("Fan Settings")]
    public Transform fanBlade;        // Plane cánh quạt
    public float rotationSpeed = 5000f;

    [Header("LEDs")]
    public Renderer greenLED;         // Đèn xanh lá
    public Renderer redLED;           // Đèn đỏ

    [Header("Button Settings")]
    public Transform button;          // Nút công tắc
    public float switchAngleX = 30f;  // Góc X khi bật
    public float switchAngleY = 20f;  // Góc Y khi bật
    public float switchAngleZ = -10f; // Góc Z khi bật

    [Header("Player Settings")]
    public Transform player;          // Player Capsule
    public float interactDistance = 4f;

    [Header("UI Settings")]
    public Text interactText;         // Text UI "Press F to ..."

    private bool isOn = false;        // Trạng thái quạt
    private Quaternion buttonInitialRot;

    void Start()
    {
        if (button != null)
            buttonInitialRot = button.localRotation;  // Lưu góc ban đầu

        if (interactText != null)
            interactText.gameObject.SetActive(false);

        UpdateLEDs();
        UpdateButton();
    }

    void Update()
    {
        // Quay quạt nếu bật
        if (isOn && fanBlade != null)
            fanBlade.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);

        // Check khoảng cách với Player
        if (player != null)
        {
            float dist = Vector3.Distance(player.position, transform.position);

            if (dist <= interactDistance)
            {
                if (interactText != null)
                {
                    interactText.gameObject.SetActive(true);
                    interactText.text = isOn ? "Press F to Turn Off Fan" : "Press F to Turn On Fan";
                }

                if (Input.GetKeyDown(KeyCode.F))
                {
                    isOn = !isOn;
                    UpdateLEDs();
                    UpdateButton();
                    Debug.Log(isOn ? "Fan On" : "Fan Off");
                }
            }
            else
            {
                if (interactText != null)
                    interactText.gameObject.SetActive(false);
            }
        }
    }

    void UpdateLEDs()
    {
        if (greenLED != null)
            greenLED.material.color = isOn ? Color.green : Color.gray;  // Xanh khi ON

        if (redLED != null)
            redLED.material.color = isOn ? Color.gray : Color.red;      // Đỏ khi OFF
    }

    void UpdateButton()
    {
        if (button != null)
        {
            float xRot = isOn ? switchAngleX : 0f;
            float yRot = isOn ? switchAngleY : 0f;
            float zRot = isOn ? switchAngleZ : 0f;

            button.localRotation = buttonInitialRot * Quaternion.Euler(xRot, yRot, zRot);
        }
    }
}
