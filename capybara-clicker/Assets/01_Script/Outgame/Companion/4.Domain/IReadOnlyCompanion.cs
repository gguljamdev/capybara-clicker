// 동료를 읽기만 하는 약속. 해금과 레벨 올리기는 CompanionManager로만 한다
public interface IReadOnlyCompanion
{
    CompanionType Type { get; }
    string Name { get; }
    string AttackName { get; }
    int Level { get; }
    int MaxLevel { get; }
    bool IsUnlocked { get; }
    bool IsMaxLevel { get; }

    // 지금 레벨의 공격력과 다음 레벨의 공격력
    double Damage { get; }
    double NextDamage { get; }

    // 해금하거나 레벨을 올리는 데 드는 비용
    Currency Cost { get; }
    float AttackInterval { get; }

    bool CanUnlock();
    bool CanLevelUp();
}
