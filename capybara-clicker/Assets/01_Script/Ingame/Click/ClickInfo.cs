using UnityEngine;

// 누가 때렸는지 (터치 / 동료)
public enum ClickType
{
    Manual,
    Auto
}

// 한 번의 공격에 필요한 정보를 묶은 읽기 전용 구조체
public readonly struct ClickInfo
{
    public double Damage { get; }
    public Vector2 HitPosition { get; }
    public ClickType ClickType { get; }

    public ClickInfo(double damage, Vector2 hitPosition, ClickType clickType)
    {
        Damage = damage;
        HitPosition = hitPosition;
        ClickType = clickType;
    }
}
