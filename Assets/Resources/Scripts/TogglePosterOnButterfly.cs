using UnityEngine;
using UnityEngine.EventSystems;

public class TogglePosterOnButterfly : MonoBehaviour, IPointerDownHandler
{
    [Header("3D poster (Quad) koji se pali/gasi")]
    public GameObject poster;

    // Ovo se pozove svaki put kad se ImageTarget prepozna
    // i leptir postane aktivan u sceni.
    private void OnEnable()
    {
        if (poster != null)
            poster.SetActive(false);
    }

    // Klik / tap na leptira
    public void OnPointerDown(PointerEventData eventData)
    {
        if (poster == null) return;

        poster.SetActive(!poster.activeSelf);
    }
}
