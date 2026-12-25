using System;

// 진행도를 채우고 보상을 한 번만 내주는 규칙을 스스로 지키는 퀘스트 엔티티
public class Quest : IReadOnlyQuest
{
    private readonly QuestSpec _spec;

    public int Id => _spec.Id;
    public string Name => _spec.Name;
    public QuestConditionType ConditionType => _spec.ConditionType;
    public UpgradeType? TargetUpgradeType => _spec.TargetUpgradeType;
    public double TargetValue => _spec.TargetValue;
    public Currency Reward { get; }

    public double Progress { get; private set; }
    public bool IsClaimed { get; private set; }
    public bool CanClaim => Progress >= TargetValue && !IsClaimed;

    public Quest(QuestSpec spec, bool isClaimed)
    {
        // 1. 잘못된 기획 값으로는 만들 수 없다
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec));
        }

        if (spec.Id <= 0)
        {
            throw new ArgumentException($"퀘스트 번호는 1 이상이어야 합니다: {spec.Id}", nameof(spec));
        }

        if (string.IsNullOrWhiteSpace(spec.Name))
        {
            throw new ArgumentException($"퀘스트 이름이 비어 있습니다: {spec.Id}", nameof(spec));
        }

        if (!(spec.TargetValue > 0) || double.IsInfinity(spec.TargetValue))
        {
            throw new ArgumentException($"목표는 0보다 큰 유한한 값이어야 합니다: {spec.Id}", nameof(spec));
        }

        // 업그레이드 조건에만 대상 업그레이드가 있어야 한다
        if (spec.ConditionType == QuestConditionType.UpgradeLevel != spec.TargetUpgradeType.HasValue)
        {
            throw new ArgumentException($"조건과 대상 업그레이드가 맞지 않습니다: {spec.Id}", nameof(spec));
        }

        // 2. 보상 금액은 Currency가 검사한다 (음수, NaN, 무한대). 0도 보상이 될 수 없다
        Reward = new Currency(spec.RewardType, spec.RewardAmount);
        if (Reward.IsZero)
        {
            throw new ArgumentException($"보상은 0보다 커야 합니다: {spec.Id}", nameof(spec));
        }

        _spec = spec;
        IsClaimed = isClaimed;
    }

    // 지금 값으로 진행도를 올린다. 목표에서 멈추고 줄어들지 않으며, 바뀌었을 때만 true를 돌려준다
    public bool TryUpdateProgress(double value)
    {
        double progress = Math.Min(value, TargetValue);
        if (!(progress > Progress))
        {
            return false;
        }

        Progress = progress;
        return true;
    }

    // 받을 수 있으면 받은 것으로 바꾼다. 재화 지급은 유스케이스가 한다
    public bool TryClaim()
    {
        if (!CanClaim)
        {
            return false;
        }

        IsClaimed = true;
        return true;
    }
}
