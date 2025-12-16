using UnityEngine;

public class FlowerTouchRaycast : MonoBehaviour
{
    private Camera arCamera;
    private PlumeriaSwitcher switcher;

    private void Awake()
    {
        arCamera = Camera.main;
        switcher = GetComponent<PlumeriaSwitcher>();
    }

    private void Update()
    {
        if (arCamera == null || switcher == null)
            return;

        // --- TOUCH (ANDROID) ---
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                TryRaycast(touch.position);
            }
        }

#if UNITY_EDITOR
        // --- MOUSE (EDITOR TEST) ---
        if (Input.GetMouseButtonDown(0))
        {
            TryRaycast(Input.mousePosition);
        }
#endif
    }

    private void TryRaycast(Vector2 screenPos)
    {
        Ray ray = arCamera.ScreenPointToRay(screenPos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            // POŠTO COLLIDER POSTOJI SAMO NA PARENTU
            if (hit.collider.gameObject == gameObject)
            {
                switcher.ToggleFlower();
            }
        }
    }
}
