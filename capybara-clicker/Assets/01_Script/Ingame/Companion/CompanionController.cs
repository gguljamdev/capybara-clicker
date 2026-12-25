using System;
using UnityEngine;

// 붙어 있는 능력(이동, 공격)을 조합해 움직이는 동료. 종류마다 다른 행동은 능력 컴포넌트가 맡으므로 종류를 묻는 if문이 없다
[RequireComponent(typeof(AbilityContainer), typeof(StatContainer))]
public class CompanionController : MonoBehaviour, ICompanionActor
{
    private static readonly int MoveHash = Animator.StringToHash("Move");
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    [SerializeField] private CompanionType _type;
    [SerializeField] private Animator _animator;

    private Capybara _target;
    private AttackAbility _attack;

    // 이동 능력이 없는 동료(오리)는 null이고, 제자리에서 공격한다
    private MoveAbility _move;

    private CompanionHfsm _machine;

    public CompanionType Type => _type;

    bool ICompanionActor.HasTarget => _target != null && _target.isActiveAndEnabled;
    bool ICompanionActor.CanMove => _move != null;
    bool ICompanionActor.IsInRange => _move == null || _move.IsInRange(_target.transform.position);
    bool ICompanionActor.IsAttackReady => _attack.IsReady;

    // 때릴 대상과 공격할 때마다 읽을 파워를 받고, 상태 머신을 시작한다
    public void Bind(Capybara target, Func<double> getPower, float attackInterval)
    {
        _target = target;
        GetComponent<StatContainer>().Set(StatId.AttackInterval, attackInterval);

        AbilityContainer abilities = GetComponent<AbilityContainer>();
        abilities.TryGet(out _move);
        _attack = abilities.Get<AttackAbility>();
        _attack.Bind(target, getPower);
        _attack.OnAttacked += PlayAttackAnimation;

        _machine = new CompanionHfsm(this);
    }

    private void Update()
    {
        // Bind가 불리기 전에는 움직이지 않는다
        if (_machine == null)
        {
            return;
        }

        _attack.TickCooldown(Time.deltaTime);
        _machine.Tick(Time.deltaTime);
    }

    private void OnDestroy()
    {
        if (_attack != null)
        {
            _attack.OnAttacked -= PlayAttackAnimation;
        }
    }

    void ICompanionActor.MoveTowardTarget(float deltaTime)
    {
        _move.TickTowards(_target.transform.position, deltaTime);
    }

    void ICompanionActor.Attack()
    {
        _attack.Execute();
    }

    void ICompanionActor.SetMoving(bool isMoving)
    {
        _animator.SetBool(MoveHash, isMoving);
    }

    private void PlayAttackAnimation()
    {
        _animator.SetTrigger(AttackHash);
    }
}
