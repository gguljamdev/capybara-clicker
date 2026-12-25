// 퀘스트 하나의 기획 값 (만든 뒤에는 읽기만 한다)
public class QuestSpec
{
    public int Id { get; }
    public string Name { get; }
    public QuestConditionType ConditionType { get; }

    // 조건이 업그레이드 레벨일 때 보는 업그레이드 (다른 조건이면 null)
    public UpgradeType? TargetUpgradeType { get; }

    public double TargetValue { get; }
    public CurrencyType RewardType { get; }
    public double RewardAmount { get; }

    public QuestSpec(
        int id,
        string name,
        QuestConditionType conditionType,
        UpgradeType? targetUpgradeType,
        double targetValue,
        CurrencyType rewardType,
        double rewardAmount)
    {
        Id = id;
        Name = name;
        ConditionType = conditionType;
        TargetUpgradeType = targetUpgradeType;
        TargetValue = targetValue;
        RewardType = rewardType;
        RewardAmount = rewardAmount;
    }
}
