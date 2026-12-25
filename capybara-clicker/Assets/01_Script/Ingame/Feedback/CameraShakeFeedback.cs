using DG.Tweening;
using UnityEngine;

// 터치했을 때 메인 카메라를 흔드는 카메라 쉐이킹 연출
public class CameraShakeFeedback : MonoBehaviour, IFeedback
{
    [Header("카메라 쉐이킹 (DOShakePosition)")]
    [SerializeField] private float _shakeDuration = 0.15f;
    [SerializeField] private float _shakeStrength = 0.08f;
    [SerializeField] private int _shakeVibrato = 20;
    [SerializeField] private float _shakeRandomness = 90f;

    private Transform _cameraTransform;
    private Vector3 _originalPosition;

    private void Awake()
    {
        // 1. 메인 카메라를 한 번 찾고 원래 위치를 저장한다
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("CameraShakeFeedback: MainCamera 태그가 붙은 카메라를 찾지 못했습니다.", this);
            return;
        }

        _cameraTransform = mainCamera.transform;
        _originalPosition = _cameraTransform.position;
    }

    public void Play(ClickInfo clickInfo)
    {
        // 1. 동료의 공격에는 흔들지 않는다
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 2. 카메라를 못 찾았으면 조용히 넘기지 않고 알린다
        if (_cameraTransform == null)
        {
            Debug.LogError("CameraShakeFeedback: 카메라 참조가 없습니다.", this);
            return;
        }

        // 3. 이전 흔들림을 끊고 원래 위치에서 다시 시작한다
        _cameraTransform.DOKill();
        _cameraTransform.position = _originalPosition;
        _cameraTransform.DOShakePosition(_shakeDuration, _shakeStrength, _shakeVibrato, _shakeRandomness)
            .OnComplete(() => _cameraTransform.position = _originalPosition);
    }
}
