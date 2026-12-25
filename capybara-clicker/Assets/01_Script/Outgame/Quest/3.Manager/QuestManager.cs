using System;
using System.Collections.Generic;
using System.Linq;

// 퀘스트를 들고, 진행도를 올리고, 보상을 받은 기록을 남기고 알리는 매니저
public class QuestManager : SingletonBehaviour<QuestManager>
{
    private readonly Dictionary<int, Quest> _quests = new Dictionary<int, Quest>();

    // 퀘스트 조건이 보는 누적 기록
    private long _totalClicks;
    private double _totalGoldEarned;

    // 누적 기록과 받은 퀘스트를 저장하고 불러오는 저장소 (어디에 저장하는지는 몰라도 된다)
    private IQuestRepository _repository;

    // 진행도나 받은 상태가 바뀐 퀘스트를 알린다 (매니저는 누가 듣는지 모른다)
    public event Action<IReadOnlyQuest> OnQuestChanged;

    // 기획 테이블의 순서대로 늘어선 모든 퀘스트
    public IEnumerable<IReadOnlyQuest> Quests => _quests.Values;

    // 지금 보상을 받을 수 있는 퀘스트 수
    public int ClaimableCount => _quests.Values.Count(quest => quest.CanClaim);

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스이거나 로그인하지 않았으면 더 진행하지 않는다
        if (Instance != this || !AccountManager.EnsureLoggedIn())
        {
            return;
        }

        // 1. 기획 테이블의 줄마다 받은 기록으로 퀘스트를 만든다 (번호가 겹치면 Add가 예외로 알린다)
        _repository = PlayerDataManager.Instance.QuestRepository;
        foreach (QuestSpec spec in GameSpecManager.Instance.QuestSpecs)
        {
            _quests.Add(spec.Id, new Quest(spec, _repository.LoadClaimed(spec.Id)));
        }

        // 2. 저장된 누적 기록으로 진행도를 채운다
        _totalClicks = _repository.LoadTotalClicks();
        _totalGoldEarned = _repository.LoadTotalGoldEarned();
        UpdateProgress(QuestConditionType.TotalClicks, _totalClicks);
        UpdateProgress(QuestConditionType.TotalGoldEarned, _totalGoldEarned);
    }

    public IReadOnlyQuest Get(int questId)
    {
        return _quests[questId];
    }

    // 카피바라를 한 번 터치한 것을 센다
    public void RecordClick()
    {
        _totalClicks++;
        _repository.SaveTotals(_totalClicks, _totalGoldEarned);
        UpdateProgress(QuestConditionType.TotalClicks, _totalClicks);
    }

    // 카피바라를 때려 얻은 골드를 더한다
    public void RecordGoldEarned(double amount)
    {
        _totalGoldEarned += amount;
        _repository.SaveTotals(_totalClicks, _totalGoldEarned);
        UpdateProgress(QuestConditionType.TotalGoldEarned, _totalGoldEarned);
    }

    // 업그레이드의 지금 레벨을 반영한다 (레벨은 업그레이드가 저장하므로 여기서는 저장하지 않는다)
    public void RecordUpgradeLevel(UpgradeType type, int level)
    {
        UpdateProgress(QuestConditionType.UpgradeLevel, level, type);
    }

    // 받을 수 있으면 받은 기록을 남기고 알린다. 재화 지급은 유스케이스가 한다
    public bool TryClaim(int questId, out Currency reward)
    {
        Quest quest = _quests[questId];
        reward = quest.Reward;
        if (!quest.TryClaim())
        {
            return false;
        }

        _repository.SaveClaimed(questId);
        OnQuestChanged?.Invoke(quest);
        return true;
    }

    // 조건이 같은 퀘스트의 진행도를 올리고, 바뀐 것만 알린다
    private void UpdateProgress(QuestConditionType conditionType, double value, UpgradeType? upgradeType = null)
    {
        foreach (Quest quest in _quests.Values)
        {
            bool isTarget = quest.ConditionType == conditionType && quest.TargetUpgradeType == upgradeType;
            if (isTarget && quest.TryUpdateProgress(value))
            {
                OnQuestChanged?.Invoke(quest);
            }
        }
    }
}
