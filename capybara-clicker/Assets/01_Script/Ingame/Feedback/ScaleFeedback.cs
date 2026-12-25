using DG.Tweening;
using UnityEngine;

// 맞은 순간 크기가 커졌다 돌아오는 움찔 연출
public class ScaleFeedback : MonoBehaviour, IFeedback
{
    [Header("움찔 (DOPunchScale)")]
    [SerializeField] private float _punchScale = 0.2f;
    [SerializeField] private float _punchDuration = 0.15f;
    [SerializeField] private int _punchVibrato = 5;
    [SerializeField] private float _punchElasticity = 0.5f;

    public void Play(ClickInfo clickInfo)
    {
        // 이전 움찔을 끊고 원래 크기에서 다시 시작한다
        transform.DOKill();
        transform.localScale = Vector3.one;
        transform.DOPunchScale(Vector3.one * _punchScale, _punchDuration, _punchVibrato, _punchElasticity);
    }
}
