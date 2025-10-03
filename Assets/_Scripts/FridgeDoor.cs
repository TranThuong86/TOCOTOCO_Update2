using UnityEngine;

public class FridgeDoor : MonoBehaviour
{
    [Header("Door Settings")]
    public bool isLeftDoor = false;     // Tick nếu là cửa trái
    public bool isRightDoor = false;    // Tick nếu là cửa phải
    public bool isUpperDoor = false;    // Tick nếu là cửa trên
    public float speed = 5f;            // Tốc độ xoay

    [Header("Player Settings")]
    public Transform player;            // Gán Player Capsule
    public float interactDistance = 10f; // Khoảng cách mở cửa (mặc định 10f)

    private bool isOpen = false;
    private Quaternion closedRot;
    private Quaternion openRot;

    void Start()
    {
        closedRot = transform.localRotation;

        if (isLeftDoor)
            openRot = closedRot * Quaternion.Euler(0f, 90f, 0f);   // cửa trái mở +90
        else if (isRightDoor || isUpperDoor)
            openRot = closedRot * Quaternion.Euler(0f, -90f, 0f);  // cửa phải & cửa trên mở -90
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(player.position, transform.position);

        if (distance <= interactDistance)
        {
            if (isLeftDoor && Input.GetKeyDown(KeyCode.L)) isOpen = !isOpen;
            if (isRightDoor && Input.GetKeyDown(KeyCode.R)) isOpen = !isOpen;
            if (isUpperDoor && Input.GetKeyDown(KeyCode.U)) isOpen = !isOpen;
        }

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            isOpen ? openRot : closedRot,
            Time.deltaTime * speed
        );
    }
}
