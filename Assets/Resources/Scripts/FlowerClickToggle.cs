using UnityEngine;
using UnityEngine.EventSystems;

public class FlowerClickToggle : MonoBehaviour, IPointerDownHandler
{
    private PlumeriaSwitcher switcher;

    private void Awake()
    {
        switcher = GetComponentInParent<PlumeriaSwitcher>();
        if (switcher == null)
            Debug.LogError("PlumeriaSwitcher nije pronađen u parentu!");
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("Klik na model: " + gameObject.name);
        switcher.ToggleFlower();
    }
}
