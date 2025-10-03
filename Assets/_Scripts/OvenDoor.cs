using UnityEngine;

public class OvenDoor : MonoBehaviour
{
    [Header("Door Settings")]
    public Transform doorPivot;         // Pivot bản lề cửa
    public float openAngle = 90f;       // Góc mở (quanh trục X)
    public float speed = 2f;            // Tốc độ xoay
    public float interactDistance = 10f; // Khoảng cách tối đa để mở

    [Header("Player Settings")]
    public Transform player;            // Player (Capsule hoặc nhân vật)

    [Header("Door Type")]
    public bool isTopDoor = false;      // true = cánh trên, false = cánh dưới

    private bool isOpen = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        if (doorPivot == null)
            doorPivot = transform;

        closedRotation = doorPivot.localRotation;

        // Mặc định xoay quanh trục X để mở
        openRotation = closedRotation * Quaternion.Euler(openAngle, 0, 0);
    }

    void Update()
    {
        if (player == null) return;

        // Tính khoảng cách giữa Player và cửa
        float distance = Vector3.Distance(player.position, transform.position);

        if (distance <= interactDistance)
        {
            // Nếu là cánh trên → dùng phím O
            if (isTopDoor && Input.GetKeyDown(KeyCode.O))
            {
                isOpen = !isOpen;
            }

            // Nếu là cánh dưới → dùng phím C
            if (!isTopDoor && Input.GetKeyDown(KeyCode.C))
            {
                isOpen = !isOpen;
            }
        }

        // Xoay cửa mượt mà
        doorPivot.localRotation = Quaternion.Slerp(
            doorPivot.localRotation,
            isOpen ? openRotation : closedRotation,
            Time.deltaTime * speed
        );
    }
}
