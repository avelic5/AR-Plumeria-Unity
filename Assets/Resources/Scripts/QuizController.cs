using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class QuizController : MonoBehaviour
{
    [System.Serializable]
    private class Question
    {
        public string text;
        public string[] answers;
        public int correctIndex;
    }

    [Header("UI elementi za prikaz pitanja")]
    [SerializeField] private TMP_Text questionText;

    [SerializeField] private Button[] answerButtons;     
    [SerializeField] private TMP_Text[] answerTexts;     
    [SerializeField] private Image[] answerBackgrounds;  

    [Header("Navigacija")]
    [SerializeField] private Button homeButton;
    [SerializeField] private Button exitButton;

    [Header("Scene nazivi")]
    [SerializeField] private string mainMenuSceneName = "SampleScene";
    [SerializeField] private string resultSceneName = "ResultScene";

    [Header("Boje za odgovore")]
    [SerializeField] private Color correctColor = new Color(0.1f, 0.7f, 0.1f, 1f);
    [SerializeField] private Color wrongColor = new Color(0.8f, 0.2f, 0.2f, 1f);

    private Color defaultAnswerColor;

    private Question[] questions;
    private int currentQuestionIndex = 0;
    private int correctAnswersCount = 0;
    private bool questionAnswered = false;

    private void Awake()
    {
        if (answerBackgrounds != null && answerBackgrounds.Length > 0)
            defaultAnswerColor = answerBackgrounds[0].color;

        questions = new Question[]
        {
            new Question
            {
                text = "Koji je drugi naziv za biljku plumeriju?",
                answers = new string[]{ "Frangipani", "Jasmin", "Kamelija", "Gardenija" },
                correctIndex = 0
            },
            new Question
            {
                text = "Iz kojeg podneblja plumerija prirodno potiče?",
                answers = new string[]{  "Skandinavije","Tropske Amerike", "Srednje Evrope", "Sjeverne Afrike" },
                correctIndex = 1
            },
            new Question
            {
                text = "Za šta se plumerija često koristi u havajskoj kulturi?",
                answers = new string[]{  "Za začin u hrani", "Kao sobna kaktus biljka","Za vijence od cvijeća (lei)", "Za izradu papira" },
                correctIndex = 2
            },
            new Question
            {
                text = "Šta je karakteristično za miris plumerije?",
                answers = new string[]{ "Jak i sladak miris, posebno uvečer", "Nema mirisa", "Miris na dim", "Vrlo oštar i neprijatan miris" },
                correctIndex = 0
            }
        };
    }

    private void Start()
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i;
            answerButtons[i].onClick.AddListener(() => OnAnswerSelected(index));
        }

        if (homeButton != null)
            homeButton.onClick.AddListener(() => SceneManager.LoadScene(mainMenuSceneName));

        if (exitButton != null)
            exitButton.onClick.AddListener(ExitApp);

        LoadQuestion();
    }

    private void LoadQuestion()
    {
        questionAnswered = false;

        foreach (var img in answerBackgrounds)
            img.color = defaultAnswerColor;

        Question q = questions[currentQuestionIndex];
        questionText.text = q.text;

        for (int i = 0; i < 4; i++)
        {
            answerTexts[i].text = q.answers[i];
            answerButtons[i].interactable = true;
        }
    }

    private void OnAnswerSelected(int index)
    {
        if (questionAnswered)
            return;

        questionAnswered = true;

        Question q = questions[currentQuestionIndex];

        foreach (var btn in answerButtons)
            btn.interactable = false;

        if (index == q.correctIndex)
        {
            correctAnswersCount++;
            answerBackgrounds[index].color = correctColor;
        }
        else
        {
            answerBackgrounds[index].color = wrongColor;
            answerBackgrounds[q.correctIndex].color = correctColor;
        }

        if (currentQuestionIndex < questions.Length - 1)
            Invoke(nameof(NextQuestion), 0.8f);
        else
            Invoke(nameof(FinishQuiz), 0.8f);
    }

    private void NextQuestion()
    {
        currentQuestionIndex++;
        LoadQuestion();
    }

    private void FinishQuiz()
    {
        QuizResultStore.CorrectAnswers = correctAnswersCount;
        QuizResultStore.TotalQuestions = questions.Length;

        SceneManager.LoadScene(resultSceneName);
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
