// 업그레이드 구매. 재화를 쓰고 레벨을 올리는 두 기능의 순서를 정한다
public class PurchaseUpgradeUseCase
{
    // 지금 살 수 있는지 (UI의 구매 버튼 상태)
    public bool CanExecute(UpgradeType type)
    {
        IReadOnlyUpgrade upgrade = UpgradeManager.Instance.Get(type);
        if (upgrade.IsMaxLevel)
        {
            return false;
        }

        Currency cost = upgrade.Cost;
        return CurrencyManager.Instance.Get(cost.Type) >= cost;
    }

    public bool Execute(UpgradeType type)
    {
        // 1. 살 수 없으면 아무것도 바꾸지 않는다
        if (!CanExecute(type))
        {
            return false;
        }

        // 2. 비용을 쓰고 레벨을 올린다
        Currency cost = UpgradeManager.Instance.Get(type).Cost;
        return CurrencyManager.Instance.TrySpend(cost) && UpgradeManager.Instance.TryLevelUp(type);
    }
}
