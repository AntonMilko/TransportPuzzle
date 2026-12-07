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

    [Tooltip("Меню конца игры (показывается когда собрано вовремя, но квестовый режим Историк транспорта пройден)")]
    [SerializeField] private GameObject endMenu2;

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

    private Color currentColor;

    #endregion

    #region Global time state

    /// <summary>
    /// Текущее оставшееся время (в секундах).
    /// </summary>
    public static float time { get; private set; }
    
    /// <summary>
    /// Общее время на уровне сложности.
    /// </summary>
    public static float totalTime { get; private set; }

    /// <summary>
    /// Состояние завершения уровня.
    /// </summary>
    public static bool isFinished { get; private set; }
    
    /// <summary>
    /// Флаг: запущен ли таймер.
    /// </summary>
    public static bool isRunning { get; private set; }

    /// <summary>
    /// Состояние провала уровня.
    /// </summary>
    public static bool isFailed { get; private set; }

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
        TimerColorThreshold();
        isRunning = true;
        isFinished = false;
        if (isRunning)
        {
            time = 0f;
        }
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
            OnIsFinished();
    }

    #endregion

    #region Timer Logic

    /// <summary>
    /// Вызывается когда таймер завершён.
    /// </summary>
    public void OnIsFinished()
    {
        if (isFinished)
        {
            ShowTransportHistorianQuestMode();
        }
        else
        {
            ShowEndMenu();
        }

        Debug.Log("Собрано вовремя");
    }

    /// <summary>
    /// Вызывается когда время вышло.
    /// </summary>
    private void TimeUp()
    {
        Debug.Log("Время вышло! Обновляем цвет на чёрный");
        isRunning = false;
        isFailed = true;
        ShowEndMenu();
    }

    /// <summary>
    /// Показывает меню конца игры.
    /// </summary>
    private void ShowEndMenu()
    {
        if (isRunning)
        {
            endMenu.SetActive(false);
            Debug.Log("EndMenu не показан во время прохождения этапа");
        }

        else if (isFinished)
        {
            endMenu2.SetActive(true);
            Debug.Log("EndMenu2 показан после успешного прохождения этапа, но квестовый режим историк транспорта пройден");
        }

        else if (time >= totalTime)
        {
            endMenu.SetActive(true);
            Debug.Log("EndMenu показан после провального прохождения этапа");
        }

        else
        {
            endMenu.SetActive(false);
            Debug.Log("EndMenu не показан во время прохождения этапа");
        }
    }

    /// <summary>
    /// Показывает меню квестового режима "Историк транспорта".
    /// </summary>
    private void ShowTransportHistorianQuestMode()
    {
        if (isRunning)
        {
            transportHistorianQuestMode.SetActive(false);
            Debug.Log("TransportHistorianQuestMode не показан во время прохождения этапа");
        }

        else if (isFinished)
        {
            transportHistorianQuestMode.SetActive(true);
            Debug.Log("TransportHistorianQuestMode показан после успешного прохождения этапа");
        }

        else if (time >= totalTime)
        {
            endMenu.SetActive(true);
            Debug.Log("EndMenu показан после провального прохождения этапа");
        }

        else
        {
            endMenu.SetActive(false);
            Debug.Log("EndMenu не показан во время прохождения этапа");
        }
    }

    #endregion

    #region UI Update

    private void TimerColorThreshold()
    {
        switch (time)
        {
            case < 30f:
                currentColor = safeColor;
                break;
            case < 60f:
                currentColor = warningColor;
                break;
            case < 120f:
                currentColor = dangerColor;
                break;
            case < 240f:
                currentColor = lastChanceColor;
                break;
            default:
                currentColor = timeUpColor;
                break;
        }
    }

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
    /// Форматирует время в MM:SS:ms (минуты:секунды:миллисекунды).
    /// </summary>
    private static string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        return string.Format(TIME_FORMAT, minutes, seconds);
    }

    #endregion
}