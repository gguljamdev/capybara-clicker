using System;
using System.Collections.Generic;
using UnityEngine;

// 동료들을 들고, 해금과 레벨 올리기를 맡는 매니저
public class CompanionManager : SingletonBehaviour<CompanionManager>
{
    private readonly Dictionary<CompanionType, Companion> _companions = new Dictionary<CompanionType, Companion>();

    // 레벨을 저장하고 불러오는 저장소 (어디에 저장하는지는 몰라도 된다)
    private ICompanionRepository _repository;

    // 해금하거나 레벨이 오르면 알린다 (매니저는 누가 듣는지 모른다)
    public event Action<IReadOnlyCompanion> OnCompanionChanged;

    // 새로 해금했을 때만 알린다
    public event Action<IReadOnlyCompanion> OnCompanionUnlocked;

    public IReadOnlyCollection<IReadOnlyCompanion> Companions => _companions.Values;

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스이거나 로그인하지 않았으면 더 진행하지 않는다
        if (Instance != this || !AccountManager.EnsureLoggedIn())
        {
            return;
        }

        // 기획 테이블의 줄마다 저장된 레벨로 동료를 만든다 (같은 종류가 두 번 있으면 Add가 예외로 알린다)
        _repository = PlayerDataManager.Instance.CompanionRepository;
        foreach (CompanionSpec spec in GameSpecManager.Instance.CompanionSpecs)
        {
            // 기본 비용이 0인 동료(오리)는 처음부터 함께한다
            int minLevel = spec.BaseCost == 0 ? 1 : 0;
            int level = Mathf.Clamp(_repository.LoadLevel(spec.Type), minLevel, spec.MaxLevel);
            _companions.Add(spec.Type, new Companion(spec, level));
        }
    }

    public IReadOnlyCompanion Get(CompanionType type)
    {
        return _companions[type];
    }

    public bool TryUnlock(CompanionType type)
    {
        Companion companion = _companions[type];
        if (!companion.TryUnlock())
        {
            return false;
        }

        _repository.Save(companion);
        OnCompanionUnlocked?.Invoke(companion);
        OnCompanionChanged?.Invoke(companion);
        return true;
    }

    public bool TryLevelUp(CompanionType type)
    {
        Companion companion = _companions[type];
        if (!companion.TryLevelUp())
        {
            return false;
        }

        _repository.Save(companion);
        OnCompanionChanged?.Invoke(companion);
        return true;
    }
}
