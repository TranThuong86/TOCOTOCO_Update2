using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class OrderController : MonoBehaviour
{
    [Header("Menu Data")]
    public List<DrinkItem> menuItems = new List<DrinkItem>();

    [Header("UI - Order")]
    public TMP_Text pressOText;
    public TMP_Text nv1Text;
    public TMP_Text nvQuantityText;
    public TMP_Text buyerText;
    public TMP_InputField quantityInput;
    public GameObject menuPanel;
    public GameObject orderCanvas;
    public TMP_Text orderDetailText;
    public TMP_Text totalText;
    public TMP_Text acpText;
    public TMP_Text moveText;

    [Header("Spawner")]
    public SpawnModelsByQuantity spawner; // component quản lý spawn model

    private DrinkItem selectedItem;
    private int selectedQuantity = 1;
    private int step = 0;
    private bool playerInside = false;

    private List<(DrinkItem, int)> orderList = new List<(DrinkItem, int)>();

    public static bool orderDone = false;

    void Start()
    {
        HideAllUI();
    }

    void Update()
    {
        if (!playerInside) return;

        // Bấm O để bắt đầu order
        if (step == 0 && Input.GetKeyDown(KeyCode.O))
        {
            pressOText.gameObject.SetActive(false);
            StartCoroutine(OrderFlow());
            step = 1;
        }

        // Cho nhấn C để hủy
        if (Input.GetKeyDown(KeyCode.C))
        {
            StopAllCoroutines();
            HideAllUI();
        }
    }

    IEnumerator OrderFlow()
    {
        // nv hỏi order món
        nv1Text.gameObject.SetActive(true);
        menuPanel.SetActive(true);

        // Chờ player chọn món
        bool chosen = false;
        while (!chosen)
        {
            for (int i = 0; i < menuItems.Count; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    selectedItem = menuItems[i];
                    chosen = true;
                    break;
                }
            }
            yield return null;
        }

        // Hiển thị buyerText
        buyerText.gameObject.SetActive(true);
        buyerText.text = $"Tôi muốn {selectedItem.name} - Size {selectedItem.size}";
        menuPanel.SetActive(false);
        nv1Text.gameObject.SetActive(false);
        yield return new WaitForSeconds(1f);

        // nhập số lượng
        nvQuantityText.gameObject.SetActive(true);
        quantityInput.gameObject.SetActive(true);
        quantityInput.text = "";
        quantityInput.ActivateInputField();

        bool quantityEntered = false;
        while (!quantityEntered)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                if (int.TryParse(quantityInput.text, out selectedQuantity))
                {
                    if (selectedQuantity < 1) selectedQuantity = 1;
                    orderList.Add((selectedItem, selectedQuantity));
                    UpdateOrderCanvas();
                    quantityEntered = true;
                }
            }
            yield return null;
        }

        // Ẩn input
        nvQuantityText.gameObject.SetActive(false);
        quantityInput.gameObject.SetActive(false);
        buyerText.gameObject.SetActive(false);

        // Xác nhận order
        acpText.gameObject.SetActive(true);

        bool confirmed = false;
        while (!confirmed)
        {
            if (Input.GetKeyDown(KeyCode.Y))
            {
                acpText.gameObject.SetActive(false);
                orderDone = true; // báo order thành công

                //// truyền orderList cho spawner và gọi spawn
                //if (spawner != null)
                //{
                //    spawner.orderList = orderList;
                //    spawner.SpawnModelsAtFixedPositions();
                //}

                StartCoroutine(ShowMoveText()); // hiện moveText 1 giây
                confirmed = true;
            }
            else if (Input.GetKeyDown(KeyCode.N))
            {
                acpText.gameObject.SetActive(false);
                StartCoroutine(OrderFlow()); 
                confirmed = true;
            }
            yield return null;
        }
    }

    void UpdateOrderCanvas()
    {
        orderCanvas.SetActive(true);
        string detail = "";
        int total = 0;
        foreach (var (item, qty) in orderList)
        {
            detail += $"{item.name} - Size {item.size} x{qty} : {item.price * qty}đ\n";
            total += item.price * qty;  
        }
        orderDetailText.text = detail;
        totalText.text = "Tổng: " + total + "đ";
    }

    void HideAllUI()
    {
        pressOText.gameObject.SetActive(false);
        nv1Text.gameObject.SetActive(false);
        nvQuantityText.gameObject.SetActive(false);
        buyerText.gameObject.SetActive(false);
        quantityInput.gameObject.SetActive(false);
        menuPanel.SetActive(false);
        orderCanvas.SetActive(false);
        acpText.gameObject.SetActive(false);
        moveText.gameObject.SetActive(false);
        step = 0;
        orderDone = false;
        orderList.Clear();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Player") 
        {
            pressOText.gameObject.SetActive(!orderDone);
            playerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name == "Player")
        {
            pressOText.gameObject.SetActive(false);
            playerInside = false;

            // Gọi spawn khi player rời khu vực
            if (spawner != null)
            {
                spawner.orderList = orderList;
                spawner.SpawnModelsAtFixedPositions();
            }
        }
    }

    IEnumerator ShowMoveText()
    {
        moveText.gameObject.SetActive(true);   // hiện text
        yield return new WaitForSeconds(1f);   // đợi 1 giây
        moveText.gameObject.SetActive(false);  // ẩn text
    }
}
