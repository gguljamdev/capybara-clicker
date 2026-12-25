using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 여섯 칸의 보상과 남은 횟수를 보여 주고, 돌리면 당첨된 칸에서 휠을 멈추는 룰렛 팝업
public class UI_RoulettePopup : Popup
{
    // 첫 칸이 핀 아래에 오는 휠의 각도와 칸 하나의 각도
    private const float FirstSlotAngle = -30f;
    private const float SlotAngle = 360f / Roulette.SlotCount;

    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _spinButton;
    [SerializeField] private RectTransform _wheel;
    [SerializeField] private Image[] _slotIcons;
    [SerializeField] private TextMeshProUGUI[] _slotAmounts;
    [SerializeField] private TextMeshProUGUI _remainingText;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    [Header("회전")]
    [SerializeField] private float _spinDuration = 3f;
    [SerializeField] private int _extraTurns = 5;

    private readonly SpinRouletteUseCase _spinRouletteUseCase = new SpinRouletteUseCase();

    // 돌아가는 동안 보상 숫자를 늦춰 보여 줄 HUD의 재화 UI
    private UI_Currency _currencyView;

    // 돌아가고 있는 휠의 Tween (멈춰 있으면 null)
    private Tween _spinTween;

    // 이미 지급했지만 HUD에 아직 보이지 않은 보상 (없으면 null)
    private Currency? _heldReward;

    // 돌아가는 동안에는 닫지 않는다
    public override bool CanClose => _spinTween == null;

    private void Awake()
    {
        // 아이콘과 개수 글자가 칸 수만큼 연결돼 있어야 한다
        if (_slotIcons.Length != Roulette.SlotCount || _slotAmounts.Length != Roulette.SlotCount)
        {
            throw new InvalidOperationException(
                $"룰렛 칸은 {Roulette.SlotCount}개가 연결돼야 합니다: 아이콘 {_slotIcons.Length}개, 개수 {_slotAmounts.Length}개");
        }

        _currencyView = FindAnyObjectByType<UI_Currency>();
        _closeButton.onClick.AddListener(Close);
        _spinButton.onClick.AddListener(OnSpinButtonClicked);
    }

    private void Start()
    {
        DrawSlots();
        _messageText.text = RouletteManager.Instance.CanSpin ? string.Empty : "내일 다시 돌릴 수 있어요";
        Refresh();
    }

    private void OnDestroy()
    {
        // 씬을 옮겨 팝업이 사라져도 Tween과 늦춰 둔 숫자가 남지 않게 한다
        _spinTween?.Kill();
        ReleaseHeldReward();
    }

    private void OnSpinButtonClicked()
    {
        // 1. 기록과 지급을 먼저 끝낸다
        if (_spinTween != null || !_spinRouletteUseCase.Execute(out int slotIndex, out Currency reward))
        {
            return;
        }

        // 2. 휠이 멈추기 전에 HUD의 숫자로 결과가 드러나지 않게 한다
        HoldReward(reward);

        // 3. 당첨된 칸까지 휠을 돌린다
        _messageText.text = string.Empty;
        _spinTween = _wheel
            .DOLocalRotate(GetTargetAngles(slotIndex), _spinDuration, RotateMode.FastBeyond360)
            .SetEase(Ease.OutCubic)
            .OnComplete(() => OnSpinCompleted(reward));
        Refresh();
    }

    private void OnSpinCompleted(Currency reward)
    {
        _spinTween = null;
        ReleaseHeldReward();

        string currencyName = reward.Type == CurrencyType.Gold ? "골드" : "젬";
        _messageText.text = $"{currencyName} {reward.ToFormattedString()}개 획득!";
        Refresh();
    }

    // 지금 각도에서 시계 방향으로 몇 바퀴 더 돈 뒤 당첨된 칸이 핀 아래에 오는 각도
    private Vector3 GetTargetAngles(int slotIndex)
    {
        float currentAngle = _wheel.localEulerAngles.z;
        float slotAngle = Mathf.Repeat(FirstSlotAngle - SlotAngle * slotIndex, 360f);
        float distance = Mathf.Repeat(currentAngle - slotAngle, 360f) + 360f * _extraTurns;
        return new Vector3(0f, 0f, currentAngle - distance);
    }

    private void DrawSlots()
    {
        IReadOnlyRoulette roulette = RouletteManager.Instance.Get();
        for (int i = 0; i < Roulette.SlotCount; i++)
        {
            Currency reward = roulette.GetReward(i);
            _slotIcons[i].sprite = reward.Type == CurrencyType.Gold ? _goldIcon : _gemIcon;
            _slotAmounts[i].text = reward.ToFormattedString();
        }
    }

    // 남은 횟수와 버튼 상태를 그린다. 돌아가는 동안에는 두 버튼을 모두 잠근다
    private void Refresh()
    {
        int dailySpinCount = RouletteManager.Instance.Get().DailySpinCount;
        _remainingText.text = $"남은 횟수: {RouletteManager.Instance.Remaining}/{dailySpinCount}";
        _closeButton.interactable = CanClose;
        _spinButton.interactable = CanClose && _spinRouletteUseCase.CanExecute();
    }

    private void HoldReward(Currency reward)
    {
        _heldReward = reward;
        _currencyView.HoldDisplay(reward);
    }

    private void ReleaseHeldReward()
    {
        // HUD가 먼저 파괴됐을 수 있다
        if (_heldReward != null && _currencyView != null)
        {
            _currencyView.ReleaseDisplay(_heldReward.Value);
        }

        _heldReward = null;
    }
}
