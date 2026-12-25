using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 퀘스트 한 줄. 이름, 진행도, 보상을 보여 주고 누르면 보상을 받는다
public class UI_QuestItem : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private Slider _progressBar;
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private Image _rewardIcon;
    [SerializeField] private TextMeshProUGUI _rewardText;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _claimButtonText;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    private readonly ClaimQuestRewardUseCase _claimQuestRewardUseCase = new ClaimQuestRewardUseCase();

    private IReadOnlyQuest _quest;

    private void Awake()
    {
        _claimButton.onClick.AddListener(OnClaimButtonClicked);
    }

    public void Bind(IReadOnlyQuest quest)
    {
        _quest = quest;
        Refresh();
    }

    public void Refresh()
    {
        _nameText.text = _quest.Name;
        _progressBar.value = (float)(_quest.Progress / _quest.TargetValue);
        _progressText.text = $"{_quest.Progress.ToFormattedString()} / {_quest.TargetValue.ToFormattedString()}";
        _rewardIcon.sprite = _quest.Reward.Type == CurrencyType.Gold ? _goldIcon : _gemIcon;
        _rewardText.text = _quest.Reward.ToFormattedString();

        bool canClaim = _claimQuestRewardUseCase.CanExecute(_quest.Id);
        _claimButton.interactable = canClaim;
        _claimButtonText.text = _quest.IsClaimed ? "완료" : canClaim ? "수령" : "진행 중";
    }

    private void OnClaimButtonClicked()
    {
        // 성공하면 이벤트로 이 줄이 다시 그려지고, 보상 팝업이 위에 쌓인다
        if (_claimQuestRewardUseCase.Execute(_quest.Id))
        {
            PopupManager.Instance.Show<UI_RewardPopup>().Bind(_quest.Name, _quest.Reward);
        }
    }
}
