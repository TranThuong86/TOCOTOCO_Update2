using UnityEngine;
using UnityEngine.UI;

public class LampSwitchController : MonoBehaviour
{
    [Header("Danh sách đèn điều khiển")]
    public LampLightController[] controlledLamps;

    [Header("UI hiển thị thông báo")]
    public Canvas messageCanvas;
    public Text messageText;

    [Header("Animator cho công tắc")]
    public Animator switchAnimator;

    bool isOn = true;
    bool isPlayerNear = false;

    void Start()
    {
        if (messageCanvas != null)
            messageCanvas.enabled = false; // ẩn lúc đầu

        // Đảm bảo tất cả đèn ban đầu tắt
        foreach (var lamp in controlledLamps)
        {
            if (lamp != null)
                lamp.ApplyLightAndEmission(isOn);
        }
    }

    void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.L))
            ToggleLamps();
    }

    void ToggleLamps()
    {
        isOn = !isOn;

        foreach (var lamp in controlledLamps)
        {
            if (lamp != null)
                lamp.ApplyLightAndEmission(isOn);
        }
        Debug.Log(isOn);
        if (switchAnimator != null && isOn)
            switchAnimator.SetTrigger("IsOn");
        else if(switchAnimator != null && !isOn)
            switchAnimator.SetTrigger("IsOff");
    }

    void OnMouseDown()
    {
        if (isPlayerNear)
            ToggleLamps();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;

            if (messageCanvas != null && messageText != null)
            {
                messageCanvas.enabled = true;
                messageText.text = "Press L to turn on/turn off the lights";
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;

            if (messageCanvas != null)
                messageCanvas.enabled = false;
        }
    }
}
