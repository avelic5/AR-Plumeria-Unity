using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Video;
using System.Collections.Generic;

public class PanelVideoToggle : MonoBehaviour, IPointerClickHandler
{
    private static List<PanelVideoToggle> allVideos = new List<PanelVideoToggle>();

    private VideoPlayer vp;

    private void Awake()
    {
        vp = GetComponent<VideoPlayer>();
        allVideos.Add(this);
    }

    private void OnDestroy()
    {
        allVideos.Remove(this);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (vp == null) return;

        if (vp.isPlaying)
        {
            vp.Pause();
        }
        else
        {
            // zaustavi sve ostale videe
            foreach (PanelVideoToggle video in allVideos)
            {
                if (video != this && video.vp != null && video.vp.isPlaying)
                {
                    video.vp.Pause();
                }
            }

            vp.Play();
        }
    }
}
