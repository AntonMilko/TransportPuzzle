using Photon.Pun;
using Photon.Realtime;
using System;
using UnityEngine;

[Serializable] public class SaveData
{
    #region Metadata

    public DateTime LastModified
    {
        get => DateTime.FromBinary(LastModifiedValue);
        set => LastModifiedValue = value.ToBinary();
    }

    [SerializeField] private long LastModifiedValue;

    public string FormattedDate => LastModified.ToString("dd.MM.yyyy HH:mm");

    #endregion

    #region TransportPuzzle Progress (24 этапов)

    public int[] StageStars;

    #endregion

    #region Constructors

    private void InitializeHourPeakProgress()
    {
        StageStars = new int[24];
    }

    public SaveData()
    {
        InitializeHourPeakProgress();
    }

    #endregion
}
