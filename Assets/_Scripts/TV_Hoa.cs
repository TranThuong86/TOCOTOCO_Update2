using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.Audio;

public class TV_Hoa : MonoBehaviour
{
    [Header("References")]
    public GameObject screen;           // Cái quad/plane làm màn hình
    public VideoPlayer videoPlayer;     // VideoPlayer component (tự add nếu chưa có)
    public VideoClip[] videos;          // Kéo video vào đây trong Inspector
    public AudioMixer mixer;            // Gắn AudioMixer có expose parameter

    [Header("States")]
    private bool isOn = false;          // TV đang bật hay tắt
    private bool isPlaying = false;     // Đang play hay pause
    private int currentVideo = 0;       // Video hiện tại
    private bool isMuted = false;       // TV có đang mute không

    private int valueVolume;
    void Awake()
    {
        // Nếu quên gán VideoPlayer thì tự add
        if (videoPlayer == null && screen != null)
        {
            videoPlayer = screen.GetComponent<VideoPlayer>();
            if (videoPlayer == null)
                videoPlayer = screen.AddComponent<VideoPlayer>();
        }

        // Setup cơ bản cho VideoPlayer
        if (videoPlayer != null)
        {
            videoPlayer.playOnAwake = false;
            videoPlayer.isLooping = true;
            videoPlayer.renderMode = VideoRenderMode.MaterialOverride;
            videoPlayer.targetMaterialRenderer = screen.GetComponent<Renderer>();
            videoPlayer.targetMaterialProperty = "_MainTex";
        }
    }

    void Start()
    {
        CloseTV();
    }

    void Update()
    {
        // Bật / Tắt TV bằng phím T
        if (Input.GetKeyDown(KeyCode.T))
        {
            if (!isOn)
            {
                OpenTV();
                PlayVideo(0);   // bật mặc định video 1
                isOn = true;
                isPlaying = true;
            }
            else
            {
                CloseTV();
                isOn = false;
                isPlaying = false;
            }
        }

        // Chuyển video bằng phím N (next video)
        if (Input.GetKeyDown(KeyCode.N) && isOn)
        {
            currentVideo++;
            if (currentVideo >= videos.Length) currentVideo = 0;
            PlayVideo(currentVideo);
            isPlaying = true;
        }
        else if (Input.GetKeyDown(KeyCode.P) && isOn)
        {
            currentVideo--;
            if (currentVideo < 0) currentVideo = videos.Length - 1;
            PlayVideo(currentVideo);
            isPlaying = true;
        }

        // Play / Pause bằng phím Space
        if (Input.GetKeyDown(KeyCode.Space) && isOn)
        {
            if (isPlaying)
            {
                PauseVideo();
                isPlaying = false;
            }
            else
            {
                ResumeVideo();
                isPlaying = true;
            }
        }

        // Mute / Unmute bằng phím M
        if (Input.GetKeyDown(KeyCode.M) && isOn)
        {
            ToggleMute();
        }
        if (Input.GetKeyDown(KeyCode.H))
        {
            IncreaseVolume();
        }
        else if (Input.GetKeyDown(KeyCode.L)){
            DicreaseVolume();
        }
    }

    private void OpenTV()
    {
        if (screen != null) screen.SetActive(true);
        Debug.Log("OpenTV");
    }

    private void CloseTV()
    {
        if (videoPlayer != null && videoPlayer.isPlaying)
            videoPlayer.Stop();

        if (screen != null) screen.SetActive(false);
        Debug.Log("CloseTV");
    }
    private void PlayVideo(int index)
    {
        if (videoPlayer == null || videos.Length == 0) return;
        if (index < 0 || index >= videos.Length) return;
        videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
        videoPlayer.EnableAudioTrack(0, true);
        videoPlayer.SetTargetAudioSource(0, GetComponent<AudioSource>());
        videoPlayer.Stop();               
        videoPlayer.clip = videos[index]; 
        videoPlayer.Play();               

        Debug.Log("Play video " + index);
    }

    private void PauseVideo()
    {
        if (videoPlayer != null) videoPlayer.Pause();
        Debug.Log("PauseVideo");
    }

    private void ResumeVideo()
    {
        if (videoPlayer != null) videoPlayer.Play();
        Debug.Log("ResumeVideo");
    }

    private void ToggleMute()
    {
        if (mixer == null) return;

        if (isMuted)
        {
            mixer.SetFloat("Music", 0f);   // mở lại
            Debug.Log("Unmute");
            isMuted = false;
        }
        else
        {
            mixer.SetFloat("Music", -80f); // tắt
            Debug.Log("Mute");
            isMuted = true;
        }
    }
    private void IncreaseVolume(){
        valueVolume += 10;
        if (valueVolume > 0)
            valueVolume = 0;
        mixer.SetFloat("Music", valueVolume);
    }
    private void DicreaseVolume(){
        valueVolume -= 10;
        if (valueVolume <= -80)
            valueVolume = -80;
        mixer.SetFloat("Music", valueVolume);
    }
}
