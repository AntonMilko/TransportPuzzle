using Photon.Pun;
using UnityEngine;
using UnityEngine.UI;

public class TheDisplayingOfStars : MonoBehaviour
{
    #region Serialized Fields

    [Header("UI References")]
    [Tooltip("Ссылки на звезды")]
    [SerializeField] private Image star1;
    [SerializeField] private Image star2;
    [SerializeField] private Image star3;

    [Header("Colors")]
    [Tooltip("Цвет звёзд при успешном прохождении")]
    public Color colorPass = Color.yellow;
    
    [Tooltip("Цвет звёзд при проигрыше")]
    public Color colorFailStage = Color.black;

    #endregion

    #region Public Methods

    public void SetLevelResult(int count)
    {
        ApplyStarState(star1, count >= 1);
        ApplyStarState(star2, count >= 2);
        ApplyStarState(star3, count >= 3);
        Debug.Log(count);
    }

    #endregion

    #region Private Methods

    private void ApplyStarState(Image starImage, bool isVisible)
    {
        if (isVisible)
        {
            starImage.color = colorPass;
        }
        else
        {
            starImage.color = colorFailStage;
        }
    }

    #endregion
}