// 퀘스트 보상 받기. 받은 기록을 먼저 남기고 재화를 지급하는 순서를 정한다
public class ClaimQuestRewardUseCase
{
    // 보상을 받을 수 있는지 (UI의 받기 버튼 상태)
    public bool CanExecute(int questId)
    {
        return QuestManager.Instance.Get(questId).CanClaim;
    }

    public bool Execute(int questId)
    {
        // 1. 기록을 먼저 남긴다 (중간에 끊겨도 두 번 지급하지 않는다)
        if (!QuestManager.Instance.TryClaim(questId, out Currency reward))
        {
            return false;
        }

        // 2. 퀘스트의 보상을 지급한다
        CurrencyManager.Instance.Add(reward);
        return true;
    }

    // 받을 수 있는 보상을 모두 받는다
    public void ExecuteAll()
    {
        foreach (IReadOnlyQuest quest in QuestManager.Instance.Quests)
        {
            Execute(quest.Id);
        }
    }
}
