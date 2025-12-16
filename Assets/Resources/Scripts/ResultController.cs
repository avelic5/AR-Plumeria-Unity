using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class ResultController : MonoBehaviour
{
    [Header("UI elementi")]
    [SerializeField] private TMP_Text resultText;

    [Header("Dugmad")]
    [SerializeField] private Button backToMenuButton;   // Nazad na početnu
    [SerializeField] private Button retryButton;        // Pokušaj ponovo
    [SerializeField] private Button homeButton;          // Ikonica kućice
    [SerializeField] private Button exitButton;          // Dugme X gore desno

    [Header("Nazivi scena")]
    [SerializeField] private string mainMenuSceneName = "SampleScene";
    [SerializeField] private string quizSceneName = "KvizScene";

    private void Start()
    {
        // Učitamo rezultat iz QuizResultStore
        int correct = QuizResultStore.CorrectAnswers;
        int total = QuizResultStore.TotalQuestions;

        // Postavimo tekst rezultata
        if (total > 0 && correct >= 3)
        {
            resultText.text = $"Svaka čast, dobro odrađen kviz!\nTačnih odgovora: {correct}/{total}";
        }
        else
        {
            resultText.text = $"Završio si kviz.\nTačnih odgovora: {correct}/{total}\nPokušaj ponovno!";
        }

        // Povezivanje dugmadi
        backToMenuButton.onClick.AddListener(() => SceneManager.LoadScene(mainMenuSceneName));
        retryButton.onClick.AddListener(() => SceneManager.LoadScene(quizSceneName));
        homeButton.onClick.AddListener(() => SceneManager.LoadScene(mainMenuSceneName));
        exitButton.onClick.AddListener(ExitApp);
    }

    private void ExitApp()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // stop play mode u editoru
#else
        Application.Quit();                                // zatvara app na telefonu
#endif
    }
}
