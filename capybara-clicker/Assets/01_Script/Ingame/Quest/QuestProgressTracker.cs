using System;
using UnityEngine;

// 카피바라와 업그레이드의 변화를 듣고 퀘스트 매니저에 전하는 컴포넌트.
// 카피바라와 업그레이드는 퀘스트가 있는지 모른다
public class QuestProgressTracker : MonoBehaviour
{
    [SerializeField] private Capybara _capybara;

    private void Start()
    {
        if (!AccountManager.IsLoggedIn)
        {
            return;
        }

        _capybara.OnHit += OnCapybaraHit;
        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;

        // 이미 올려 둔 레벨을 한 번 반영한다
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            OnUpgradeChanged(UpgradeManager.Instance.Get(type));
        }
    }

    private void OnDestroy()
    {
        if (_capybara != null)
        {
            _capybara.OnHit -= OnCapybaraHit;
        }

        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.OnUpgradeChanged -= OnUpgradeChanged;
        }
    }

    private void OnCapybaraHit(ClickInfo clickInfo)
    {
        // 동료의 공격은 터치 횟수로 세지 않는다
        if (clickInfo.ClickType == ClickType.Manual)
        {
            QuestManager.Instance.RecordClick();
        }

        QuestManager.Instance.RecordGoldEarned(clickInfo.Damage);
    }

    private void OnUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        QuestManager.Instance.RecordUpgradeLevel(upgrade.Type, upgrade.Level);
    }
}
