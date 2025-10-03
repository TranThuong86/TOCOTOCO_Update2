using UnityEngine;
using UnityEngine.UI;
using Seagull.Interior_01; // namespace của AirConditioner

public class SwitchController : MonoBehaviour
{
    [Header("AC Settings")]
    public GameObject airConditionerObject;
    private AirConditioner airConditionerScript;

    [Header("Visual Settings")]
    public GameObject screw1;
    public GameObject screw2;

    [Header("Player Settings")]
    public Transform player;
    public float interactDistance = 10f;

    [Header("UI Settings")]
    public Text interactText; // Text UI để hiển thị thông báo

    private bool isOn = false;

    void Start()
    {
        if (airConditionerObject != null)
            airConditionerScript = airConditionerObject.GetComponent<AirConditioner>();

        UpdateScrews(false);

        if (interactText != null)
            interactText.gameObject.SetActive(false); // ẩn text lúc đầu
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(player.position, transform.position);

        // Nếu Player đứng gần AC
        if (dist <= interactDistance)
        {
            if (interactText != null)
            {
                interactText.gameObject.SetActive(true);
                interactText.text = isOn ? "Press O to turn OFF the Air Conditioner" : "Press O to turn ON the Air Conditioner";
            }

            // Nhấn O để bật/tắt
            if (Input.GetKeyDown(KeyCode.O))
            {
                isOn = !isOn;
                TurnOnOffAC(isOn);
                RotateSwitchVisual(isOn);
                UpdateScrews(isOn);
            }
        }
        else
        {
            // Nếu ra xa AC thì ẩn text
            if (interactText != null)
                interactText.gameObject.SetActive(false);
        }
    }

    void TurnOnOffAC(bool on)
    {
        if (airConditionerScript != null)
        {
            if (on) airConditionerScript.turnOn();
            else airConditionerScript.turnOff();
        }
    }

    void RotateSwitchVisual(bool on)
    {
        float targetRotation = on ? -90f : 0f;
        transform.localEulerAngles = new Vector3(targetRotation, 0, 0);
    }

    void UpdateScrews(bool on)
    {
        if (screw1 != null)
        {
            Renderer r1 = screw1.GetComponent<Renderer>();
            if (r1 != null)
                r1.material.color = on ? Color.green : Color.gray;
        }

        if (screw2 != null)
        {
            Renderer r2 = screw2.GetComponent<Renderer>();
            if (r2 != null)
                r2.material.color = on ? Color.gray : Color.red;
        }
    }
}
