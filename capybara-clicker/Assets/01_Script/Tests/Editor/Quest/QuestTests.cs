using System;
using NUnit.Framework;

// 퀘스트 엔티티가 진행도와 보상 받기 규칙을 지키는지 확인하는 테스트
public class QuestTests
{
    [Test]
    public void 처음에는_진행도가_0이고_받을_수_없다()
    {
        Quest quest = CreateQuest();

        Assert.That(quest.Progress, Is.Zero);
        Assert.That(quest.CanClaim, Is.False);
        Assert.That(quest.IsClaimed, Is.False);
    }

    [TestCase(9, 9, false)]
    [TestCase(10, 10, true)]
    [TestCase(11, 10, true)]
    public void 목표를_채워야_받을_수_있고_진행도는_목표에서_멈춘다(double value, double progress, bool canClaim)
    {
        Quest quest = CreateQuest();

        Assert.That(quest.TryUpdateProgress(value), Is.True);
        Assert.That(quest.Progress, Is.EqualTo(progress));
        Assert.That(quest.CanClaim, Is.EqualTo(canClaim));
    }

    [TestCase(5)]
    [TestCase(4)]
    [TestCase(-1)]
    [TestCase(double.NaN)]
    public void 값이_늘지_않으면_진행도는_그대로다(double value)
    {
        Quest quest = CreateQuest();
        quest.TryUpdateProgress(5);

        Assert.That(quest.TryUpdateProgress(value), Is.False);
        Assert.That(quest.Progress, Is.EqualTo(5));
    }

    [Test]
    public void 목표를_채우기_전에는_받지_못한다()
    {
        Quest quest = CreateQuest();
        quest.TryUpdateProgress(9);

        Assert.That(quest.TryClaim(), Is.False);
        Assert.That(quest.IsClaimed, Is.False);
    }

    [Test]
    public void 보상은_한_번만_받는다()
    {
        Quest quest = CreateQuest();
        quest.TryUpdateProgress(10);

        Assert.That(quest.TryClaim(), Is.True);
        Assert.That(quest.IsClaimed, Is.True);
        Assert.That(quest.CanClaim, Is.False);
        Assert.That(quest.TryClaim(), Is.False);
    }

    [Test]
    public void 받은_기록으로_만들면_목표를_채워도_다시_받지_못한다()
    {
        Quest quest = new Quest(CreateSpec(), true);
        quest.TryUpdateProgress(10);

        Assert.That(quest.CanClaim, Is.False);
        Assert.That(quest.TryClaim(), Is.False);
    }

    [Test]
    public void 보상은_기획_값의_재화다()
    {
        Assert.That(CreateQuest().Reward, Is.EqualTo(new Currency(CurrencyType.Gem, 20)));
    }

    [Test]
    public void null_스펙을_거절한다()
    {
        Assert.Throws<ArgumentNullException>(() => new Quest(null, false));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void 번호가_1보다_작으면_만들_수_없다(int id)
    {
        Assert.Throws<ArgumentException>(() => new Quest(CreateSpec(id: id), false));
    }

    [TestCase("")]
    [TestCase(" ")]
    [TestCase(null)]
    public void 이름이_비어_있으면_만들_수_없다(string name)
    {
        Assert.Throws<ArgumentException>(() => new Quest(CreateSpec(name: name), false));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    public void 목표가_0보다_큰_유한한_값이_아니면_만들_수_없다(double targetValue)
    {
        Assert.Throws<ArgumentException>(() => new Quest(CreateSpec(targetValue: targetValue), false));
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(double.NaN)]
    public void 보상이_0보다_크지_않으면_만들_수_없다(double rewardAmount)
    {
        Assert.That(() => new Quest(CreateSpec(rewardAmount: rewardAmount), false), Throws.InstanceOf<ArgumentException>());
    }

    [TestCase(QuestConditionType.UpgradeLevel, null)]
    [TestCase(QuestConditionType.TotalClicks, UpgradeType.ClickFlat)]
    public void 조건과_대상_업그레이드가_맞지_않으면_만들_수_없다(QuestConditionType conditionType, UpgradeType? target)
    {
        Assert.Throws<ArgumentException>(() => new Quest(CreateSpec(conditionType: conditionType, target: target), false));
    }

    private static Quest CreateQuest()
    {
        return new Quest(CreateSpec(), false);
    }

    // 카피바라를 10번 터치하면 젬 20개를 주는 퀘스트
    private static QuestSpec CreateSpec(
        int id = 2,
        string name = "클릭 입문",
        QuestConditionType conditionType = QuestConditionType.TotalClicks,
        UpgradeType? target = null,
        double targetValue = 10,
        double rewardAmount = 20)
    {
        return new QuestSpec(id, name, conditionType, target, targetValue, CurrencyType.Gem, rewardAmount);
    }
}
