using Cysharp.Threading.Tasks;

// 로그인한 유저의 데이터를 불러오고, 기능마다 필요한 저장소를 인터페이스로 내주는 매니저
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    private ServerPlayerDataRepository _repository;

    // 구현체는 하나지만, 각 매니저는 자기 기능의 약속만 안다
    public ICurrencyRepository CurrencyRepository => _repository;
    public IUpgradeRepository UpgradeRepository => _repository;
    public ICompanionRepository CompanionRepository => _repository;
    public IAttendanceRepository AttendanceRepository => _repository;
    public IRouletteRepository RouletteRepository => _repository;
    public IQuestRepository QuestRepository => _repository;

    // 랭킹은 유저 데이터에 담지 않고, 볼 때마다 서버에서 불러온다
    public IRankingRepository RankingRepository { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }

    public async UniTask LoadAsync(string token)
    {
        ServerPlayerDataRepository repository = new ServerPlayerDataRepository(token);
        await repository.LoadAsync();
        _repository = repository;
        RankingRepository = new ServerRankingRepository(token);
    }

    private void OnApplicationPause(bool isPaused)
    {
        // 앱을 내리면 미뤄 둔 저장을 바로 보낸다
        if (isPaused)
        {
            _repository?.Flush();
        }
    }

    private void OnApplicationQuit()
    {
        _repository?.Flush();
    }
}
