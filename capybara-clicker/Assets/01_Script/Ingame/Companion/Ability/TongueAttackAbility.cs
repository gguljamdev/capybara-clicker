using DG.Tweening;
using UnityEngine;

// 혀를 뻗어 때리고 거두는 공격 (개구리)
public class TongueAttackAbility : AttackAbility
{
    [SerializeField] private LineRenderer _tongue;
    [SerializeField] private Transform _mouth;
    [SerializeField] private float _extendDuration = 0.12f;
    [SerializeField] private float _retractDuration = 0.12f;

    private Sequence _sequence;

    protected override void StartAttack(double damage)
    {
        // 1. 앞선 공격이 남아 있으면 끝까지 진행시켜 대미지를 빠뜨리지 않는다
        _sequence?.Complete(true);

        // 2. 입에서 시작하는 길이 0의 혀를 켠다
        Vector3 mouth = _mouth.position;
        Vector3 tip = Target.transform.position;
        SetTongue(mouth, mouth);
        _tongue.enabled = true;

        // 3. 뻗고, 닿은 순간 때리고, 거둔다
        _sequence = DOTween.Sequence()
            .Append(DOTween.To(() => mouth, end => SetTongue(mouth, end), tip, _extendDuration))
            .AppendCallback(() => HitTarget(damage, tip))
            .Append(DOTween.To(() => tip, end => SetTongue(mouth, end), mouth, _retractDuration))
            .OnComplete(() => _tongue.enabled = false)
            .OnKill(() => _sequence = null);
    }

    private void OnDisable()
    {
        _sequence?.Kill();
        _tongue.enabled = false;
    }

    private void SetTongue(Vector3 start, Vector3 end)
    {
        _tongue.SetPosition(0, start);
        _tongue.SetPosition(1, end);
    }
}
