using UnityEngine;

public class LockerDoorController : MonoBehaviour
{
    [System.Serializable]
    public class LockerDoor
    {
        public Transform doorPivot;      // Pivot bản lề cửa
        public float openAngle = 80f;    // Góc mở (theo trục X)
        public float speed = 2f;         // Tốc độ xoay
        [HideInInspector] public bool isOpen = false;
        [HideInInspector] public Quaternion closedRotation;
        [HideInInspector] public Quaternion openRotation;

        public void Init()
        {     
        if (doorPivot == null) return;
        closedRotation = doorPivot.localRotation;
        // Mở theo trục Y (âm là quay sang trái, dương quay sang phải)
        openRotation = closedRotation * Quaternion.Euler(0, -90f, 0);
        }


        // ✅ chỉ giữ 1 hàm UpdateDoor thôi
        public void UpdateDoor()
        {
            if (doorPivot == null) return;
            doorPivot.localRotation = Quaternion.Slerp(
                doorPivot.localRotation,
                isOpen ? openRotation : closedRotation,
                Time.deltaTime * speed
            );
        }
    }

    [Header("Locker Doors (6 cái)")]
    public LockerDoor[] lockerDoors = new LockerDoor[6];

    [Header("Player Settings")]
    public Transform player;             // Vị trí Player
    public float interactDistance = 10f;  // Khoảng cách đứng gần mới mở được

    void Start()
    {
        foreach (var door in lockerDoors)
        {
            door.Init();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) TryToggleDoor(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) TryToggleDoor(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) TryToggleDoor(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) TryToggleDoor(3);
        if (Input.GetKeyDown(KeyCode.Alpha5)) TryToggleDoor(4);
        if (Input.GetKeyDown(KeyCode.Alpha6)) TryToggleDoor(5);

        foreach (var door in lockerDoors)
        {
            door.UpdateDoor();
        }
    }

    void TryToggleDoor(int index)
    {
        if (index < 0 || index >= lockerDoors.Length) return;

        LockerDoor door = lockerDoors[index];
        if (door.doorPivot == null) return;

        // Tính khoảng cách từ player đến cánh cửa
        float dist = Vector3.Distance(player.position, door.doorPivot.position);

        if (dist <= interactDistance)
        {
            door.isOpen = !door.isOpen;
            Debug.Log($"Door {index + 1} {(door.isOpen ? "Opened" : "Closed")}");
        }
        else
        {
            Debug.Log($"Too far to open Door {index + 1}");
        }
    }
}
