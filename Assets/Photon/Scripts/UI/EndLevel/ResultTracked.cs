using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResultTracked : MonoBehaviour
{
    public LevelOfCompetence levelofCompetence; // Ссылка на существующий скрипт
    private List<int> playerAnswers = new List<int>(); // Ответы игрока
    private List<bool> correctAnswers = new List<bool>(); // Структура для правильных ответов

    // Метод для инициализации правильных ответов
    public void SetCorrectAnswers(List<bool> answers)
    {
        correctAnswers = new List<bool>(answers);
    }

    // Метод для начисления баллов на основе выбранного ответа (1 или 0)
    public void SubmitAnswer(int answer)
    {
        if (answer == 1 || answer == 0)
        {
            playerAnswers.Add(answer); // Добавляем ответ игрока (1 = +1 балл, 0 = 0 баллов)
        }
        else
        {
            Debug.LogWarning("Некорректный ответ! Допустимые значения: 0 или 1.");
        }
    }

    // Метод для проверки ответов на основе правильных ответов
    public int CalculateScore()
    {
        int totalScore = 0;
        for (int i = 0; i < correctAnswers.Count && i < playerAnswers.Count; i++)
        {
            if (correctAnswers[i] && playerAnswers[i] == 1)
            {
                totalScore += 1; // Начисляем балл за правильный ответ
            }
        }
        return totalScore;
    }

    // Метод для завершения теста и подсчета баллов
    public void FinishTest()
    {
        int finalScore = CalculateScore();
        Debug.Log($"Тест завершён. Итоговый балл: {finalScore}");

        // Записываем баллы в массив testScore из LevelofCompetence
        levelofCompetence.testScore = new int[] { finalScore };
        levelofCompetence.CompareCurrentPoint();
    }

}