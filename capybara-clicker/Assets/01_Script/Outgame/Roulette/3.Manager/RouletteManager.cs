using System;
using UnityEngine;

// 룰렛 엔티티를 들고 읽기 전용으로 내주며, 돌리기를 기록하고 알리는 매니저
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    [SerializeField] private int _dailySpinCount = 3;

    // 당첨 칸을 고를 난수
    private readonly System.Random _random = new System.Random();

    private Roulette _roulette;

    // 오늘 날짜를 알려 주는 시계
    private IClock _clock;

    // 룰렛 상태를 저장하고 불러오는 저장소 (어디에 저장하는지는 몰라도 된다)
    private IRouletteRepository _repository;

    // 룰렛이 바뀌었음을 알린다 (매니저는 누가 듣는지 모른다)
    public event Action<IReadOnlyRoulette> OnRouletteChanged;

    // 오늘 남은 횟수
    public int Remaining => _roulette.GetRemaining(_clock.Today);

    // 오늘 돌릴 수 있는지
    public bool CanSpin => _roulette.CanSpin(_clock.Today);

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스이거나 로그인하지 않았으면 더 진행하지 않는다
        if (Instance != this || !AccountManager.EnsureLoggedIn())
        {
            return;
        }

        // 기기 날짜를 바꿔 횟수를 되돌리지 못하도록 서버 날짜로 판정한다
        _clock = new ServerDateClock();
        _repository = PlayerDataManager.Instance.RouletteRepository;

        // 날짜가 없으면 기록이 없는 것으로 본다
        DateTime? lastSpinDate = _repository.LoadLastSpinDate();
        int usedCount = lastSpinDate == null ? 0 : Mathf.Max(0, _repository.LoadUsedCount());

        // 기획 테이블과 저장된 상태로 룰렛을 만든다 (잘못된 테이블은 Roulette가 예외로 알린다)
        _roulette = new Roulette(GameSpecManager.Instance.RouletteSlots, _dailySpinCount, usedCount, lastSpinDate);
        if (!_roulette.HasWinnableSlot)
        {
            Debug.LogWarning("룰렛 확률 테이블에 당첨될 수 있는 칸이 없습니다. 개수와 가중치를 확인하세요.");
        }
    }

    public IReadOnlyRoulette Get()
    {
        return _roulette;
    }

    // 돌릴 수 있으면 횟수를 쓰고 알린다. 재화 지급은 유스케이스가 한다
    public bool TrySpin(out int slotIndex, out Currency reward)
    {
        if (!_roulette.TrySpin(_clock.Today, _random.NextDouble(), out slotIndex, out reward))
        {
            return false;
        }

        _repository.Save(_roulette);
        OnRouletteChanged?.Invoke(_roulette);
        return true;
    }
}
