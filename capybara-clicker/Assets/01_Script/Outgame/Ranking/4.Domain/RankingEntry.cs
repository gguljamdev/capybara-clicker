using System;

// 랭킹 한 줄(순위, 닉네임, 전투력)을 나타내는 값 객체
public readonly struct RankingEntry
{
    public int Rank { get; }
    public string Nickname { get; }
    public double Power { get; }

    public RankingEntry(int rank, string nickname, double power)
    {
        // 순위는 1위부터다
        if (rank < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(rank), $"순위는 1 이상이어야 합니다: {rank}");
        }

        if (string.IsNullOrWhiteSpace(nickname))
        {
            throw new ArgumentException("닉네임은 비어 있을 수 없습니다.", nameof(nickname));
        }

        // 전투력은 0 이상인 유한수여야 한다 (NaN도 막는다)
        if (!(power >= 0d) || double.IsInfinity(power))
        {
            throw new ArgumentOutOfRangeException(nameof(power), $"전투력은 0 이상인 유한수여야 합니다: {power}");
        }

        Rank = rank;
        Nickname = nickname;
        Power = power;
    }
}
