using UnityEngine;

public class FlowerClick : MonoBehaviour
{
    private PlumeriaSwitcher switcher;

    private void Awake()
    {
        switcher = GetComponentInParent<PlumeriaSwitcher>();
    }

    private void Update()
    {
        // Radi i u Editoru (klik mišem)
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            TryHit(Input.mousePosition);
        }
#else
        // Radi na Androidu (dodir)
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            TryHit(Input.GetTouch(0).position);
        }
#endif
    }

    private void TryHit(Vector2 screenPos)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            // da li je kliknuta ova biljka ili njen child
            if (hit.transform == transform || hit.transform.IsChildOf(transform))
            {
                if (switcher != null)
                    switcher.ToggleFlower();
            }
        }
    }
}
