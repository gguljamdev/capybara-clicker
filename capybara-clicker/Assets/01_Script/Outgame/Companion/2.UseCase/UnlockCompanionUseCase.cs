// 동료 해금. 젬을 쓰고 동료를 해금하는 두 기능의 순서를 정한다
public class UnlockCompanionUseCase
{
    public bool CanExecute(CompanionType type)
    {
        IReadOnlyCompanion companion = CompanionManager.Instance.Get(type);
        Currency cost = companion.Cost;
        return companion.CanUnlock() && CurrencyManager.Instance.Get(cost.Type) >= cost;
    }

    public bool Execute(CompanionType type)
    {
        // 1. 해금할 수 없으면 아무것도 바꾸지 않는다
        if (!CanExecute(type))
        {
            return false;
        }

        // 2. 비용을 쓰고 해금한다
        Currency cost = CompanionManager.Instance.Get(type).Cost;
        return CurrencyManager.Instance.TrySpend(cost) && CompanionManager.Instance.TryUnlock(type);
    }
}
