// 상태 머신(CompanionHfsm)이 동료에게 묻고 시키는 일의 약속. 테스트에서는 가짜 동료로 바꿔 끼운다
public interface ICompanionActor
{
    bool HasTarget { get; }
    bool CanMove { get; }
    bool IsInRange { get; }
    bool IsAttackReady { get; }

    void MoveTowardTarget(float deltaTime);
    void Attack();
    void SetMoving(bool isMoving);
}
