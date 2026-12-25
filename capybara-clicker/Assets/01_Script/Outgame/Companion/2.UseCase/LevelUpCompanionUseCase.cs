// 동료 레벨 올리기. 젬을 쓰고 레벨을 올리는 두 기능의 순서를 정한다
public class LevelUpCompanionUseCase
{
    public bool CanExecute(CompanionType type)
    {
        IReadOnlyCompanion companion = CompanionManager.Instance.Get(type);
        Currency cost = companion.Cost;
        return companion.CanLevelUp() && CurrencyManager.Instance.Get(cost.Type) >= cost;
    }

    public bool Execute(CompanionType type)
    {
        // 1. 올릴 수 없으면 아무것도 바꾸지 않는다
        if (!CanExecute(type))
        {
            return false;
        }

        // 2. 비용을 쓰고 레벨을 올린다
        Currency cost = CompanionManager.Instance.Get(type).Cost;
        return CurrencyManager.Instance.TrySpend(cost) && CompanionManager.Instance.TryLevelUp(type);
    }
}
