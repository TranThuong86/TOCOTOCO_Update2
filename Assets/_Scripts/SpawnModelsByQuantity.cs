using UnityEngine;
using System.Collections.Generic;

public class SpawnModelsByQuantity : MonoBehaviour
{
    [Header("Prefab gốc (có cả cốc + nắp bên trong)")]
    public GameObject cupWithLidPrefab;   // prefab mẫu: cốc (parent), nắp (child)

    [Header("Khoảng cách giữa các món")]
    public Vector3 offsetPerItem = new Vector3(0.7f, 0, 0);

    [Header("Xoay cốc mẫu khi spawn")]
    public Vector3 rotationEuler = Vector3.zero; // Set góc xoay mong muốn (ví dụ: 0,90,0)

    // orderList: chứa nhiều order (DrinkItem, số lượng)
    public List<(DrinkItem, int)> orderList = new List<(DrinkItem, int)>();

    private int spawnedSoFar = 0; // đếm số lượng đã spawn

    void Start()
    {
        // Ẩn prefab mẫu mà không tắt GameObject
        if (cupWithLidPrefab != null)
        {
            foreach (var renderer in cupWithLidPrefab.GetComponentsInChildren<Renderer>())
            {
                renderer.enabled = false;
            }
        }
    }

    public void SpawnModelsAtFixedPositions()
    {
        if (cupWithLidPrefab == null)
        {
            Debug.LogWarning("Chưa gán prefab!");
            return;
        }

        // Lấy vị trí ban đầu từ prefab mẫu
        Vector3 basePos = cupWithLidPrefab.transform.position;

        // Tính tổng số lượng order
        int totalQuantity = 0;
        foreach (var (_, qty) in orderList)
        {
            totalQuantity += qty;
        }

        // Spawn thêm số mới
        for (int i = spawnedSoFar; i < totalQuantity; i++)
        {
            Vector3 spawnPos = basePos + i * offsetPerItem;

            // Tạo quaternion từ rotationEuler
            Quaternion spawnRotation = Quaternion.Euler(rotationEuler);

            // Spawn cốc với rotation mong muốn
            GameObject newCup = Instantiate(cupWithLidPrefab, spawnPos, spawnRotation);

            // Kích hoạt tất cả renderer để hiển thị đầy đủ họa tiết
            foreach (var renderer in newCup.GetComponentsInChildren<Renderer>())
            {
                renderer.enabled = true;
            }
        }

        spawnedSoFar = totalQuantity;
    }
}
