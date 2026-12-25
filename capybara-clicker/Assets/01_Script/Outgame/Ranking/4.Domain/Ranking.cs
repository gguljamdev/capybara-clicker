using System.Collections.Generic;

// 서버가 계산한 랭킹 (만든 뒤에는 읽기만 한다)
public class Ranking
{
    // 전투력이 높은 순서로 정렬된 상위 유저
    public IReadOnlyList<RankingEntry> Entries { get; }

    // 내 순위. 아직 저장한 기록이 없으면 null
    public RankingEntry? Mine { get; }

    public Ranking(IReadOnlyList<RankingEntry> entries, RankingEntry? mine)
    {
        Entries = entries;
        Mine = mine;
    }
}
