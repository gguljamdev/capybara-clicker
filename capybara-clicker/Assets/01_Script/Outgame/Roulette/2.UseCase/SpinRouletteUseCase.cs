// 룰렛 돌리기. 기록을 먼저 남기고 재화를 지급하는 순서를 정한다
public class SpinRouletteUseCase
{
    // 오늘 돌릴 수 있는지 (UI의 돌리기 버튼 상태)
    public bool CanExecute()
    {
        return RouletteManager.Instance.CanSpin;
    }

    // 당첨된 칸과 보상을 돌려준다
    public bool Execute(out int slotIndex, out Currency reward)
    {
        // 1. 기록을 먼저 남긴다 (중간에 끊겨도 두 번 지급하지 않는다)
        if (!RouletteManager.Instance.TrySpin(out slotIndex, out reward))
        {
            return false;
        }

        // 2. 당첨된 칸의 보상을 지급한다
        CurrencyManager.Instance.Add(reward);
        return true;
    }
}
