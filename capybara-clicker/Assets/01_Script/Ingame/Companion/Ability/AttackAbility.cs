using System;
using UnityEngine;

// 공격 간격을 재고 카피바라를 때리는 공격 능력의 부모. 때리는 방식은 자식 클래스가 정한다
[RequireComponent(typeof(StatContainer))]
public abstract class AttackAbility : MonoBehaviour, IAbility
{
    private StatContainer _stats;
    private Func<double> _getPower;
    private float _cooldown;

    // 공격을 시작했음을 알린다 (애니메이션 재생)
    public event Action OnAttacked;

    public bool IsReady => _cooldown <= 0f;

    protected Capybara Target { get; private set; }

    private bool HasTarget => Target != null && Target.isActiveAndEnabled;

    private void Awake()
    {
        _stats = GetComponent<StatContainer>();
    }

    public void Bind(Capybara target, Func<double> getPower)
    {
        Target = target;
        _getPower = getPower;
    }

    public void TickCooldown(float deltaTime)
    {
        _cooldown = Mathf.Max(0f, _cooldown - deltaTime);
    }

    public void Execute()
    {
        // 간격이 남았거나 때릴 대상이 없으면 공격하지 않는다
        if (!IsReady || !HasTarget)
        {
            return;
        }

        _cooldown = _stats.Get(StatId.AttackInterval);
        StartAttack(_getPower());
        OnAttacked?.Invoke();
    }

    protected abstract void StartAttack(double damage);

    protected void HitTarget(double damage, Vector2 position)
    {
        // 투사체나 혀가 닿기 전에 대상이 사라졌을 수 있다
        if (HasTarget)
        {
            Target.Hit(new ClickInfo(damage, position, ClickType.Auto));
        }
    }
}
