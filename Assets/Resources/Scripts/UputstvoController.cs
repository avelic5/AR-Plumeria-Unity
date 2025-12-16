using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UputstvoController : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button homeButton;   // dugme sa kućicom
    [SerializeField] private Button exitButton;   // X dugme

    [Header("Scene Names")]
    [SerializeField] private string mainMenuSceneName = "SampleScene"; // ime početne scene

    private void Awake()
    {
        if (homeButton != null)
            homeButton.onClick.AddListener(OnHomeButtonPressed);

        if (exitButton != null)
            exitButton.onClick.AddListener(OnExitButtonPressed);
    }

    private void OnDestroy()
    {
        if (homeButton != null)
            homeButton.onClick.RemoveListener(OnHomeButtonPressed);

        if (exitButton != null)
            exitButton.onClick.RemoveListener(OnExitButtonPressed);
    }

    private void OnHomeButtonPressed()
    {
        // vrati korisnika na početni meni
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnExitButtonPressed()
    {
        // izlaz iz aplikacije
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // zaustavi Play mod u editoru
#else
        Application.Quit();                                // ugasi app na telefonu
#endif
    }
}
