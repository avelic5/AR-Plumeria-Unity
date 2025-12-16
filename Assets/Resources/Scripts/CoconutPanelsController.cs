using UnityEngine;
using UnityEngine.Video;

public class CoconutPanelsController : MonoBehaviour
{
    [Header("Panels (GameObjects)")]
    [SerializeField] private GameObject panel1;
    [SerializeField] private GameObject panel2;

    private VideoPlayer video1;
    private VideoPlayer video2;

    private bool shown = false;

    private void Awake()
    {
        // Automatski nađi VideoPlayer na panelima
        if (panel1 != null) video1 = panel1.GetComponent<VideoPlayer>();
        if (panel2 != null) video2 = panel2.GetComponent<VideoPlayer>();

        // Na startu sakrij panele (opciono, ali preporučeno)
        if (panel1 != null) panel1.SetActive(false);
        if (panel2 != null) panel2.SetActive(false);
    }

    public void TogglePanels()
    {
        shown = !shown;

        if (panel1 != null) panel1.SetActive(shown);
        if (panel2 != null) panel2.SetActive(shown);

        if (!shown)
        {
            StopVideo(video1);
            StopVideo(video2);
        }
    }

    private void StopVideo(VideoPlayer vp)
    {
        if (vp == null) return;
        vp.Pause();
        vp.time = 0;
        vp.Stop();
    }
}
