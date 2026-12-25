using System;
using NUnit.Framework;

// 동료의 상태 머신이 대기 · 이동 · 공격을 알맞은 때에 바꾸는지 확인하는 테스트
public class CompanionHfsmTests
{
    [Test]
    public void 대상이_없으면_대기_상태에_머문다()
    {
        Assert.Throws<ArgumentNullException>(() => new CompanionHfsm(null));
        var actor = new FakeCompanionActor { RejectTargetQueries = true };
        var machine = new CompanionHfsm(actor);
        Assert.That(machine.Current, Is.EqualTo(CompanionHfsmStateId.Idle));
        for (int i = 0; i < 5; i++) machine.Tick(0.1f);
        Assert.That(actor.Calls, Is.EqualTo(new[] { "MovingOff" }));
    }

    [Test]
    public void 멀면_다가가고_닿으면_공격한다()
    {
        var actor = new FakeCompanionActor { HasTarget = true };
        var machine = new CompanionHfsm(actor);
        actor.Calls.Clear();
        machine.Tick(0.123f);
        Assert.That(machine.Current, Is.EqualTo(CompanionHfsmStateId.Moving));
        Assert.That(actor.Calls, Is.EqualTo(new[] { "MovingOn", "Move" }));
        Assert.That(actor.MoveTimes, Is.EqualTo(new[] { 0.123f }));
        actor.Calls.Clear();
        actor.InRange = true;
        machine.Tick(0.5f);
        Assert.That(machine.Current, Is.EqualTo(CompanionHfsmStateId.Attacking));
        Assert.That(actor.Calls, Is.EqualTo(new[] { "MovingOff", "Attack" }));
    }

    [Test]
    public void 이동_중에_거리_안에_들면_다음_틱에_공격한다()
    {
        var actor = new FakeCompanionActor { HasTarget = true };
        actor.OnMove = () => actor.InRange = true;
        var machine = new CompanionHfsm(actor);
        machine.Tick(0.1f);
        Assert.That(machine.Current, Is.EqualTo(CompanionHfsmStateId.Moving));
        Assert.That(actor.Calls, Does.Not.Contain("Attack"));
        machine.Tick(0.1f);
        Assert.That(machine.Current, Is.EqualTo(CompanionHfsmStateId.Attacking));
        Assert.That(actor.Calls[^1], Is.EqualTo("Attack"));
    }

    [Test]
    public void 거리를_벗어나면_공격하지_않고_바로_따라간다()
    {
        var actor = new FakeCompanionActor { HasTarget = true, InRange = true };
        var machine = new CompanionHfsm(actor);
        actor.Calls.Clear();
        machine.Tick(0.1f);
        Assert.That(actor.Calls, Is.EqualTo(new[] { "Attack" }));
        actor.Calls.Clear();
        actor.InRange = false;
        machine.Tick(0.2f);
        Assert.That(machine.Current, Is.EqualTo(CompanionHfsmStateId.Moving));
        Assert.That(actor.Calls, Is.EqualTo(new[] { "MovingOn", "Move" }));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void 대상이_사라지면_어느_상태에서든_대기로_돌아간다(bool startsInRange)
    {
        var actor = new FakeCompanionActor { HasTarget = true, InRange = startsInRange };
        var machine = new CompanionHfsm(actor);
        machine.Tick(0.1f);
        actor.Calls.Clear();
        actor.HasTarget = false;
        actor.RejectTargetQueries = true;
        machine.Tick(0.1f);
        Assert.That(machine.Current, Is.EqualTo(CompanionHfsmStateId.Idle));
        Assert.That(actor.Calls, Has.All.EqualTo("MovingOff"));
        actor.Calls.Clear();
        machine.Tick(0.1f);
        Assert.That(actor.Calls, Is.Empty);
    }

    [Test]
    public void 움직이지_않는_동료는_거리를_보지_않고_공격_간격만_지킨다()
    {
        var actor = new FakeCompanionActor { HasTarget = true, CanMove = false, Ready = false };
        var machine = new CompanionHfsm(actor);
        actor.Calls.Clear();
        for (int i = 0; i < 5; i++) machine.Tick(100f);
        Assert.That(machine.Current, Is.EqualTo(CompanionHfsmStateId.Attacking));
        Assert.That(actor.Calls, Is.Empty);
        actor.Ready = true;
        machine.Tick(100f);
        Assert.That(actor.Calls, Is.EqualTo(new[] { "Attack" }));
        actor.Ready = false;
        machine.Tick(100f);
        Assert.That(actor.Calls.Count, Is.EqualTo(1));
    }

    [Test]
    public void 이동_능력이_없어지면_멈추고_공격한다()
    {
        var actor = new FakeCompanionActor { HasTarget = true };
        var machine = new CompanionHfsm(actor);
        machine.Tick(0.1f);
        actor.Calls.Clear();
        actor.CanMove = false;
        machine.Tick(0.1f);
        Assert.That(machine.Current, Is.EqualTo(CompanionHfsmStateId.Attacking));
        Assert.That(actor.Calls, Is.EqualTo(new[] { "MovingOff", "Attack" }));
    }
}
