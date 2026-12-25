using System;
using Newtonsoft.Json;
using NUnit.Framework;

// 랭킹 한 줄의 규칙과, 서버 응답을 랭킹으로 바꾸는 일을 확인하는 테스트
public class RankingTests
{
    [Test]
    public void 순위와_닉네임과_전투력을_담는다()
    {
        RankingEntry entry = new RankingEntry(1, "카피바라#AAAA", 0);

        Assert.That(entry.Rank, Is.EqualTo(1));
        Assert.That(entry.Nickname, Is.EqualTo("카피바라#AAAA"));
        Assert.That(entry.Power, Is.Zero);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void 순위가_1보다_작으면_만들_수_없다(int rank)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new RankingEntry(rank, "카피바라", 1));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" ")]
    public void 닉네임이_비어_있으면_만들_수_없다(string nickname)
    {
        Assert.Throws<ArgumentException>(() => new RankingEntry(1, nickname, 1));
    }

    [TestCase(-1)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    public void 전투력이_0_이상인_유한수가_아니면_만들_수_없다(double power)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new RankingEntry(1, "카피바라", power));
    }

    [Test]
    public void 서버_응답을_순서_그대로_랭킹으로_바꾼다()
    {
        Ranking ranking = Parse(
            @"{""entries"":[{""nickname"":""A"",""power"":34.5,""rank"":1},{""nickname"":""B"",""power"":2,""rank"":2}],
               ""mine"":{""nickname"":""B"",""power"":2,""rank"":2}}");

        Assert.That(ranking.Entries, Is.EqualTo(new[] { new RankingEntry(1, "A", 34.5), new RankingEntry(2, "B", 2) }));
        Assert.That(ranking.Mine, Is.EqualTo(new RankingEntry(2, "B", 2)));
    }

    [Test]
    public void 저장한_기록이_없으면_내_순위도_없다()
    {
        Ranking ranking = Parse(@"{""entries"":[],""mine"":null}");

        Assert.That(ranking.Entries, Is.Empty);
        Assert.That(ranking.Mine, Is.Null);
    }

    private static Ranking Parse(string json)
    {
        return JsonConvert.DeserializeObject<RankingDTO>(json).ToRanking();
    }
}
