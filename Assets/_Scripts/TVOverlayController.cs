using UnityEngine;

public class TVOverlayController : MonoBehaviour
{
    public TVController tv;
    public GameObject overlayCanvas; // gán TVOverlayCanvas

    void Start()
    {
        overlayCanvas.SetActive(false);
    }

    void Update()
    {
        // toggle overlay bằng E
        if (Input.GetKeyDown(KeyCode.E))
            overlayCanvas.SetActive(!overlayCanvas.activeSelf);

        if (!overlayCanvas.activeSelf) return;

        // phím tắt điều khiển
        if (Input.GetKeyDown(KeyCode.P)) tv.TogglePower();
        if (Input.GetKeyDown(KeyCode.A)) tv.PrevChannel();
        if (Input.GetKeyDown(KeyCode.D)) tv.NextChannel();
        if (Input.GetKeyDown(KeyCode.Space)) tv.TogglePlayPause();
        if (Input.GetKeyDown(KeyCode.M)) tv.ToggleMute();
        if (Input.GetKeyDown(KeyCode.Equals)) tv.SetVolume(tv.volume + 0.05f); // +
        if (Input.GetKeyDown(KeyCode.Minus)) tv.SetVolume(tv.volume - 0.05f);  // -
    }
}
