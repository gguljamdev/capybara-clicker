using System;
using Cysharp.Threading.Tasks;

// 서버에서 받은 랭킹을 들고 있는 매니저
public class RankingManager : SingletonBehaviour<RankingManager>
{
    // 랭킹을 불러오는 저장소 (어디에서 불러오는지는 몰라도 된다)
    private IRankingRepository _repository;

    // 랭킹을 새로 받으면 알린다 (매니저는 누가 듣는지 모른다)
    public event Action OnRankingChanged;

    // 마지막으로 받은 랭킹. 아직 받지 않았으면 null
    public Ranking Current { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스이거나 로그인하지 않았으면 더 진행하지 않는다
        if (Instance != this || !AccountManager.EnsureLoggedIn())
        {
            return;
        }

        _repository = PlayerDataManager.Instance.RankingRepository;
    }

    // 불러오지 못하면 예외로 알리고, 전에 받은 랭킹은 그대로 둔다
    public async UniTask RefreshAsync()
    {
        Current = await _repository.LoadAsync();
        OnRankingChanged?.Invoke();
    }
}
