using System;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// Supabase의 roulette_rates 테이블 한 줄
[Table("roulette_rates")]
public class RouletteRateDTO : BaseModel
{
    [PrimaryKey("slot")] public int Slot { get; set; }
    [Column("type")] public string Type { get; set; }
    [Column("amount")] public double Amount { get; set; }
    [Column("weight")] public int Weight { get; set; }

    // 게임이 쓰는 기획 값으로 바꾼다 (모르는 종류 이름이면 예외로 알린다)
    public RouletteSlotSpec ToSpec()
    {
        return new RouletteSlotSpec(Enum.Parse<CurrencyType>(Type), Amount, Weight);
    }
}
