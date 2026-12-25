using System;
using System.Collections.Generic;

// 상태 머신이 시킨 일을 순서대로 적어 두는 가짜 동료
public class FakeCompanionActor : ICompanionActor
{
    public bool HasTarget { get; set; }
    public bool CanMove { get; set; } = true;
    public bool InRange { get; set; }
    public bool Ready { get; set; } = true;
    public bool RejectTargetQueries { get; set; }
    public Action OnMove;
    public readonly List<string> Calls = new();
    public readonly List<float> MoveTimes = new();

    public bool IsInRange => RejectTargetQueries
        ? throw new InvalidOperationException("대상 없이 범위를 조회했습니다.") : InRange;
    public bool IsAttackReady => RejectTargetQueries
        ? throw new InvalidOperationException("대상 없이 공격 준비를 조회했습니다.") : Ready;

    public void MoveTowardTarget(float deltaTime)
    {
        Calls.Add("Move");
        MoveTimes.Add(deltaTime);
        OnMove?.Invoke();
    }

    public void Attack() => Calls.Add("Attack");
    public void SetMoving(bool moving) => Calls.Add(moving ? "MovingOn" : "MovingOff");
}
