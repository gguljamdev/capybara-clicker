using System;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;

// API 서버에서 랭킹을 불러오는 저장소
public class ServerRankingRepository : IRankingRepository
{
    private readonly string _token;

    public ServerRankingRepository(string token)
    {
        _token = token;
    }

    public async UniTask<Ranking> LoadAsync()
    {
        // 토큰이 있어야 서버가 누구의 순위를 함께 보낼지 안다
        ServerResponse response = await ServerApi.GetAsync("/ranking", _token);
        if (!response.IsSuccess)
        {
            throw new InvalidOperationException($"랭킹을 불러오지 못했습니다. (상태 코드: {response.StatusCode})");
        }

        return JsonConvert.DeserializeObject<RankingDTO>(response.Body).ToRanking();
    }
}
