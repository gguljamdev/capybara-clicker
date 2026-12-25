using System;
using System.Collections.Generic;
using UnityEngine;

// 업그레이드 다섯 종류를 들고, 레벨 올리기와 파워 계산을 맡는 매니저
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();

    // 레벨을 저장하고 불러오는 저장소 (어디에 저장하는지는 몰라도 된다)
    private IUpgradeRepository _repository;

    // 업그레이드 레벨이 오르면 알린다 (매니저는 누가 듣는지 모른다)
    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    // 두 파워의 계산식을 바꾸면 랭킹을 계산하는 서버의 power.py도 함께 고친다
    // 터치 파워 = (1 + 귤 간식) × (1 + 온천 힐링%) × (1 + 황금 카피바라%)
    public double ClickPower =>
        (1 + EffectOf(UpgradeType.ClickFlat)) * RateOf(UpgradeType.ClickPercent) * RateOf(UpgradeType.AllPercent);

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스이거나 로그인하지 않았으면 더 진행하지 않는다
        if (Instance != this || !AccountManager.EnsureLoggedIn())
        {
            return;
        }

        // 기획 테이블의 줄마다 저장된 레벨로 업그레이드를 만든다 (같은 종류가 두 번 있으면 Add가 예외로 알린다)
        _repository = PlayerDataManager.Instance.UpgradeRepository;
        foreach (UpgradeSpec spec in GameSpecManager.Instance.UpgradeSpecs)
        {
            // 기획에서 최대 레벨을 낮췄을 수 있으므로 저장된 레벨을 범위 안으로 맞춘다
            int level = Mathf.Clamp(_repository.LoadLevel(spec.Type), 0, spec.MaxLevel);
            _upgrades.Add(spec.Type, new Upgrade(spec, level));
        }

        // 빠진 종류가 있으면 파워를 계산할 수 없으므로 바로 알린다
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            if (!_upgrades.ContainsKey(type))
            {
                throw new InvalidOperationException($"업그레이드 기획 테이블에 빠진 종류가 있습니다: {type}");
            }
        }
    }

    // 동료 파워 = (동료의 공격력 + 오리 친구) × (1 + 카피바라 모자%) × (1 + 황금 카피바라%)
    public double GetAutoPower(double baseDamage)
    {
        return (baseDamage + EffectOf(UpgradeType.AutoFlat)) * RateOf(UpgradeType.AutoPercent) * RateOf(UpgradeType.AllPercent);
    }

    public IReadOnlyUpgrade Get(UpgradeType type)
    {
        return _upgrades[type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 최대 레벨이면 올리지 않는다
        Upgrade upgrade = _upgrades[type];
        if (!upgrade.TryLevelUp())
        {
            return false;
        }

        // 바뀐 레벨을 저장하고 알린다
        _repository.Save(upgrade);
        OnUpgradeChanged?.Invoke(upgrade);
        return true;
    }

    // 고정값으로 더하는 효과
    private double EffectOf(UpgradeType type)
    {
        return _upgrades[type].Effect;
    }

    // 퍼센트 효과를 곱할 배율로 바꾼 값 (30% → 1.3)
    private double RateOf(UpgradeType type)
    {
        return 1 + _upgrades[type].Effect / 100;
    }
}
