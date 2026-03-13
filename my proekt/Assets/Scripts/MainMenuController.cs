using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI bestScoreText;

    public void StartQuiz()
    {
        GameManager.Instance.StartQuiz();
        SceneManager.LoadScene("QuizScene");
    }

    public void ExitGame()
    {
        GameManager.Instance.ExitGame();
    }

    public void ShowRecords()
    {
        int best = GameManager.Instance.GetBestScore();
        bestScoreText.text = $"🏆 Рекорд: {best}";
    }
} 