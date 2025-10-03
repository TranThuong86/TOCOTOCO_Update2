using UnityEngine;

public class CabinetDoor : MonoBehaviour
{
    [Header("Door Settings")]
    public Transform doorPivot;
    public bool isLeftDoor = true;
    public float speed = 2f;

    [Header("Player Settings")]
    public Transform player;
    public float interactDistance = 5f; // khoảng cách tương tác

    private bool isOpen = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        if (doorPivot == null)
            doorPivot = transform;

        // Nếu chưa gán Player trong Inspector thì tự tìm theo Tag
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
                player = p.transform;
        }

        closedRotation = doorPivot.localRotation;

        float openAngle = isLeftDoor ? 90f : -90f;
        openRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);
    }

    void Update()
    {
        if (player == null) return; // tránh null lỗi nữa

        // Tính khoảng cách
        float distance = Vector3.Distance(player.position, doorPivot.position);

        if (distance <= interactDistance)
        {
            // Nhấn phím L mở/đóng cửa trái
            if (isLeftDoor && Input.GetKeyDown(KeyCode.O))
                isOpen = !isOpen;

            // Nhấn phím R mở/đóng cửa phải
            if (!isLeftDoor && Input.GetKeyDown(KeyCode.C))
                isOpen = !isOpen;
        }

        // Xoay cửa mượt
        doorPivot.localRotation = Quaternion.Slerp(
            doorPivot.localRotation,
            isOpen ? openRotation : closedRotation,
            Time.deltaTime * speed
        );
    }
}
