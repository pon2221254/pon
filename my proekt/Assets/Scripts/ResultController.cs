using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class ResultController : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bestScoreText;
    public Button restartButton;
    public Button menuButton;

    void Start()
    {
        int score = GameManager.Instance.GetScore();
        int total = GameManager.Instance.GetTotalQuestions();
        int best = GameManager.Instance.GetBestScore();

        scoreText.text = $"Ñ÷¸ò: {score} èç {total}";
        bestScoreText.text = $"Ğåêîğä: {best}";

        restartButton.onClick.AddListener(() =>
        {
            GameManager.Instance.RestartQuiz();
            SceneManager.LoadScene("QuizScene");
        });

        menuButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));
    }
}  