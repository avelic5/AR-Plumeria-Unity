using UnityEngine;
using UnityEngine.EventSystems;

public class CoconutClick : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private CoconutPanelsController controller;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (controller != null) controller.TogglePanels();
    }
}
