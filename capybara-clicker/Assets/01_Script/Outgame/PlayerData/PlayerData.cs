using System;
using System.Collections.Generic;

// 서버와 주고받는 유저 데이터 (필드 이름은 JSON 키와 같다)
[Serializable]
public class PlayerData
{
    // 재화와 업그레이드 · 동료 레벨
    public Dictionary<CurrencyType, double> currencies = new();
    public Dictionary<UpgradeType, int> upgrades = new();
    public Dictionary<CompanionType, int> companions = new();

    // 출석: 받은 칸 수와 마지막으로 받은 날짜
    public AttendanceData attendance = new();

    // 룰렛: 쓴 횟수와 마지막으로 돌린 날짜
    public RouletteData roulette = new();

    // 퀘스트: 조건이 보는 누적 기록과 보상을 받은 퀘스트
    public QuestData quest = new();
}

[Serializable]
public class AttendanceData
{
    public int claimedCount;

    // yyyy-MM-dd. 한 번도 받지 않았으면 null
    public string lastClaimDate;
}

[Serializable]
public class RouletteData
{
    public int usedCount;

    // yyyy-MM-dd. 한 번도 돌리지 않았으면 null
    public string lastSpinDate;
}

[Serializable]
public class QuestData
{
    public long totalClicks;
    public double totalGoldEarned;

    // 보상을 받은 퀘스트의 번호
    public List<int> claimedIds = new();
}
