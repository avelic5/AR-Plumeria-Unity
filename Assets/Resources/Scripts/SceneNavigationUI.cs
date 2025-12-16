using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneNavigationUI : MonoBehaviour
{
    [Header("Navigation Buttons")]
    [SerializeField] private Button homeButton;
    [SerializeField] private Button nextSceneButton;      // RightScene
    [SerializeField] private Button previousSceneButton;  // LeftScene
    [SerializeField] private Button helpButton;

    [Header("Help UI")]
    [SerializeField] private GameObject helpPanel;
    [SerializeField] private Button closeHelpButton;      // BUTTON U HELP PANELU (vraca nazad na istu scenu)

    [Header("Scene Names")]
    [SerializeField] private string homeSceneName = "SampleScene";
    [SerializeField] private string nextSceneName = "Scena2";
    [SerializeField] private string previousSceneName = "";

    private void Awake()
    {
        if (homeButton != null)
            homeButton.onClick.AddListener(GoHome);

        if (nextSceneButton != null && !string.IsNullOrEmpty(nextSceneName))
            nextSceneButton.onClick.AddListener(GoNextScene);

        if (previousSceneButton != null && !string.IsNullOrEmpty(previousSceneName))
            previousSceneButton.onClick.AddListener(GoPreviousScene);

        if (helpButton != null)
            helpButton.onClick.AddListener(OpenHelp);

        // OVO JE KLJUČ: dugme u help panelu samo zatvara panel (vrati te "nazad")
        if (closeHelpButton != null)
            closeHelpButton.onClick.AddListener(CloseHelp);

        if (helpPanel != null)
            helpPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (homeButton != null)
            homeButton.onClick.RemoveListener(GoHome);

        if (nextSceneButton != null)
            nextSceneButton.onClick.RemoveListener(GoNextScene);

        if (previousSceneButton != null)
            previousSceneButton.onClick.RemoveListener(GoPreviousScene);

        if (helpButton != null)
            helpButton.onClick.RemoveListener(OpenHelp);

        if (closeHelpButton != null)
            closeHelpButton.onClick.RemoveListener(CloseHelp);
    }

    private void GoHome() => SceneManager.LoadScene(homeSceneName);

    private void GoNextScene()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
    }

    private void GoPreviousScene()
    {
        if (!string.IsNullOrEmpty(previousSceneName))
            SceneManager.LoadScene(previousSceneName);
    }

    private void OpenHelp()
    {
        if (helpPanel != null)
            helpPanel.SetActive(true);
    }

    private void CloseHelp()
    {
        if (helpPanel != null)
            helpPanel.SetActive(false);
    }
}
