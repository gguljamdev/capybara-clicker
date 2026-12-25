using UnityEngine;

// 투사체를 던지는 공격 (오리, 독수리). 날아가는 모양은 투사체 프리팹이 정한다
public class ProjectileAttackAbility : AttackAbility
{
    [SerializeField] private Projectile _projectilePrefab;
    [SerializeField] private Transform _muzzle;
    [SerializeField] private float _flightTime = 0.6f;

    protected override void StartAttack(double damage)
    {
        Vector2 targetPosition = Target.transform.position;
        Projectile projectile = ObjectFactory.Create(_projectilePrefab, _muzzle.position);
        projectile.Launch(targetPosition, _flightTime, () => HitTarget(damage, targetPosition));
    }
}
