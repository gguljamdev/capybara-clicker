using System;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// Supabase의 quest_specs 테이블 한 줄
[Table("quest_specs")]
public class QuestSpecDTO : BaseModel
{
    [PrimaryKey("id")] public int Id { get; set; }
    [Column("name")] public string Name { get; set; }
    [Column("condition_type")] public string ConditionType { get; set; }
    [Column("target_upgrade_type")] public string TargetUpgradeType { get; set; }
    [Column("target_value")] public double TargetValue { get; set; }
    [Column("reward_type")] public string RewardType { get; set; }
    [Column("reward_amount")] public double RewardAmount { get; set; }

    // 게임이 쓰는 기획 값으로 바꾼다 (모르는 종류 이름이면 예외로 알린다)
    public QuestSpec ToSpec()
    {
        return new QuestSpec(
            Id,
            Name,
            Enum.Parse<QuestConditionType>(ConditionType),
            string.IsNullOrEmpty(TargetUpgradeType) ? null : Enum.Parse<UpgradeType>(TargetUpgradeType),
            TargetValue,
            Enum.Parse<CurrencyType>(RewardType),
            RewardAmount);
    }
}
