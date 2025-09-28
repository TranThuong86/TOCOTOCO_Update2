using UnityEngine;

public class TVProximityInteractor : MonoBehaviour
{
    public TVController tv;
    public GameObject remoteCanvas; // UI điều khiển TV
    public GameObject hintUI;       // UI gợi ý "Press R"

    private bool isNear = false;

    void Start()
    {
        if (hintUI) hintUI.SetActive(false);
        if (remoteCanvas) remoteCanvas.SetActive(false);
    }

    void Update()
    {
        if (isNear && Input.GetKeyDown(KeyCode.R))
        {
            
                bool newState = !remoteCanvas.activeSelf;
                remoteCanvas.SetActive(newState);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isNear = true;
            if (hintUI) hintUI.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isNear = false;
            if (hintUI) hintUI.SetActive(false);
            if (remoteCanvas) remoteCanvas.SetActive(false);
        }
    }
}
