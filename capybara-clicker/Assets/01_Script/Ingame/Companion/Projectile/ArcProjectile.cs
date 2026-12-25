using DG.Tweening;
using UnityEngine;

// 돌면서 포물선으로 날아가는 투사체 (오리의 귤)
public class ArcProjectile : Projectile
{
    [SerializeField] private float _jumpPower = 1.5f;
    [SerializeField] private float _spinAngle = 360f;

    protected override Tween CreateMoveTween(Vector3 destination, float duration)
    {
        Tween spin = transform
            .DORotate(new Vector3(0f, 0f, -_spinAngle), duration, RotateMode.FastBeyond360)
            .SetRelative(true)
            .SetEase(Ease.Linear);
        return transform.DOJump(destination, _jumpPower, 1, duration).Join(spin);
    }
}
