using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 랭킹 한 줄. 순위, 닉네임, 전투력을 보여 주고 1~3위에는 메달을 붙인다
public class UI_RankingItem : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _rankText;
    [SerializeField] private TextMeshProUGUI _nicknameText;
    [SerializeField] private TextMeshProUGUI _powerText;
    [SerializeField] private Image _medal;

    // 1위부터 순서대로 연결한다
    [SerializeField] private Sprite[] _medalSprites;

    public void Bind(RankingEntry entry)
    {
        _rankText.text = entry.Rank.ToString();
        _nicknameText.text = entry.Nickname;
        _powerText.text = entry.Power.ToFormattedString();

        // 메달이 있는 순위는 숫자 대신 메달을 보여 준다
        bool hasMedal = entry.Rank <= _medalSprites.Length;
        _medal.enabled = hasMedal;
        _rankText.enabled = !hasMedal;
        if (hasMedal)
        {
            _medal.sprite = _medalSprites[entry.Rank - 1];
        }
    }
}
