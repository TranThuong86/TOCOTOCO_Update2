using UnityEngine;
using UnityEngine.UI;

public class DoorController : MonoBehaviour
{
    public Transform Player;           // gán Player Capsule (không phải Main Camera)
    public float interactDistance = 5f; // khoảng cách tương tác
    public float openAngle = 90f;       // góc mở cửa
    public float speed = 2f;            // tốc độ xoay cửa
    public Text interactText;           // UI Text để hiển thị thông báo mở/đóng

    private bool isOpen = false;        // trạng thái cửa (mở/đóng)
    private Quaternion closedRot;       // góc ban đầu (cửa đóng)
    private Quaternion openRot;         // góc cửa khi mở

    void Start()
    {
        // Lưu góc hiện tại là cửa đóng
        closedRot = transform.rotation;

        // Tính góc mở dựa trên openAngle
        openRot = Quaternion.Euler(transform.eulerAngles + new Vector3(0, openAngle, 0));

        // Ẩn text lúc đầu
        if (interactText != null)
            interactText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Player != null)
        {
            // Tính khoảng cách từ Player Capsule tới cửa
            float dist = Vector3.Distance(Player.position, transform.position);

            // Nếu Player đứng gần cửa
            if (dist <= interactDistance)
            {
                if (interactText != null)
                {
                    if (isOpen)
                        interactText.text = "Press C to Close the door";
                    else
                        interactText.text = "Press O to Open the door";

                    interactText.gameObject.SetActive(true);
                }

                // Nhấn O để mở
                if (Input.GetKeyDown(KeyCode.O))
                    isOpen = true;

                // Nhấn C để đóng
                if (Input.GetKeyDown(KeyCode.C))
                    isOpen = false;
            }
            else
            {
                // Nếu ra xa cửa thì ẩn text
                if (interactText != null)
                    interactText.gameObject.SetActive(false);
            }
        }

        // Xoay cửa mượt về góc mở hoặc đóng
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            isOpen ? openRot : closedRot,
            Time.deltaTime * speed
        );
    }
}
