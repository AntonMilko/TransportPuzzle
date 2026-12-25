using Photon.Pun;
using UnityEngine;
using TMPro;
using System;

/// <summary>
/// Отображение таймера с цветовой индикацией в зависимости от оставшегося времени.
/// Цвета меняются в зависимости от уровня сложности и критичности времени.
/// </summary>
public class TimerDisplay : MonoBehaviour
{
    #region Constants

    /// <summary>
    /// Формат времени M:SS:ms (минуты:секунды:миллисекунды).
    /// </summary>
    private const string TIME_FORMAT = "{0:0}:{1:00}";

    #endregion

    #region Fields

    [Header("UI References")]
    [Tooltip("Текст таймера (TextMeshPro)")]
    [SerializeField] private TMP_Text timerText;

    [Tooltip("Меню квестового режима Историк транспорта (показывается когда собрано вовремя)")]
    [SerializeField] private GameObject transportHistorianQuestMode;
    
    [Tooltip("Меню конца игры (показывается когда время вышло)")]
    [SerializeField] private GameObject endMenu;

    [Tooltip("Меню паузы")]
    [SerializeField] private GameObject pauseMenu;

    [Header("Colors")]
    [Tooltip("Безопасное время (спокойствие) - белый")]
    [SerializeField] private Color safeColor = Color.white;
    
    [Tooltip("Серьёзное время (предупреждение) - жёлтый")]
    [SerializeField] private Color warningColor = Color.yellow;
    
    [Tooltip("Критическое время (опасность) - красный")]
    [SerializeField] private Color dangerColor = Color.red;
    
    [Tooltip("Последний шанс (эскалация) - бордовый")]
    [SerializeField] private Color lastChanceColor = new Color(0.5f, 0f, 0f);
    
    [Tooltip("Время вышло (провал) - чёрный")]
    [SerializeField] private Color timeUpColor = Color.black;

    #endregion

    #region Global time state

    /// <summary>
    /// Текущее оставшееся время (в секундах).
    /// </summary>
    public static float time { get; private set; }
    
    /// <summary>
    /// Общее время.
    /// </summary>
    public static float totalTime { get; private set; }

    /// <summary>
    /// Состояние завершения уровня.
    /// </summary>
    public static bool isFinished { get; private set; }
    
    private static bool _isRunning;

    /// <summary>
    /// Флаг: запущен ли таймер.
    /// </summary>
    public static bool isRunning
    {
        get => _isRunning;
        set
        {
            _isRunning = value;
            instance.pauseMenu.SetActive(!value);
        }
    }

    /// <summary>
    /// Состояние провала уровня.
    /// </summary>
    public static bool isFailed { get; private set; }

    public static TimerDisplay instance;

    #endregion

    #region Public Methods

    public void SetIsRunning(bool isRunning)
    {
        TimerDisplay.isRunning = isRunning;
    }

    public void SetIsFinished(bool isFinished)
    {
        TimerDisplay.isFinished = isFinished;
    }

    #endregion

    #region Unity Lifecycle

    /// <summary>
    /// Самостоятельная инициализация
    /// </summary>
    public void Awake()
    {
        instance = this;
        isRunning = true;
        isFinished = false;
        isFailed = false;
        time = 0f;
        totalTime = 240f;
    }

    /// <summary>
    /// Обновляет UI.
    /// </summary>
    public void Update()
    {
        if (!isRunning)
            return;

        time += Time.deltaTime;
        timerText.text = FormatTime(time);
        UpdateColor();

        if (time >= totalTime)
            TimeUp();

        if (isFinished)
            transportHistorianQuestMode.SetActive(true);
    }

    #endregion

    #region Timer Logic

    /// <summary>
    /// Вызывается когда время вышло.
    /// </summary>
    private void TimeUp()
    {
        Debug.Log("Время вышло! Обновляем цвет на чёрный");
        isRunning = false;
        isFailed = true;
        endMenu.SetActive(true);
    }

    #endregion

    #region UI Update

    /// <summary>
    /// Обновляет цвет таймера в зависимости от ПРОШЕДШЕГО времени.
    /// </summary>
    private void UpdateColor()
    {        
        // Определяем цвет на основе прошедшего времени
        if (time < totalTime/8)
        {
            // Спокойное время: прошло 0-12.5%
            timerText.color = safeColor;
        }
        else if (time < totalTime/4)
        {
            // Серьёзное время: прошло 12.5-25%
            timerText.color = warningColor;
        }
        else if (time < totalTime/2)
        {
            // Критическое время: прошло 25-50%
            timerText.color = dangerColor;
        }
        else if (time < totalTime)
        {
            // Последний шанс: прошло 50-100%
            timerText.color = lastChanceColor;
        }
        else
        {
            // Время вышло
            timerText.color = timeUpColor;
        }
    }

    #endregion

    #region Utilities

    /// <summary>
    /// Форматирует время в MM:SS (минуты:секунды).
    /// </summary>
    private static string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        return string.Format(TIME_FORMAT, minutes, seconds);
    }

    #endregion
}