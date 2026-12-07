using Photon.Pun;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using TransportPuzzle.Settings;
using TransportPuzzle.Stage.StageData;

public static class SaveManager
{
    #region Configuration

    private static int slotIndex = -1;
    private static TotalSaveData totalSaveData;

    private const string saveDirectoryName = "TransportPuzzleSaves";

    private const string fileExtension = ".json";

    private const string totalSaveName = "rush_hour_progress.json";

    #endregion

    #region Initialization

    static SaveManager()
    {
        string _saveDirectoryPath = Path.Combine(Application.persistentDataPath, saveDirectoryName);
        if (!Directory.Exists(_saveDirectoryPath))
        {
            Directory.CreateDirectory(_saveDirectoryPath);
        }
    }

    #endregion

    #region Save Operations

    public static TotalSaveData LoadSlots()
    {
        try
        {
            // Load total save data
            string totalSavePath = Path.Combine(Application.persistentDataPath, saveDirectoryName, totalSaveName);
            if (File.Exists(totalSavePath))
            {
                string json = File.ReadAllText(totalSavePath);
                totalSaveData = JsonUtility.FromJson<TotalSaveData>(json);
                return totalSaveData;
            }
            else
            {
                totalSaveData = new TotalSaveData();
                return totalSaveData;
            }
        }
        catch
        {
            Debug.LogError("Failed to load total save data.");
            totalSaveData = new TotalSaveData();
            return totalSaveData;
        }
    }

    public static bool SaveGame()
    {
        try
        {
            SaveData saveData = new SaveData();

            saveData.StageStars = LevelMenuManager._stageStars;

            string json = JsonUtility.ToJson(saveData, true);

            string filePath = GetSaveFilePath(slotIndex);
            File.WriteAllText(filePath, json);
            DateTime[] dates = totalSaveData.GetDateTimes();
            dates[slotIndex] = DateTime.Now;
            totalSaveData.SetDateTimes(dates);
            string totalJson = JsonUtility.ToJson(totalSaveData, true);
            File.WriteAllText(Path.Combine(Application.persistentDataPath, saveDirectoryName, totalSaveName), totalJson);

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"Error saving game: {slotIndex} {e.Message}");
            return false;
        }
    }

    #endregion

    #region Load Operations

    public static SaveData LoadGame(int slotIndex)
    {
        try
        {
            SaveManager.slotIndex = slotIndex;
            string filePath = GetSaveFilePath(slotIndex);
            
            if (!File.Exists(filePath))
            {
                Debug.LogWarning($"No save file found at slot {slotIndex}.");
                return null;
            }

            string json = File.ReadAllText(filePath);
            var saveData = JsonUtility.FromJson<SaveData>(json);
            Debug.Log("Есть ли баги в SaveData" + saveData.StageStars[0]);
            Debug.Log(filePath);

            if (saveData == null)
            {
                Debug.LogError($"Failed to parse save data from slot {slotIndex}.");
                return null;
            }

            ApplySaveData(saveData);
            return saveData;
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to load game from slot {slotIndex}: {e.Message}");
            return null;
        }
    }

    private static void ApplySaveData(SaveData saveData)
    {
        LevelMenuManager._stageStars = saveData.StageStars;
    }

    #endregion

    #region Save Management

    private static string GetSaveFilePath(int slotIndex)
    {
        return Path.Combine(Application.persistentDataPath, saveDirectoryName, $"save_{slotIndex:00}{fileExtension}");
    }

    #endregion
}