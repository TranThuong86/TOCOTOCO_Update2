using UnityEngine;

public class WallCabinetDoor : MonoBehaviour
{
    [System.Serializable]
    public class CabinetDoor
    {
        public Transform doorPivot;      // Pivot bản lề cửa
        public float openAngle = 90f;    // Góc mở (dương mở ra phải, âm mở ra trái)
        public float speed = 2f;         // Tốc độ xoay
        [HideInInspector] public bool isOpen = false;
        [HideInInspector] public Quaternion closedRotation;
        [HideInInspector] public Quaternion openRotation;

        public void Init()
        {
            if (doorPivot == null) return;
            closedRotation = doorPivot.localRotation;
            openRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);
        }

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

    [Header("Cabinet Doors (10 cái)")]
    public CabinetDoor[] cabinetDoors = new CabinetDoor[10];

    [Header("Player Settings")]
    public Transform player;             // Player Capsule
    public float interactDistance = 15f;  // Khoảng cách đứng gần mới mở được

    void Start()
    {
        foreach (var door in cabinetDoors)
        {
            door.Init();
        }
    }

    void Update()
    {
        // Lắng nghe phím 1–0 (Alpha1 = 1, Alpha0 = phím số 0)
        if (Input.GetKeyDown(KeyCode.Alpha1)) TryToggleDoor(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) TryToggleDoor(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) TryToggleDoor(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) TryToggleDoor(3);
        if (Input.GetKeyDown(KeyCode.Alpha5)) TryToggleDoor(4);
        if (Input.GetKeyDown(KeyCode.Alpha6)) TryToggleDoor(5);
        if (Input.GetKeyDown(KeyCode.Alpha7)) TryToggleDoor(6);
        if (Input.GetKeyDown(KeyCode.Alpha8)) TryToggleDoor(7);
        if (Input.GetKeyDown(KeyCode.Alpha9)) TryToggleDoor(8);
        if (Input.GetKeyDown(KeyCode.Alpha0)) TryToggleDoor(9);

        foreach (var door in cabinetDoors)
        {
            door.UpdateDoor();
        }
    }

    void TryToggleDoor(int index)
    {
        if (index < 0 || index >= cabinetDoors.Length) return;
        CabinetDoor door = cabinetDoors[index];
        if (door.doorPivot == null) return;

        float dist = Vector3.Distance(player.position, door.doorPivot.position);
        if (dist <= interactDistance)
        {
            door.isOpen = !door.isOpen;
            Debug.Log($"Cabinet Door {index + 1} {(door.isOpen ? "Opened" : "Closed")}");
        }
        else
        {
            Debug.Log($"Too far from Cabinet Door {index + 1}");
        }
    }
}
