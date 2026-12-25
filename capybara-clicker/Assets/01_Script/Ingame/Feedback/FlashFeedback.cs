using DG.Tweening;
using UnityEngine;

// 맞은 순간 스프라이트의 색을 바꿨다가 되돌리는 플래시 연출
[RequireComponent(typeof(SpriteRenderer))]
public class FlashFeedback : MonoBehaviour, IFeedback
{
    [Header("플래시 (DOColor)")]
    [SerializeField] private Color _flashColor = Color.red;
    [SerializeField] private float _flashDuration = 0.2f;

    private SpriteRenderer _spriteRenderer;
    private Color _originalColor;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _originalColor = _spriteRenderer.color;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 이전 플래시를 끊고 처음부터 다시 재생한다
        _spriteRenderer.DOKill();
        _spriteRenderer.color = _flashColor;
        _spriteRenderer.DOColor(_originalColor, _flashDuration);
    }
}
