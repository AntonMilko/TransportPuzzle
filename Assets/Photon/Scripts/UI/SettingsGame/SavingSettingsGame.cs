using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;
using System;

namespace TransportPuzzle.Settings
{
    /// <summary>
    /// Менеджер сохранения настроек игры.
    /// Автоматически сохраняет все настройки при выходе из меню настроек.
    /// </summary>
    public class SavingSettingsGame : MonoBehaviour
    {
        #region Constants

        /// <summary>
        /// Версия сохранения (для миграции при изменениях структуры).
        /// </summary>
        private const int SAVE_VERSION = 1;

        /// <summary>
        /// Ключ для версии сохранения.
        /// </summary>
        private const string PREFS_KEY_VERSION = "SettingsVersion";

        #endregion

        #region Configuration

        [Header("UI References")]
        [SerializeField] private Button exitSettingsButton;
        [SerializeField] private Button saveSettingsButton;

        [Header("Confirmation Dialog")]
        [SerializeField] private Button confirmExitButton;

        #endregion

        #region Properties

        /// <summary>
        /// Флаг выхода из настроек.
        /// </summary>
        private bool IsExiting { get; set; }

        #endregion

        #region Singleton

        private static SavingSettingsGame _instance;

        /// <summary>
        /// Глобальный экземпляр.
        /// </summary>
        public static SavingSettingsGame Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<SavingSettingsGame>();
                    if (_instance == null)
                    {
                        var go = new GameObject("SavingSettingsGame");
                        _instance = go.AddComponent<SavingSettingsGame>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        #endregion

        #region Events

        public event Action OnSettingsSaved;

        public event Action OnExitSettings;

        public event Action OnCancelExit;

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }

            InitializeUI();
            Debug.Log("✅ SavingSettingsGame инициализирован");
        }

        #endregion

        #region Initialization

        private void InitializeUI()
        {
            if (saveSettingsButton != null)
            {
                saveSettingsButton.onClick.AddListener(OnSaveSettingsClicked);
            }

            Debug.Log("✅ UI слушатели инициализированы");
        }

        private void RemoveUIListeners()
        {
            if (saveSettingsButton != null)
                saveSettingsButton.onClick.RemoveListener(OnSaveSettingsClicked);
        }

        #endregion

        #region Public Methods

        public void SaveAllSettings()
        {
            try
            {
                Debug.Log("💾 Сохранение настроек...");

                SettingBrightness.Instance?.SaveSettings();
                Debug.Log($"✅ Яркость сохранена");

                SettingSensitivity.Instance?.SaveSettings();
                Debug.Log("✅ Чувствительность сохранена");

                PlayerPrefs.SetInt(PREFS_KEY_VERSION, SAVE_VERSION);
                PlayerPrefs.Save();

                OnSettingsSaved?.Invoke();
                Debug.Log("✅ Все настройки успешно сохранены");
            }
            catch (Exception ex)
            {
                Debug.LogError($"❌ Ошибка при сохранении настроек: {ex.Message}");
            }
        }

        #endregion

        #region UI Event Handlers

        private void OnSaveSettingsClicked()
        {
            Debug.Log("💾 Нажата кнопка сохранения настроек");
            SaveAllSettings();
            OnExitSettings?.Invoke();
        }

        private void OnCancelClicked()
        {
            Debug.Log("❌ Нажата кнопка отмены");
            OnCancelExit?.Invoke();
        }

        #endregion
    }
}