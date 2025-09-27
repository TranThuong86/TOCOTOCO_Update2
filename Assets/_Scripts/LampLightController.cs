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
        ApplyLightAndEmission(true); // bật lúc đầu theo isOn
    }

    void SetupLight()
    {
        if (existingLight != null)
        {
            runtimeLight = existingLight;
        }
        else if (createChildLightIfMissing)
        {
            runtimeLight = GetComponentInChildren<Light>();
            if (runtimeLight == null)
            {
                GameObject go = new GameObject(gameObject.name + "_Light");
                go.transform.SetParent(transform, false);
                go.transform.localPosition = Vector3.zero;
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
            if (Application.isPlaying)
                matInstance = mr.material; // runtime: tạo instance riêng
            else
                matInstance = mr.sharedMaterial; // edit mode: dùng sharedMaterial
        }
    }

    public void ApplyLightAndEmission(bool enabled)
    {
        if (runtimeLight != null)
            runtimeLight.enabled = enabled;

        if (matInstance != null)
        {
            if (enableEmission)
            {
                if (!matInstance.IsKeywordEnabled("_EMISSION"))
                    matInstance.EnableKeyword("_EMISSION");

                Color emissionColor = enabled ? lightColor * Mathf.LinearToGammaSpace(emissionMultiplier * intensity) : Color.black;
                matInstance.SetColor("_EmissionColor", emissionColor);
            }
            else
            {
                matInstance.SetColor("_EmissionColor", Color.black);
            }
        }
    }

    public void SetLightEnabled(bool enabled)
    {
        ApplyLightAndEmission(enabled);
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (Application.isPlaying) return;
        SetupLight();
        SetupMaterial();
        ApplyLightAndEmission(true);
    }
#endif
}
