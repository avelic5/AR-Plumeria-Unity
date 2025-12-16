using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class PoiSoundToggle_Click : MonoBehaviour, IPointerClickHandler
{
    [Header("Background music")]
    [SerializeField] private string backgroundMusicTag = "Music";

    [Header("POI Sound (Resources path)")]
    [SerializeField] private string poiClipResourcePath = "Audio/poi2_sound";

    private AudioSource backgroundMusic;
    private AudioSource poiSource;
    private Coroutine waitRoutine;

    private bool pausedBgByMe;
    private bool bgWasPlaying;

    private void Awake()
    {
        FindBackground();

        poiSource = GetComponent<AudioSource>();
        if (poiSource == null)
            poiSource = gameObject.AddComponent<AudioSource>();

        poiSource.playOnAwake = false;
        poiSource.loop = false;
        poiSource.spatialBlend = 0f;
    }

    private void FindBackground()
    {
        var go = GameObject.FindGameObjectWithTag(backgroundMusicTag);
        backgroundMusic = go ? go.GetComponent<AudioSource>() : null;

        if (backgroundMusic == null)
            Debug.LogWarning($"[POI] Ne nalazim background AudioSource preko taga '{backgroundMusicTag}'.");
    }

    // ⭐ KLIK / TAP
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("[POI] Sunce kliknuto");

        if (backgroundMusic == null)
            FindBackground();

        if (poiSource.isPlaying)
            StopPoiAndResumeBg();
        else
            PlayPoiAndPauseBg();
    }

    private void PlayPoiAndPauseBg()
    {
        AudioClip clip = Resources.Load<AudioClip>(poiClipResourcePath);
        if (clip == null)
        {
            Debug.LogError($"[POI] Ne mogu ucitati Resources clip: '{poiClipResourcePath}'");
            return;
        }

        if (backgroundMusic != null)
        {
            bgWasPlaying = backgroundMusic.isPlaying;
            backgroundMusic.Pause();
            pausedBgByMe = true;
        }

        poiSource.clip = clip;
        poiSource.Play();

        if (waitRoutine != null)
            StopCoroutine(waitRoutine);

        waitRoutine = StartCoroutine(WaitForPoiEnd());
    }

    private IEnumerator WaitForPoiEnd()
    {
        while (poiSource.isPlaying)
            yield return null;

        ResumeBackground();
    }

    private void StopPoiAndResumeBg()
    {
        if (waitRoutine != null)
            StopCoroutine(waitRoutine);

        poiSource.Stop();
        ResumeBackground();
    }

    private void ResumeBackground()
    {
        if (backgroundMusic != null && pausedBgByMe && bgWasPlaying)
            backgroundMusic.UnPause();

        pausedBgByMe = false;
        bgWasPlaying = false;
    }
}
