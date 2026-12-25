using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 7일치 보상과 받은 상태를 보여 주고, 오늘 보상을 받는 출석 팝업
public class UI_AttendancePopup : Popup
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    private readonly ClaimAttendanceUseCase _claimAttendanceUseCase = new ClaimAttendanceUseCase();

    private void Awake()
    {
        // 칸이 한 바퀴의 칸 수만큼 연결돼 있어야 한다
        if (_slots.Length != Attendance.DayCount)
        {
            throw new InvalidOperationException($"출석 칸은 {Attendance.DayCount}개가 연결돼야 합니다: {_slots.Length}개");
        }

        _closeButton.onClick.AddListener(Close);
        _claimButton.onClick.AddListener(OnClaimButtonClicked);
    }

    private void Start()
    {
        // 출석이 바뀌면 다시 그린다
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        Refresh(AttendanceManager.Instance.Get());
    }

    private void OnDestroy()
    {
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
        }
    }

    private void OnClaimButtonClicked()
    {
        // 성공하면 OnAttendanceChanged로 화면이 다시 그려진다
        _claimAttendanceUseCase.Execute();
    }

    private void Refresh(IReadOnlyAttendance attendance)
    {
        // 1. 칸마다 보상과 오늘 기준 상태를 그린다
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            Currency reward = attendance.GetReward(day);
            _slots[i].Bind(day, reward, reward.Type == CurrencyType.Gold ? _goldIcon : _gemIcon);
            _slots[i].SetState(AttendanceManager.Instance.GetSlotState(day));
        }

        // 2. 받을 수 있을 때만 버튼을 켠다
        bool canClaim = _claimAttendanceUseCase.CanExecute();
        _claimButton.interactable = canClaim;
        _messageText.text = canClaim ? "오늘 출석 보상을 받으세요." : "내일 다시 와 주세요.";
    }
}
