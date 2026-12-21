using TMPro;
using System.Linq;
using TransportPuzzle.Stage.StageData;
using Photon.Pun;
using UnityEngine;

public class TotalCompetition : MonoBehaviourPunCallbacks
{
    [SerializeField] private TextMeshProUGUI competitionText;

    private void Start()
    {
        int resultRank = TitleOfTheRank._resultRankTitle.CompareTo("Новичок") >= 1 ? (int)TitleOfTheRank._resultRankTitle : 1;
        int resultLevel = LevelNumber._resultLevelTitle.CompareTo("1") >= 1 ? (int)LevelNumber._resultLevelTitle : 1;
        SetTotalCompetition(resultRank, resultLevel);
    }

    /// <summary>
    /// Обновляет текст сертификата, отображая итоговый уровень компетенции.
    /// Значение уровня компетенции ограничивается диапазоном от -23 до 25.
    /// </summary>
    /// <param name="resultRank">Результат по рангу.</param>
    /// <param name="resultLevel">Результат по уровню.</param>
    public void SetTotalCompetition(int resultRank, int resultLevel)
    {
        if (resultRank >= 1 && resultLevel >= 1)
        {
            competitionText.text = $"Теперь ваш уровень {resultLevel} и звание {resultRank}" +
                 $"Поздравляю теперь вы знаток по историческому процессу развития транспорта. Ведь не каждый может до такого добиваться. Так держать";
        }
        else
        {
            competitionText.text = $"Теперь ваш уровень {resultLevel} и звание {resultRank}" +
                 $"Ничего страшного подумаешь всякое бывает. В следующий раз у тебя всё получится. Не сдавайся";
        }
    }
}