using UnityEngine;
using UnityEngine.UI;

public class TVRemoteUI : MonoBehaviour
{
    public TVController tv;
    public Text powerText;
    public Text channelText;
    public Slider volumeSlider;
    public Text muteText;
    public Text playPauseText; // hiển thị Play / Pause

    void Start()
    {
        RefreshUI();
        if (volumeSlider != null) volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
    }

    void OnEnable()
    {
        RefreshUI();
    }

    public void OnPowerPressed()
    {
        tv.TogglePower();
        RefreshUI();
    }

    public void OnNextChannel()
    {
        tv.NextChannel();
        RefreshUI();
    }

    public void OnPrevChannel()
    {
        tv.PrevChannel();
        RefreshUI();
    }

    public void OnPlayPausePressed()
    {
        tv.TogglePlayPause();
        RefreshUI();
    }

    public void OnMutePressed()
    {
        tv.ToggleMute();
        RefreshUI();
    }

    public void OnVolumeChanged(float v)
    {
        tv.SetVolume(v);
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (tv == null) return;
        if (powerText != null) powerText.text = tv.isOn ? "ON" : "OFF";
        if (channelText != null) channelText.text = "Channel: " + tv.GetCurrentChannelIndex();
        if (volumeSlider != null) volumeSlider.value = tv.volume;
        if (muteText != null) muteText.text = tv.muted ? "Muted" : "Sound";
        if (playPauseText != null) playPauseText.text = tv.IsPlaying() ? "Pause" : "Play";
    }
}
