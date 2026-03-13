using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private List<QuestionData> questions;
    private int currentQuestionIndex = 0;
    private int score = 0;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartQuiz()
    {
        questions = QuizData.GetQuestions();
        currentQuestionIndex = 0;
        score = 0;
    }

    
    public void RestartQuiz()
    {
        questions = QuizData.GetQuestions();
        currentQuestionIndex = 0;
        score = 0;
    }

    public bool SubmitAnswer(int index)
    {
        if (index == questions[currentQuestionIndex].correctAnswerIndex)
            score++;

        currentQuestionIndex++;
        return currentQuestionIndex < questions.Count;
    }

    public QuestionData GetCurrentQuestion() => questions[currentQuestionIndex];
    public int GetCurrentIndex() => currentQuestionIndex;
    public int GetTotalQuestions() => questions.Count;
    public int GetScore() => score;

    public void SaveScore()
    {
        int best = PlayerPrefs.GetInt("BestScore", 0);
        if (score > best)
        {
            PlayerPrefs.SetInt("BestScore", score);
            PlayerPrefs.Save();
        }
    }

    public int GetBestScore() => PlayerPrefs.GetInt("BestScore", 0);
    public void ExitGame() => Application.Quit();
} 