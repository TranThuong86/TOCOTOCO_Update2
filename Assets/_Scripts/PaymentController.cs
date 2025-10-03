using UnityEngine;
using TMPro;
using System.Collections;

public class PaymentController : MonoBehaviour
{
    [Header("UI - Payment")]
    public GameObject paymentCanvas;
    public TMP_Text method;
    public TMP_Text cus_replied;
    public GameObject finished_notice;

    private bool isInside = false;
    private bool hasChosen = false;

    void Start()
    {
        paymentCanvas.SetActive(false);
        finished_notice.SetActive(false);
        method.gameObject.SetActive(false);
        cus_replied.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!isInside || hasChosen) return;

        if (Input.GetKeyDown(KeyCode.A))
        {
            cus_replied.text = "Thẻ ngân hàng";
            StartCoroutine(ShowFinishedNotice());
        }
        else if (Input.GetKeyDown(KeyCode.B))
        {
            cus_replied.text = "Tiền mặt";
            StartCoroutine(ShowFinishedNotice());
        }
        else if (Input.GetKeyDown(KeyCode.C))
        {
            cus_replied.text = "Chuyển khoản";
            StartCoroutine(ShowFinishedNotice());
        }
    }

    private IEnumerator ShowFinishedNotice()
    {
        hasChosen = true;

        // đợi 1 giây trước khi hiện finished_notice
        yield return new WaitForSeconds(1f);

        // hiện finished_notice
        finished_notice.SetActive(true);
        method.gameObject.SetActive(false);
        cus_replied.gameObject.SetActive(false);
        // đợi 1 giây để người chơi nhìn thấy
        yield return new WaitForSeconds(1f);

        // Spawn cốc sau khi thanh toán xong
        var spawner = FindObjectOfType<SpawnModelsByQuantity>();
        if (spawner != null)
        {
            spawner.SpawnModelsAtFixedPositions();
        }

        // ẩn canvas và UI 
        paymentCanvas.SetActive(false);

        isInside = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && OrderController.orderDone)
        {
            paymentCanvas.SetActive(true);
            method.gameObject.SetActive(true);
            cus_replied.gameObject.SetActive(true);
            cus_replied.text = "";
            finished_notice.SetActive(false);

            isInside = true;
            hasChosen = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            paymentCanvas.SetActive(false);
            isInside = false;
        }
    }
}
