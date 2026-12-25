using System;
using UnityEngine;

// 출석 엔티티를 들고 읽기 전용으로 내주며, 보상 받기를 기록하고 알리는 매니저
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private Attendance _attendance;

    // 오늘 날짜를 알려 주는 시계
    private IClock _clock;

    // 출석 상태를 저장하고 불러오는 저장소 (어디에 저장하는지는 몰라도 된다)
    private IAttendanceRepository _repository;

    // 출석이 바뀌었음을 알린다 (매니저는 누가 듣는지 모른다)
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // 오늘 받을 수 있는지
    public bool CanClaim => _attendance.CanClaim(_clock.Today);

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스이거나 로그인하지 않았으면 더 진행하지 않는다
        if (Instance != this || !AccountManager.EnsureLoggedIn())
        {
            return;
        }

        // 기기 날짜를 바꿔 보상을 여러 번 받지 못하도록 서버 날짜로 판정한다
        _clock = new ServerDateClock();
        _repository = PlayerDataManager.Instance.AttendanceRepository;

        // 날짜가 없으면 기록이 없는 것으로 보고, 있으면 받은 칸 수를 한 바퀴 안으로 맞춘다
        DateTime? lastClaimDate = _repository.LoadLastClaimDate();
        int claimedCount = lastClaimDate == null
            ? 0
            : Mathf.Clamp(_repository.LoadClaimedCount(), 0, Attendance.DayCount);

        // 기획 테이블과 저장된 상태로 출석을 만든다 (잘못된 테이블은 Attendance가 예외로 알린다)
        _attendance = new Attendance(GameSpecManager.Instance.AttendanceRewards, claimedCount, lastClaimDate);
    }

    public IReadOnlyAttendance Get()
    {
        return _attendance;
    }

    // 오늘 기준 day일차 칸의 상태 (UI가 오늘 날짜를 몰라도 되도록)
    public SlotState GetSlotState(int day)
    {
        return _attendance.GetSlotState(day, _clock.Today);
    }

    // 받을 수 있으면 기록하고 알린다. 재화 지급은 유스케이스가 한다
    public bool TryClaim(out Currency reward)
    {
        if (!_attendance.TryClaim(_clock.Today, out reward))
        {
            return false;
        }

        _repository.Save(_attendance);
        OnAttendanceChanged?.Invoke(_attendance);
        return true;
    }
}
