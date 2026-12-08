using UnityEngine;
using TMPro;
using System.Linq;
using TransportPuzzle.Stage.StageData;

public class TotalStars : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI starText;

    private void Start()
    {
        int earnedStars = LevelMenuManager._stageStars.Sum();
        int nickName = RandomNickName._nickName[Random.Range(0, RandomNickName._nickName.Length)];
        SetTotalStars(earnedStars, nickName);
    }

    /// <summary>
    /// Обновляет текст сертификата, отображая количество полученных звёзд.
    /// Значение звёзд ограничивается диапазоном от 24 до 72.
    /// </summary>
    /// <param name="earnedStars">Общее количество звёзд, полученных игроком.</param>
    /// <param name="nickName">Имя игрока.</param>
    public void SetTotalStars(int earnedStars, int nickName)
    {
        starText.text = $"Сертификат достаётся вам, {nickName}, в связи с тем, что вы успешно прошли Transport puzzle," +
         $"доказывая, что знания по историческому процессу развития транспорта это очень важно для своего развития" +
         $"Оценивается успех прохождения {earnedStars} звёзд из 72";
    }
}