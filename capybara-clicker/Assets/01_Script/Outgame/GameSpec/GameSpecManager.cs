using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;

// 기획 테이블을 Supabase에서 한 번에 불러와 들고 있는 매니저. 밸런스를 바꿔도 다시 빌드하지 않는다
public class GameSpecManager : SingletonBehaviour<GameSpecManager>
{
    public IReadOnlyList<UpgradeSpec> UpgradeSpecs { get; private set; }
    public IReadOnlyList<CompanionSpec> CompanionSpecs { get; private set; }
    public IReadOnlyList<IAttendanceRewardData> AttendanceRewards { get; private set; }
    public IReadOnlyList<RouletteSlotSpec> RouletteSlots { get; private set; }
    public IReadOnlyList<QuestSpec> QuestSpecs { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync()
    {
        // 1. 서로 기다릴 필요가 없는 다섯 테이블을 동시에 요청한다
        (List<UpgradeSpecDTO> upgrades, List<CompanionSpecDTO> companions,
            List<AttendanceRewardDTO> rewards, List<RouletteRateDTO> rates, List<QuestSpecDTO> quests) = await UniTask.WhenAll(
            SupabaseApi.GetAllAsync<UpgradeSpecDTO>(),
            SupabaseApi.GetAllAsync<CompanionSpecDTO>(),
            SupabaseApi.GetAllAsync<AttendanceRewardDTO>(),
            SupabaseApi.GetAllAsync<RouletteRateDTO>(),
            SupabaseApi.GetAllAsync<QuestSpecDTO>());

        // 2. 게임이 쓰는 기획 값으로 바꾼다. 행의 순서는 정해져 있지 않으므로 번호가 있는 테이블은 정렬한다
        UpgradeSpecs = upgrades.Select(row => row.ToSpec()).ToList();
        CompanionSpecs = companions.Select(row => row.ToSpec()).OrderBy(spec => spec.Type).ToList();
        AttendanceRewards = rewards.OrderBy(row => row.Day).ToList();
        RouletteSlots = rates.OrderBy(row => row.Slot).Select(row => row.ToSpec()).ToList();
        QuestSpecs = quests.OrderBy(row => row.Id).Select(row => row.ToSpec()).ToList();
    }
}
