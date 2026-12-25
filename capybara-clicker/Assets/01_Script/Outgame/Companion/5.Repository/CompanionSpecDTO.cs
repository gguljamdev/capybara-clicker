using System;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// Supabase의 companion_specs 테이블 한 줄
[Table("companion_specs")]
public class CompanionSpecDTO : BaseModel
{
    [PrimaryKey("type")] public string Type { get; set; }
    [Column("name")] public string Name { get; set; }
    [Column("attack_name")] public string AttackName { get; set; }
    [Column("base_cost")] public double BaseCost { get; set; }
    [Column("cost_per_level")] public double CostPerLevel { get; set; }
    [Column("base_damage")] public double BaseDamage { get; set; }
    [Column("damage_per_level")] public double DamagePerLevel { get; set; }
    [Column("max_level")] public int MaxLevel { get; set; }
    [Column("attack_interval")] public float AttackInterval { get; set; }

    // 게임이 쓰는 기획 값으로 바꾼다 (모르는 종류 이름이면 예외로 알린다)
    public CompanionSpec ToSpec()
    {
        return new CompanionSpec(
            Enum.Parse<CompanionType>(Type),
            Name,
            AttackName,
            BaseCost,
            CostPerLevel,
            BaseDamage,
            DamagePerLevel,
            MaxLevel,
            AttackInterval);
    }
}
