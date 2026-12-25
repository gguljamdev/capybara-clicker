using DG.Tweening;
using UnityEngine;

// 점점 빨라지며 떨어지는 투사체 (독수리의 똥)
public class DropProjectile : Projectile
{
    protected override Tween CreateMoveTween(Vector3 destination, float duration)
    {
        return transform.DOMove(destination, duration).SetEase(Ease.InQuad);
    }
}
