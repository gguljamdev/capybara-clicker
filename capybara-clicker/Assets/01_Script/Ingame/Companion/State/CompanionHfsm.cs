using System;
using UnityHFSM;

// 모든 동료가 함께 쓰는 상태 머신. 대기 → 이동 → 공격의 순서만 정하고, 실제 행동은 ICompanionActor에 맡긴다
public class CompanionHfsm
{
    private readonly ICompanionActor _actor;
    private readonly StateMachine<CompanionHfsmStateId> _machine;
    private float _deltaTime;

    public CompanionHfsmStateId Current => _machine.ActiveStateName;

    private bool ShouldMove => _actor.HasTarget && _actor.CanMove && !_actor.IsInRange;

    // 움직이지 않는 동료는 어디서든 공격할 수 있다
    private bool ShouldAttack => _actor.HasTarget && (!_actor.CanMove || _actor.IsInRange);

    public CompanionHfsm(ICompanionActor actor)
    {
        _actor = actor ?? throw new ArgumentNullException(nameof(actor));
        _machine = new StateMachine<CompanionHfsmStateId>();
        AddStates();
        AddTransitions();
        _machine.SetStartState(CompanionHfsmStateId.Idle);
        _machine.Init();
    }

    public void Tick(float deltaTime)
    {
        _deltaTime = deltaTime;
        _machine.OnLogic();
    }

    private void AddStates()
    {
        _machine.AddState(CompanionHfsmStateId.Idle, onEnter: _ => _actor.SetMoving(false));

        _machine.AddState(
            CompanionHfsmStateId.Moving,
            onEnter: _ => _actor.SetMoving(true),
            onLogic: _ => _actor.MoveTowardTarget(_deltaTime),
            onExit: _ => _actor.SetMoving(false));

        _machine.AddState(CompanionHfsmStateId.Attacking, onLogic: _ => AttackIfReady());
    }

    private void AddTransitions()
    {
        // 때릴 대상이 사라지면 어느 상태에서든 멈춘다
        _machine.AddTransitionFromAny(CompanionHfsmStateId.Idle, _ => !_actor.HasTarget);

        _machine.AddTransition(CompanionHfsmStateId.Idle, CompanionHfsmStateId.Moving, _ => ShouldMove);
        _machine.AddTransition(CompanionHfsmStateId.Idle, CompanionHfsmStateId.Attacking, _ => ShouldAttack);
        _machine.AddTransition(CompanionHfsmStateId.Moving, CompanionHfsmStateId.Attacking, _ => ShouldAttack);
        _machine.AddTransition(CompanionHfsmStateId.Attacking, CompanionHfsmStateId.Moving, _ => ShouldMove);
    }

    private void AttackIfReady()
    {
        if (_actor.IsAttackReady)
        {
            _actor.Attack();
        }
    }
}
