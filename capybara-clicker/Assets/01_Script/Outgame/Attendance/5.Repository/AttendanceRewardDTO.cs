using System;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// Supabase의 attendance_rewards 테이블 한 줄
[Table("attendance_rewards")]
public class AttendanceRewardDTO : BaseModel, IAttendanceRewardData
{
    [PrimaryKey("day")] public int Day { get; set; }
    [Column("type")] public string Type { get; set; }
    [Column("amount")] public double Amount { get; set; }

    // 알 수 없는 이름이면 Count를 돌려줘 Attendance가 예외로 알리게 한다
    public CurrencyType CurrencyType =>
        Enum.TryParse(Type, out CurrencyType parsed) && Enum.IsDefined(typeof(CurrencyType), parsed)
            ? parsed
            : CurrencyType.Count;
}
