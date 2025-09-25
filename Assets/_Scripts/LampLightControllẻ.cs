// LampLightController.cs
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class LampLightController : MonoBehaviour
{
    [Header("Light settings")]
    public bool createChildLightIfMissing = true;
    public Light existingLight; // kéo thả Light (nếu đã có)
    public LightType lightType = LightType.Point;
    public Color lightColor = Color.white;
    [Range(0f, 10f)] public float intensity = 1f;
    public float range = 5f;
    public bool castShadows = true;

    [Header("Emission (material)")]
    public bool enableEmission = true;
    [Range(0f, 8f)] public float emissionMultiplier = 1f; // cường độ emission

    Light runtimeLight;
    Material matInstance;

    void Awake()
    {
        SetupLight();
        SetupMaterial();
        ApplyLightAndEmission();
    }

    void SetupLight()
    {
        if (existingLight != null)
        {
            runtimeLight = existingLight;
        }
        else if (createChildLightIfMissing)
        {
            // tìm child Light có sẵn
            runtimeLight = GetComponentInChildren<Light>();
            if (runtimeLight == null)
            {
                GameObject go = new GameObject(gameObject.name + "_Light");
                go.transform.SetParent(transform, false);
                go.transform.localPosition = Vector3.zero; // chỉnh khi cần
                runtimeLight = go.AddComponent<Light>();
            }
        }
        else
        {
            runtimeLight = null;
        }

        if (runtimeLight != null)
        {
            runtimeLight.type = lightType;
            runtimeLight.color = lightColor;
            runtimeLight.intensity = intensity;
            runtimeLight.range = range;
            runtimeLight.shadows = castShadows ? LightShadows.Soft : LightShadows.None;
        }
    }

    void SetupMaterial()
    {
        var mr = GetComponent<MeshRenderer>();
        if (mr != null)
        {
            // tạo instance để không thay đổi material gốc (edit-time)
            matInstance = mr.material;
        }
    }

    public void ApplyLightAndEmission()
    {
        if (runtimeLight != null)
        {
            runtimeLight.color = lightColor;
            runtimeLight.intensity = intensity;
            runtimeLight.range = range;
        }

        if (matInstance != null)
        {
            if (enableEmission)
            {
                // bật emission shader keyword, hoạt với Standard/URP shaders
                if (!matInstance.IsKeywordEnabled("_EMISSION"))
                    matInstance.EnableKeyword("_EMISSION");

                Color emissionColor = lightColor * Mathf.LinearToGammaSpace(emissionMultiplier * intensity);
                // trường hợp shader URP/HD tên property có thể khác nhưng _EmissionColor thường works
                matInstance.SetColor("_EmissionColor", emissionColor);
            }
            else
            {
                if (matInstance.IsKeywordEnabled("_EMISSION"))
                    matInstance.DisableKeyword("_EMISSION");
                matInstance.SetColor("_EmissionColor", Color.black);
            }
        }
    }

#if UNITY_EDITOR
    // Khi thay đổi giá trị trong Inspector, cập nhật luôn để test nhanh
    void OnValidate()
    {
        if (Application.isPlaying) return;
        // try to show changes in editor
        SetupLight();
        SetupMaterial();
        ApplyLightAndEmission();
    }
#endif
}
