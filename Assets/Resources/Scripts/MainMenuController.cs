using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Background")]
    [SerializeField] private Image backgroundImage;   // UI Image na Canvasu
    [SerializeField] private Sprite backgroundSprite; // background.png

    [Header("Buttons")]
    [SerializeField] private Button arButton;
    [SerializeField] private Button kvizButton;
    [SerializeField] private Button uputstvoButton;
    [SerializeField] private Button exitButton;

    [Header("Scene Names")]
    [Tooltip("Ime AR scene (mora biti dodana u Build Settings).")]
    [SerializeField] private string arSceneName = "FlowerSelectScene";

    [Tooltip("Ime scene za kviz.")]
    [SerializeField] private string kvizSceneName = "KvizScene";

    [Tooltip("Ime scene sa uputstvom.")]
    [SerializeField] private string uputstvoSceneName = "UputstvoScene";

    private void Awake()
    {
        // Postavi pozadinsku sliku
        if (backgroundImage != null && backgroundSprite != null)
        {
            backgroundImage.sprite = backgroundSprite;
            // želimo da potpuno ispuni ekran
            backgroundImage.preserveAspect = false;
        }

        // Poveži dugmad s funkcijama
        if (arButton != null)       arButton.onClick.AddListener(OnARButtonPressed);
        if (kvizButton != null)     kvizButton.onClick.AddListener(OnKvizButtonPressed);
        if (uputstvoButton != null) uputstvoButton.onClick.AddListener(OnUputstvoButtonPressed);
        if (exitButton != null)     exitButton.onClick.AddListener(OnExitButtonPressed);
    }

    private void OnDestroy()
    {
        // Čišćenje listenera (nije nužno, ali je uredno)
        if (arButton != null)       arButton.onClick.RemoveListener(OnARButtonPressed);
        if (kvizButton != null)     kvizButton.onClick.RemoveListener(OnKvizButtonPressed);
        if (uputstvoButton != null) uputstvoButton.onClick.RemoveListener(OnUputstvoButtonPressed);
        if (exitButton != null)     exitButton.onClick.RemoveListener(OnExitButtonPressed);
    }

    // --- Dugmad ---

    private void OnARButtonPressed()
    {
        Debug.Log("AR dugme pritisnuto");

        if (!string.IsNullOrEmpty(arSceneName))
        {
            SceneManager.LoadScene(arSceneName);
        }
        else
        {
            Debug.LogWarning("AR scena nije postavljena u MainMenuController!");
        }
    }

    private void OnKvizButtonPressed()
    {
        Debug.Log("Kviz dugme pritisnuto");

        if (!string.IsNullOrEmpty(kvizSceneName))
        {
            SceneManager.LoadScene(kvizSceneName);
        }
        else
        {
            Debug.LogWarning("Kviz scena nije postavljena u MainMenuController!");
        }
    }

    private void OnUputstvoButtonPressed()
    {
        Debug.Log("Uputstvo dugme pritisnuto");

        if (!string.IsNullOrEmpty(uputstvoSceneName))
        {
            SceneManager.LoadScene(uputstvoSceneName);
        }
        else
        {
            Debug.LogWarning("Uputstvo scena nije postavljena u MainMenuController!");
        }
    }

    private void OnExitButtonPressed()
    {
        Debug.Log("Exit dugme pritisnuto");

        #if UNITY_EDITOR
        // U editoru samo zaustavi Play mode
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        // Na telefonu / buildu zatvori aplikaciju
        Application.Quit();
        #endif
    }
}
