using System;
using System.Collections.Generic;
using System.Globalization;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 유저 데이터를 한 번에 불러와 들고 있다가, 바뀐 값을 모아 서버에 저장하는 저장소
public class ServerPlayerDataRepository :
    ICurrencyRepository, IUpgradeRepository, ICompanionRepository,
    IAttendanceRepository, IRouletteRepository, IQuestRepository
{
    // 마지막 변경 뒤 2초 동안 조용하면 저장하고, 변경이 계속되면 10초마다 저장한다
    private const float SaveDelaySeconds = 2f;
    private const float MaxSaveDelaySeconds = 10f;

    private const string DateFormat = "yyyy-MM-dd";

    private readonly string _token;
    private readonly SaveScheduler _scheduler;

    private PlayerData _data = new PlayerData();

    public ServerPlayerDataRepository(string token)
    {
        _token = token;
        _scheduler = new SaveScheduler(SaveAsync, SaveDelaySeconds, MaxSaveDelaySeconds);
    }

    public async UniTask LoadAsync()
    {
        ServerResponse response = await ServerApi.GetAsync("/player", _token);
        if (!response.IsSuccess)
        {
            throw new InvalidOperationException($"유저 데이터를 불러오지 못했습니다. (상태 코드: {response.StatusCode})");
        }

        // 저장한 적이 없는 계정은 빈 객체 {}가 와서 처음 값 그대로 시작한다
        _data = JsonConvert.DeserializeObject<PlayerData>(response.Body);
    }

    // 미뤄 둔 저장이 있으면 지금 보낸다
    public void Flush()
    {
        _scheduler.Flush();
    }

    // ---------- 재화 ----------

    public void Save(Currency balance)
    {
        _data.currencies[balance.Type] = balance.Amount;

        // 골드는 공격할 때마다 바뀌므로 모아서, 젬은 유료 재화가 될 수 있으므로 바로 저장한다
        _scheduler.Request(balance.Type == CurrencyType.Gold ? SavePriority.Normal : SavePriority.Immediate);
    }

    public Currency Load(CurrencyType type)
    {
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    // ---------- 업그레이드 ----------

    public void Save(Upgrade upgrade)
    {
        _data.upgrades[upgrade.Type] = upgrade.Level;
        _scheduler.Request(SavePriority.Immediate);
    }

    public int LoadLevel(UpgradeType type)
    {
        return _data.upgrades.GetValueOrDefault(type);
    }

    // ---------- 동료 ----------

    public void Save(Companion companion)
    {
        _data.companions[companion.Type] = companion.Level;
        _scheduler.Request(SavePriority.Immediate);
    }

    public int LoadLevel(CompanionType type)
    {
        return _data.companions.GetValueOrDefault(type);
    }

    // ---------- 출석 ----------

    public void Save(IReadOnlyAttendance attendance)
    {
        _data.attendance.claimedCount = attendance.ClaimedCount;
        _data.attendance.lastClaimDate = ToText(attendance.LastClaimDate);
        _scheduler.Request(SavePriority.Immediate);
    }

    public int LoadClaimedCount()
    {
        return _data.attendance.claimedCount;
    }

    public DateTime? LoadLastClaimDate()
    {
        return ToDate(_data.attendance.lastClaimDate);
    }

    // ---------- 룰렛 ----------

    public void Save(IReadOnlyRoulette roulette)
    {
        // 다시 접속해 결과를 되돌리지 못하도록 바로 저장한다
        _data.roulette.usedCount = roulette.UsedCount;
        _data.roulette.lastSpinDate = ToText(roulette.LastSpinDate);
        _scheduler.Request(SavePriority.Immediate);
    }

    public int LoadUsedCount()
    {
        return _data.roulette.usedCount;
    }

    public DateTime? LoadLastSpinDate()
    {
        return ToDate(_data.roulette.lastSpinDate);
    }

    // ---------- 퀘스트 ----------

    public void SaveTotals(long totalClicks, double totalGoldEarned)
    {
        // 공격할 때마다 바뀌므로 골드와 함께 모아서 저장한다
        _data.quest.totalClicks = totalClicks;
        _data.quest.totalGoldEarned = totalGoldEarned;
        _scheduler.Request(SavePriority.Normal);
    }

    public long LoadTotalClicks()
    {
        return _data.quest.totalClicks;
    }

    public double LoadTotalGoldEarned()
    {
        return _data.quest.totalGoldEarned;
    }

    public void SaveClaimed(int questId)
    {
        _data.quest.claimedIds.Add(questId);
        _scheduler.Request(SavePriority.Immediate);
    }

    public bool LoadClaimed(int questId)
    {
        return _data.quest.claimedIds.Contains(questId);
    }

    // ---------- 서버로 보내기 ----------

    private async UniTask SaveAsync()
    {
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync("/player", json, _token);

        // 실패해도 값은 _data에 남아 있어 다음 저장 때 함께 간다
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"유저 데이터를 저장하지 못했습니다. (상태 코드: {response.StatusCode})");
        }
    }

    private static string ToText(DateTime? date)
    {
        return date?.ToString(DateFormat, CultureInfo.InvariantCulture);
    }

    // 기록이 없거나 해석할 수 없으면 null을 돌려준다
    private static DateTime? ToDate(string text)
    {
        bool isParsed = DateTime.TryParseExact(
            text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date);
        return isParsed ? date : null;
    }
}
