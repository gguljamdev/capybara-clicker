// 출석 보상 받기. 기록을 먼저 남기고 재화를 지급하는 순서를 정한다
public class ClaimAttendanceUseCase
{
    // 오늘 받을 수 있는지 (UI의 수령 버튼 상태)
    public bool CanExecute()
    {
        return AttendanceManager.Instance.CanClaim;
    }

    public bool Execute()
    {
        // 1. 기록을 먼저 남긴다 (중간에 끊겨도 두 번 지급하지 않는다)
        if (!AttendanceManager.Instance.TryClaim(out Currency reward))
        {
            return false;
        }

        // 2. 받은 칸의 보상을 지급한다
        CurrencyManager.Instance.Add(reward);
        return true;
    }
}
