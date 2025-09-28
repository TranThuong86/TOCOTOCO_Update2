using UnityEngine;
using UnityEngine.Video;

public class TVController : MonoBehaviour
{
    [Header("Screen")]
    public Renderer screenRenderer; // gán Screen_Quad.GetComponent<Renderer>()
    public string screenTextureProperty = "_MainTex"; // URP có thể là "_BaseMap"

    [Header("Channels")]
    public VideoClip[] videoChannels; // các video
    public Texture[] imageChannels; // nếu muốn kênh là ảnh tĩnh

    [Header("Audio")]
    public AudioSource tvAudioSource;
    [Range(0f,1f)] public float volume = 0.8f;
    public bool muted = false;

    [Header("Power")]
    public bool isOn = true;

    private VideoPlayer vp;
    private int currentChannel = 0;

    void Awake()
    {
        SetupVideoPlayer();
        ApplyPowerState(isOn);
    }

    void Update()
    {
        if (tvAudioSource != null)
            tvAudioSource.volume = muted ? 0f : volume;
    }

    void SetupVideoPlayer()
    {
        vp = GetComponent<VideoPlayer>();
        if (vp == null) vp = gameObject.AddComponent<VideoPlayer>();

        vp.playOnAwake = false;
        vp.isLooping = true;
        vp.renderMode = VideoRenderMode.MaterialOverride;
        vp.targetMaterialRenderer = screenRenderer;
        vp.targetMaterialProperty = screenTextureProperty;
        vp.audioOutputMode = VideoAudioOutputMode.AudioSource;

        if (tvAudioSource != null)
            vp.SetTargetAudioSource(0, tvAudioSource);
    }

    int GetTotalChannels()
    {
        int v = videoChannels != null ? videoChannels.Length : 0;
        int t = imageChannels != null ? imageChannels.Length : 0;
        return Mathf.Max(v, t);
    }

    public void PlayChannel(int index)
    {
        int total = GetTotalChannels();
        if (total == 0) return;
        currentChannel = Mathf.Clamp(index, 0, total - 1);

        // ưu tiên video nếu có
        if (videoChannels != null && currentChannel < videoChannels.Length && videoChannels[currentChannel] != null)
        {
            vp.clip = videoChannels[currentChannel];
            vp.Play();
            if (tvAudioSource != null && !tvAudioSource.isPlaying)
                tvAudioSource.Play();
        }
        else if (imageChannels != null && currentChannel < imageChannels.Length && imageChannels[currentChannel] != null)
        {
            StopVideo();
            if (screenRenderer != null && screenRenderer.material.HasProperty(screenTextureProperty))
            {
                screenRenderer.material.SetTexture(screenTextureProperty, imageChannels[currentChannel]);
            }
        }
        else
        {
            StopVideo();
            if (screenRenderer != null && screenRenderer.material.HasProperty(screenTextureProperty))
                screenRenderer.material.SetTexture(screenTextureProperty, Texture2D.blackTexture);
        }
    }

    public void NextChannel()
    {
        int total = GetTotalChannels();
        if (total == 0) return;
        PlayChannel((currentChannel + 1) % total);
    }

    public void PrevChannel()
    {
        int total = GetTotalChannels();
        if (total == 0) return;
        PlayChannel((currentChannel - 1 + total) % total);
    }

    public void TogglePower()
    {
        SetPower(!isOn);
    }

    public void SetPower(bool on)
    {
        isOn = on;
        ApplyPowerState(on);
    }

    void ApplyPowerState(bool on)
    {
        if (!on)
        {
            // tắt màn hình
            StopVideo();
            if (screenRenderer != null && screenRenderer.material.HasProperty(screenTextureProperty))
                screenRenderer.material.SetTexture(screenTextureProperty, Texture2D.blackTexture);
        }
        else
        {
            // bật: show kênh hiện tại
            PlayChannel(currentChannel);
        }
    }

    public void TogglePlayPause()
    {
        if (vp == null) return;
        if (vp.isPlaying) vp.Pause();
        else vp.Play();
    }

    public void StopVideo()
    {
        if (vp != null && vp.isPlaying) vp.Stop();
        if (tvAudioSource != null && tvAudioSource.isPlaying) tvAudioSource.Stop();
    }

    public void SetVolume(float v)
    {
        volume = Mathf.Clamp01(v);
        if (tvAudioSource != null) tvAudioSource.volume = muted ? 0f : volume;
    }

    public void ToggleMute()
    {
        muted = !muted;
        if (tvAudioSource != null) tvAudioSource.volume = muted ? 0f : volume;
    }

    public int GetCurrentChannelIndex()
    {
        return currentChannel;
    }

    public bool IsPlaying()
    {
        return vp != null && vp.isPlaying;
    }
}
