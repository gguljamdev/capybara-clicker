// 출석 보상 한 줄에서 Attendance가 읽는 값
public interface IAttendanceRewardData
{
    CurrencyType CurrencyType { get; }
    double Amount { get; }
}
