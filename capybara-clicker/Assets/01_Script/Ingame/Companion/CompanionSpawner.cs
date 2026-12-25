using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

// 해금한 동료를 정해진 자리에 놓고, 새로 해금하면 등장 연출과 함께 놓는 스포너
public class CompanionSpawner : MonoBehaviour
{
    [Serializable]
    private struct CompanionSlot
    {
        public CompanionController Prefab;
        public Transform Point;
    }

    [SerializeField] private CompanionSlot[] _slots;
    [SerializeField] private Capybara _target;

    [Header("등장 연출")]
    [SerializeField] private ParticleSystem _appearEffect;
    [SerializeField] private float _appearDuration = 0.35f;

    private void Start()
    {
        if (!AccountManager.IsLoggedIn)
        {
            return;
        }

        // 1. 이미 해금한 동료를 놓는다
        foreach (IReadOnlyCompanion companion in CompanionManager.Instance.Companions)
        {
            if (companion.IsUnlocked)
            {
                Spawn(companion);
            }
        }

        // 2. 앞으로 해금하는 동료는 이벤트로 듣는다
        CompanionManager.Instance.OnCompanionUnlocked += OnCompanionUnlocked;
    }

    private void OnDestroy()
    {
        if (CompanionManager.Instance != null)
        {
            CompanionManager.Instance.OnCompanionUnlocked -= OnCompanionUnlocked;
        }
    }

    private void OnCompanionUnlocked(IReadOnlyCompanion companion)
    {
        PlayAppear(Spawn(companion).transform);
    }

    private CompanionController Spawn(IReadOnlyCompanion companion)
    {
        CompanionSlot slot = FindSlot(companion.Type);
        CompanionController controller = Instantiate(slot.Prefab, slot.Point.position, Quaternion.identity, transform);

        // 업그레이드나 레벨이 올라도 다시 알려 줄 필요가 없도록, 파워는 공격할 때마다 계산하게 넘긴다
        controller.Bind(_target, () => UpgradeManager.Instance.GetAutoPower(companion.Damage), companion.AttackInterval);
        return controller;
    }

    private CompanionSlot FindSlot(CompanionType type)
    {
        foreach (CompanionSlot slot in _slots)
        {
            if (slot.Prefab.Type == type)
            {
                return slot;
            }
        }

        throw new InvalidOperationException($"놓을 자리가 없는 동료입니다: {type}");
    }

    private void PlayAppear(Transform body)
    {
        // 작은 크기에서 튀어나오며 이펙트를 함께 재생한다
        Vector3 size = body.localScale;
        body.localScale = Vector3.zero;
        body.DOScale(size, _appearDuration).SetEase(Ease.OutBack).SetLink(body.gameObject);
        EffectPlayer.Play(_appearEffect, body.position);
    }
}
