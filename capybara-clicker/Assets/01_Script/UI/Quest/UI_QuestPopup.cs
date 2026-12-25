using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 퀘스트 목록을 보여 주고, 받을 수 있는 보상을 한 번에 받는 퀘스트 팝업
public class UI_QuestPopup : Popup
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _claimAllButton;
    [SerializeField] private Transform _content;
    [SerializeField] private UI_QuestItem _itemPrefab;

    private readonly ClaimQuestRewardUseCase _claimQuestRewardUseCase = new ClaimQuestRewardUseCase();
    private readonly Dictionary<int, UI_QuestItem> _items = new Dictionary<int, UI_QuestItem>();

    private void Awake()
    {
        _closeButton.onClick.AddListener(Close);
        _claimAllButton.onClick.AddListener(_claimQuestRewardUseCase.ExecuteAll);
    }

    private void Start()
    {
        // 기획 테이블에 있는 퀘스트 수만큼 줄을 만든다
        foreach (IReadOnlyQuest quest in QuestManager.Instance.Quests)
        {
            UI_QuestItem item = Instantiate(_itemPrefab, _content);
            item.Bind(quest);
            _items.Add(quest.Id, item);
        }

        // 퀘스트가 바뀌면 그 줄만 다시 그린다
        QuestManager.Instance.OnQuestChanged += OnQuestChanged;
        RefreshClaimAllButton();
    }

    private void OnDestroy()
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnQuestChanged -= OnQuestChanged;
        }
    }

    private void OnQuestChanged(IReadOnlyQuest quest)
    {
        _items[quest.Id].Refresh();
        RefreshClaimAllButton();
    }

    private void RefreshClaimAllButton()
    {
        _claimAllButton.interactable = QuestManager.Instance.ClaimableCount > 0;
    }
}
