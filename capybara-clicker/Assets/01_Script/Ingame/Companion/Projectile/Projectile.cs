using System;
using DG.Tweening;
using UnityEngine;

// 목표까지 날아가 닿은 순간을 알리고 풀로 돌아가는 투사체의 부모. 날아가는 모양은 자식 클래스가 정한다
public abstract class Projectile : MonoBehaviour
{
    [SerializeField] private ParticleSystem _hitEffect;

    private Tween _tween;

    public void Launch(Vector3 destination, float duration, Action onArrived)
    {
        // 풀에서 다시 꺼냈을 때 이전 회전이 남아 있지 않게 한다
        transform.rotation = Quaternion.identity;
        _tween = CreateMoveTween(destination, duration).OnComplete(() => Arrive(destination, onArrived));
    }

    protected abstract Tween CreateMoveTween(Vector3 destination, float duration);

    private void Arrive(Vector3 position, Action onArrived)
    {
        onArrived?.Invoke();
        EffectPlayer.Play(_hitEffect, position);
        ObjectFactory.Release(this);
    }

    private void OnDisable()
    {
        // 풀로 돌아가거나 사라지면 남은 Tween을 끊는다
        _tween?.Kill();
        _tween = null;
    }
}
