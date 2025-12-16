using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FlowerSelectController : MonoBehaviour
{
    [Header("Dugmad za izbor cvijeta")]
    [SerializeField] private Button pinkFlowerButton;
    [SerializeField] private Button yellowFlowerButton;

    [Header("Navigacija")]
    [SerializeField] private Button homeButton;
    [SerializeField] private Button exitButton;

    [Header("Nazivi scena")]
    [SerializeField] private string mainMenuSceneName = "SampleScene";
    [SerializeField] private string arSceneName = "Scena1";   // prva AR scena, kasnije je praviš

    private void Start()
    {
        if (pinkFlowerButton != null)
            pinkFlowerButton.onClick.AddListener(() => OnFlowerChosen(FlowerType.Pink));

        if (yellowFlowerButton != null)
            yellowFlowerButton.onClick.AddListener(() => OnFlowerChosen(FlowerType.Yellow));

        if (homeButton != null)
            homeButton.onClick.AddListener(() => SceneManager.LoadScene(mainMenuSceneName));

        if (exitButton != null)
            exitButton.onClick.AddListener(ExitApp);
    }

    private void OnFlowerChosen(FlowerType type)
    {
        // zapamti izbor
        FlowerSelection.CurrentFlower = type;
        Debug.Log("Izabran cvijet: " + type);

        // idi na AR scenu (kad je budeš imao)
        if (!string.IsNullOrEmpty(arSceneName))
        {
            SceneManager.LoadScene(arSceneName);
        }
    }

    private void ExitApp()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
