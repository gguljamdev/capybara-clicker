using Cysharp.Threading.Tasks;

// 랭킹을 불러오는 약속. 순위와 전투력은 서버가 계산하므로 보내는 메서드는 없다
public interface IRankingRepository
{
    // 상위 유저와 내 순위를 불러온다. 불러오지 못하면 예외로 알린다
    UniTask<Ranking> LoadAsync();
}
