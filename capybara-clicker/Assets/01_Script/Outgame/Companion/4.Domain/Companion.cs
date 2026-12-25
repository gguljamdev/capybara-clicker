using System;

// 기획 값(CompanionSpec) 하나와 지금 레벨을 들고 있는 동료 엔티티. 레벨 0은 아직 해금하지 않은 상태다
public class Companion : IReadOnlyCompanion
{
    private readonly CompanionSpec _spec;
    private int _level;

    public Companion(CompanionSpec spec, int level)
    {
        // 기획 값이 없으면 만들 수 없다
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec));
        }

        // 정의된 종류여야 한다
        if (!Enum.IsDefined(typeof(CompanionType), spec.Type))
        {
            throw new ArgumentException($"유효하지 않은 동료 종류입니다: {spec.Type}", nameof(spec));
        }

        // 화면에 보일 이름이 있어야 한다
        if (string.IsNullOrWhiteSpace(spec.Name) || string.IsNullOrWhiteSpace(spec.AttackName))
        {
            throw new ArgumentException($"[{spec.Type}] 이름과 공격 이름은 비어 있을 수 없습니다.", nameof(spec));
        }

        // 기본 비용은 0이어도 된다 (처음부터 함께하는 동료)
        if (!(spec.BaseCost >= 0d) || double.IsInfinity(spec.BaseCost))
        {
            throw new ArgumentException($"[{spec.Type}] 기본 비용은 0 이상인 유한수여야 합니다.", nameof(spec));
        }

        // 나머지 수치는 0보다 커야 한다 (NaN도 막는다)
        if (!IsPositive(spec.CostPerLevel))
        {
            throw new ArgumentException($"[{spec.Type}] 레벨당 비용 증가량은 0보다 큰 유한수여야 합니다.", nameof(spec));
        }

        if (!IsPositive(spec.BaseDamage) || !IsPositive(spec.DamagePerLevel))
        {
            throw new ArgumentException($"[{spec.Type}] 공격력과 레벨당 증가량은 0보다 큰 유한수여야 합니다.", nameof(spec));
        }

        if (spec.MaxLevel < 1)
        {
            throw new ArgumentException($"[{spec.Type}] 최대 레벨은 1 이상이어야 합니다.", nameof(spec));
        }

        if (!IsPositive(spec.AttackInterval))
        {
            throw new ArgumentException($"[{spec.Type}] 공격 간격은 0보다 큰 유한수여야 합니다.", nameof(spec));
        }

        // 레벨은 0부터 최대 레벨까지다
        if (level < 0 || level > spec.MaxLevel)
        {
            throw new ArgumentOutOfRangeException(nameof(level), $"[{spec.Type}] 레벨은 0~{spec.MaxLevel} 범위여야 합니다.");
        }

        _spec = spec;
        _level = level;
    }

    public CompanionType Type => _spec.Type;
    public string Name => _spec.Name;
    public string AttackName => _spec.AttackName;
    public int Level => _level;
    public int MaxLevel => _spec.MaxLevel;
    public bool IsUnlocked => _level > 0;
    public bool IsMaxLevel => _level >= _spec.MaxLevel;
    public double Damage => DamageAt(_level);
    public double NextDamage => IsMaxLevel ? Damage : DamageAt(_level + 1);

    // 레벨마다 일정하게 늘어나는 젬 비용
    public Currency Cost => new Currency(CurrencyType.Gem, _spec.BaseCost + _spec.CostPerLevel * _level);
    public float AttackInterval => _spec.AttackInterval;

    public bool CanUnlock()
    {
        return !IsUnlocked;
    }

    public bool CanLevelUp()
    {
        return IsUnlocked && !IsMaxLevel;
    }

    public bool TryUnlock()
    {
        if (!CanUnlock())
        {
            return false;
        }

        _level = 1;
        return true;
    }

    public bool TryLevelUp()
    {
        if (!CanLevelUp())
        {
            return false;
        }

        _level++;
        return true;
    }

    private static bool IsPositive(double value)
    {
        return value > 0d && !double.IsInfinity(value);
    }

    // 해금 전에는 공격력이 없고, 해금한 뒤에는 레벨마다 일정하게 오른다
    private double DamageAt(int level)
    {
        if (level <= 0)
        {
            return 0d;
        }

        return _spec.BaseDamage + _spec.DamagePerLevel * (level - 1);
    }
}
