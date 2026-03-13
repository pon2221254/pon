using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class QuizController : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI progressText;
    public Button[] answerButtons;

    void Start()
    {
        
        if (GameManager.Instance.GetCurrentIndex() == 0 &&
            GameManager.Instance.GetTotalQuestions() == 0)
        {
            Debug.LogError("Вопросы не инициализированы! Загрузите MainMenu сначала.");
            return;
        }

        ShowQuestion();
    }

    void ShowQuestion()
    {
        QuestionData q = GameManager.Instance.GetCurrentQuestion();
        questionText.text = q.questionText;

        int current = GameManager.Instance.GetCurrentIndex();
        int total = GameManager.Instance.GetTotalQuestions();
        progressText.text = $"Вопрос {current + 1}/{total}";

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i;
            answerButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = q.answers[i];
            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => OnAnswerClicked(index));
        }
    }

    void OnAnswerClicked(int index)
    {
        bool hasMore = GameManager.Instance.SubmitAnswer(index);

        if (hasMore)
        {
            ShowQuestion();
        }
        else
        {
            GameManager.Instance.SaveScore();
            SceneManager.LoadScene("ResultScene");
        }
    }
} 