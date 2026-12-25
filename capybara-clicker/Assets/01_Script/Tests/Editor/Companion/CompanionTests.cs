using System;
using System.Reflection;
using NUnit.Framework;

// 동료 엔티티가 해금 · 비용 · 레벨 규칙을 지키는지 확인하는 테스트
public class CompanionTests
{
    [Test]
    public void 잠김과_해금_레벨업_경계를_지킨다()
    {
        var companion = new Companion(CompanionSpecFixture.Crocodile(), 0);
        Assert.That(companion.IsUnlocked, Is.False);
        Assert.That(companion.Damage, Is.Zero);
        Assert.That(companion.NextDamage, Is.EqualTo(3));
        Assert.That(companion.TryLevelUp(), Is.False);
        Assert.That(companion.TryUnlock(), Is.True);
        Assert.That(companion.Level, Is.EqualTo(1));
        Assert.That(companion.Damage, Is.EqualTo(3));
        Assert.That(companion.TryUnlock(), Is.False);
        Assert.That(companion.TryLevelUp(), Is.True);
        Assert.That(companion.Damage, Is.EqualTo(5));
        Assert.That(companion.NextDamage, Is.EqualTo(7));
    }

    [TestCase(CompanionType.Duck, 1, 50)]
    [TestCase(CompanionType.Duck, 2, 100)]
    [TestCase(CompanionType.Duck, 3, 150)]
    [TestCase(CompanionType.Crocodile, 0, 15)]
    [TestCase(CompanionType.Crocodile, 1, 30)]
    [TestCase(CompanionType.Crocodile, 2, 45)]
    [TestCase(CompanionType.Eagle, 0, 30)]
    [TestCase(CompanionType.Eagle, 1, 60)]
    [TestCase(CompanionType.Eagle, 2, 90)]
    [TestCase(CompanionType.Frog, 0, 80)]
    [TestCase(CompanionType.Frog, 1, 160)]
    [TestCase(CompanionType.Frog, 2, 240)]
    public void 비용은_기획표의_젬_가격이다(CompanionType type, int level, double cost)
    {
        var companion = new Companion(CompanionSpecFixture.All()[(int)type], level);
        Assert.That(companion.Cost.Type, Is.EqualTo(CurrencyType.Gem));
        Assert.That(companion.Cost.Amount, Is.EqualTo(cost));
    }

    [Test]
    public void 마지막_레벨업_뒤에는_더_오르지_않는다()
    {
        var companion = new Companion(CompanionSpecFixture.Crocodile(), 99);
        Assert.That(companion.TryLevelUp(), Is.True);
        Assert.That(companion.IsMaxLevel, Is.True);
        Assert.That(companion.Damage, Is.EqualTo(201));
        Assert.That(companion.NextDamage, Is.EqualTo(201));
        Assert.That(companion.TryLevelUp(), Is.False);
        Assert.That(companion.Level, Is.EqualTo(100));
    }

    [TestCase(-1)]
    [TestCase(101)]
    public void 저장_레벨_범위를_검사한다(int level) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Companion(CompanionSpecFixture.Duck(), level));

    [Test]
    public void null_스펙을_거절한다() => Assert.Throws<ArgumentNullException>(() => new Companion(null, 0));

    [TestCase("_name", "")]
    [TestCase("_attackName", " ")]
    [TestCase("_baseCost", -1d)]
    [TestCase("_baseCost", double.NaN)]
    [TestCase("_baseCost", double.PositiveInfinity)]
    [TestCase("_costPerLevel", 0d)]
    [TestCase("_costPerLevel", double.NaN)]
    [TestCase("_costPerLevel", double.PositiveInfinity)]
    [TestCase("_baseDamage", 0d)]
    [TestCase("_baseDamage", double.NaN)]
    [TestCase("_baseDamage", double.PositiveInfinity)]
    [TestCase("_damagePerLevel", -1d)]
    [TestCase("_damagePerLevel", double.NaN)]
    [TestCase("_damagePerLevel", double.PositiveInfinity)]
    [TestCase("_attackInterval", 0f)]
    [TestCase("_attackInterval", float.NaN)]
    [TestCase("_attackInterval", float.PositiveInfinity)]
    [TestCase("_maxLevel", 0)]
    [TestCase("_type", (CompanionType)999)]
    public void 스펙은_값을_담고_동료_생성자가_잘못된_값을_거절한다(string field, object value)
    {
        CompanionSpec spec = CompanionSpecFixture.Duck();
        typeof(CompanionSpec).GetField(field, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(spec, value);
        Assert.Throws<ArgumentException>(() => new Companion(spec, 0));
    }
}
