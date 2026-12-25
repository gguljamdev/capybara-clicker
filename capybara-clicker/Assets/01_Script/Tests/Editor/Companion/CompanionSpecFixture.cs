using System.Collections.Generic;

// 테스트에서 쓰는 동료 기획 값 (실제 게임과 같은 값)
public static class CompanionSpecFixture
{
    public static CompanionSpec Duck() => new CompanionSpec(CompanionType.Duck, "오리", "귤 투척", 0, 50, 1, 1, 100, 1f);
    public static CompanionSpec Crocodile() => new CompanionSpec(CompanionType.Crocodile, "악어", "근접 물기", 15, 15, 3, 2, 100, 1.5f);
    public static CompanionSpec Eagle() => new CompanionSpec(CompanionType.Eagle, "독수리", "똥 투사체", 30, 30, 5, 3, 100, 2f);
    public static CompanionSpec Frog() => new CompanionSpec(CompanionType.Frog, "개구리", "혀 공격", 80, 80, 8, 5, 100, 1.2f);
    public static List<CompanionSpec> All() => new List<CompanionSpec> { Duck(), Crocodile(), Eagle(), Frog() };
}
