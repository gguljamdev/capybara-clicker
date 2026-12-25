using System;
using System.Collections.Generic;
using System.Linq;

// 랭킹 응답의 본문 (필드 이름은 JSON 키와 같다)
[Serializable]
public class RankingDTO
{
    public List<RankingEntryDTO> entries = new();

    // 저장한 기록이 없는 유저는 null
    public RankingEntryDTO mine;

    public Ranking ToRanking()
    {
        return new Ranking(entries.Select(entry => entry.ToEntry()).ToList(), mine?.ToEntry());
    }
}

[Serializable]
public class RankingEntryDTO
{
    public int rank;
    public string nickname;
    public double power;

    public RankingEntry ToEntry()
    {
        return new RankingEntry(rank, nickname, power);
    }
}
