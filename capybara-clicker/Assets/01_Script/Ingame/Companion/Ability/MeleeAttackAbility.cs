// 바로 앞에서 무는 근접 공격 (악어)
public class MeleeAttackAbility : AttackAbility
{
    protected override void StartAttack(double damage)
    {
        HitTarget(damage, Target.transform.position);
    }
}
