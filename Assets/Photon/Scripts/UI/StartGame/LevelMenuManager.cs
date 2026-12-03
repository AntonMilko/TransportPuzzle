using Photon.Pun;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelMenuManager : MonoBehaviour
{
    #region Singleton

    public static LevelMenuManager Instance { get; private set; }

    #endregion

    #region Configuration

    [Header("Цвета Images")]
    [SerializeField] private Color stageUnlocked = Color.white;
    [SerializeField] private Color stageLocked = Color.lightGray;

    [Header("Прозрачность теней")]
    [SerializeField] private float lockedAlpha = 0.4f;
    [SerializeField] private float unlockedAlpha = 1.0f;

    [Header("Компоненты для кнопок уровней")]
    [SerializeField] private List<GameObject> _stageButtons = new List<GameObject>();
    [SerializeField] private List<Image> _stageImages = new List<Image>();
    [SerializeField] private List<CanvasGroup> _stageCanvasGroups = new List<CanvasGroup>();
    [SerializeField] private List<TheDisplayingOfStars> _stageStarDisplay = new List<TheDisplayingOfStars>();

    #endregion

    #region Private Fields

    public static int[] _stageStars = new int[24];

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        // Singleton — если уже есть экземпляр, уничтожаем этот
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"[LevelMenuManager] Найден дубликат LevelMenuManager! Уничтожаем {gameObject.name}");
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    #endregion

    #region State Update

    /// <summary>
    /// Применяет визуальное состояние к Stage внутри кнопки уровня.
    /// </summary>
    public void UpdateStageState(int stageIndex)
    {
        bool isStageUnlocked = IsStageUnlocked(stageIndex);

        // Stage
        _stageImages[stageIndex].color = isStageUnlocked ? StageUnlocked : morningLocked;
        _stageCanvasGroups[stageIndex].alpha = isStageUnlocked ? unlockedAlpha : lockedAlpha;
        _stageCanvasGroups[stageIndex].blocksRaycasts = isStageUnlocked;
        _stageStarDisplay[stageIndex].SetStageResult(_stageStars[stageIndex], true);
        Debug.Log($"Отображаются ли звёзды в части утро?");
    }

    #endregion

    #region Progress Checking

    private bool IsStageUnlocked(int stageIndex)
    {
        if (stageIndex == 0)
        {
            return true;
        }
        return _stageStars[stageIndex - 1] > 0;
    }

    #endregion

    #region Stage Loading

    private static int _currentBaseStageIndex = 0;
    private static int _currentSceneIndex = 1;
    public int CurrentBaseStageIndex => _currentBaseStageIndex;

    /// <summary>
    /// Возвращает имя сцены для уровня, части и номера сцены.
    /// </summary>
    private static string GetStageName(int baseStageIndex)
    {
        int stage = baseStageIndex + 1;
        return $"{Stage}";
    }

    /// <summary>
    /// Загружает Утро текущего уровня (первая сцена).
    /// </summary>
    public void LoadStage(int baseStageIndex)
    {
        Debug.Log($"[LevelMenuManager] >>> LoadStage: Уровень {baseStageIndex + 1}");

        _currentBaseStageIndex = baseStageIndex;

        LoadStage(baseStageIndex);
    }

    #endregion
}
