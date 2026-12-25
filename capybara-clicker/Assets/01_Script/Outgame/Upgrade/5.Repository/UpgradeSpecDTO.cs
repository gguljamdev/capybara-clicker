using System;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// Supabase의 upgrade_specs 테이블 한 줄
[Table("upgrade_specs")]
public class UpgradeSpecDTO : BaseModel
{
    [PrimaryKey("type")] public string Type { get; set; }
    [Column("name")] public string Name { get; set; }
    [Column("description_format")] public string DescriptionFormat { get; set; }
    [Column("cost_type")] public string CostType { get; set; }
    [Column("base_cost")] public double BaseCost { get; set; }
    [Column("cost_growth_rate")] public double CostGrowthRate { get; set; }
    [Column("effect_per_level")] public double EffectPerLevel { get; set; }
    [Column("max_level")] public int MaxLevel { get; set; }

    // 게임이 쓰는 기획 값으로 바꾼다 (모르는 종류 이름이면 예외로 알린다)
    public UpgradeSpec ToSpec()
    {
        return new UpgradeSpec(
            Enum.Parse<UpgradeType>(Type),
            Name,
            DescriptionFormat,
            Enum.Parse<CurrencyType>(CostType),
            BaseCost,
            CostGrowthRate,
            EffectPerLevel,
            MaxLevel);
    }
}
