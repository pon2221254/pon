using System.Collections.Generic;

public static class QuizData
{
    public static List<QuestionData> GetQuestions()
    {
        return new List<QuestionData>
        {
            new QuestionData { questionText = "Какая планета самая большая?", answers = new[] { "Марс", "Земля", "Юпитер", "Венера" }, correctAnswerIndex = 2 },
            new QuestionData { questionText = "Красная планета?", answers = new[] { "Марс", "Венера", "Меркурий", "Сатурн" }, correctAnswerIndex = 0 },
            new QuestionData { questionText = "Ближе всего к Солнцу?", answers = new[] { "Венера", "Меркурий", "Земля", "Марс" }, correctAnswerIndex = 1 },
            new QuestionData { questionText = "Планета с кольцами?", answers = new[] { "Юпитер", "Уран", "Сатурн", "Нептун" }, correctAnswerIndex = 2 },
            new QuestionData { questionText = "Самая горячая планета?", answers = new[] { "Меркурий", "Венера", "Марс", "Земля" }, correctAnswerIndex = 1 },
            new QuestionData { questionText = "Спутников у Земли?", answers = new[] { "0", "1", "2", "3" }, correctAnswerIndex = 1 },
            new QuestionData { questionText = "Планета лежит на боку?", answers = new[] { "Уран", "Нептун", "Сатурн", "Юпитер" }, correctAnswerIndex = 0 },
            new QuestionData { questionText = "Наша галактика?", answers = new[] { "Андромеда", "Млечный Путь", "Треугольник", "Сомбреро" }, correctAnswerIndex = 1 },
            new QuestionData { questionText = "В центре Солнечной системы?", answers = new[] { "Земля", "Юпитер", "Солнце", "Марс" }, correctAnswerIndex = 2 },
            new QuestionData { questionText = "Первая планета в телескоп?", answers = new[] { "Уран", "Нептун", "Сатурн", "Марс" }, correctAnswerIndex = 0 }
        };
    }
}          