using UnityEngine;

public class FaucetController : MonoBehaviour
{
    [Header("Particle System")]
    public ParticleSystem waterParticle;  // gắn trên thân vòi (parent)

    [Header("Nút vòi")]
    public Transform faucetHandle;        // nút tay cầm (child)

    [Header("Cài đặt xoay")]
    public float closedAngle = 0f;        // góc đóng (trục Z)
    public float openAngle = 90f;         // góc mở (trục Z)
    public float rotateSpeed = 180f;      // độ/giây khi xoay nút

    private bool isOpen = false;          // trạng thái nước
    private float targetAngle;            // góc mục tiêu nút vòi

    void Start()
    {
        if (waterParticle == null)
            waterParticle = GetComponentInParent<ParticleSystem>();

        targetAngle = closedAngle;
        SetHandleRotation(closedAngle);

        if (waterParticle != null)
            waterParticle.Stop();
    }

    void Update()
    {
        // Ấn phím V để bật/tắt nước
        if (Input.GetKeyDown(KeyCode.V))
        {
            ToggleWater();
        }

        // Xoay nút về góc mục tiêu (trục Z)
        float currentZ = faucetHandle.localEulerAngles.z;
        if (currentZ > 180f) currentZ -= 360f;
        if (Mathf.Abs(currentZ - targetAngle) > 0.1f)
        {
            float newZ = Mathf.MoveTowards(currentZ, targetAngle, rotateSpeed * Time.deltaTime);
            SetHandleRotation(newZ);
        }
    }

    // Bật/tắt nước
    public void ToggleWater()
    {
        isOpen = !isOpen;
        targetAngle = isOpen ? openAngle : closedAngle;

        if (waterParticle != null)
        {
            if (isOpen) waterParticle.Play();
            else waterParticle.Stop();
        }
    }

    // Cập nhật góc nút vòi (trục Z)
    private void SetHandleRotation(float zAngle)
    {
        Vector3 handleEuler = faucetHandle.localEulerAngles;
        handleEuler.z = zAngle;
        faucetHandle.localEulerAngles = handleEuler;
    }
}
