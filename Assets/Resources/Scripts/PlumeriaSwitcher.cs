using UnityEngine;

public class PlumeriaSwitcher : MonoBehaviour
{
    [Header("Modeli (child objekti)")]
    public GameObject rozi;
    public GameObject bijeli;

    private void Start()
    {
        ApplySelection();
    }

    private void ApplySelection()
    {
        bool isPink = FlowerSelection.CurrentFlower == FlowerType.Pink;

        if (rozi != null) rozi.SetActive(isPink);
        if (bijeli != null) bijeli.SetActive(!isPink);
    }

    public void ToggleFlower()
    {
        FlowerSelection.CurrentFlower =
            (FlowerSelection.CurrentFlower == FlowerType.Pink)
            ? FlowerType.Yellow
            : FlowerType.Pink;

        ApplySelection();
    }
}
