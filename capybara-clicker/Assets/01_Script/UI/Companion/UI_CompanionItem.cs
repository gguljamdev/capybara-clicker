using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 동료 한 줄. 이름, 레벨, 공격력, 비용을 보여 주고 누르면 해금하거나 레벨을 올린다
public class UI_CompanionItem : MonoBehaviour
{
    [SerializeField] private CompanionType _companionType;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _detailText;
    [SerializeField] private TextMeshProUGUI _actionText;
    [SerializeField] private Button _actionButton;
    [SerializeField] private GameObject _lockOverlay;

    private readonly UnlockCompanionUseCase _unlockCompanionUseCase = new UnlockCompanionUseCase();
    private readonly LevelUpCompanionUseCase _levelUpCompanionUseCase = new LevelUpCompanionUseCase();

    private void Start()
    {
        if (!AccountManager.IsLoggedIn)
        {
            return;
        }

        _actionButton.onClick.AddListener(OnActionButtonClicked);

        // 공격력은 업그레이드에도 영향을 받으므로 세 이벤트를 모두 듣는다
        CompanionManager.Instance.OnCompanionChanged += OnCompanionChanged;
        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (CompanionManager.Instance != null)
        {
            CompanionManager.Instance.OnCompanionChanged -= OnCompanionChanged;
        }

        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.OnUpgradeChanged -= OnUpgradeChanged;
        }

        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    private void OnActionButtonClicked()
    {
        // 성공하면 이벤트로 화면이 다시 그려진다
        if (CompanionManager.Instance.Get(_companionType).IsUnlocked)
        {
            _levelUpCompanionUseCase.Execute(_companionType);
        }
        else
        {
            _unlockCompanionUseCase.Execute(_companionType);
        }
    }

    private void OnCompanionChanged(IReadOnlyCompanion companion)
    {
        if (companion.Type == _companionType)
        {
            Refresh();
        }
    }

    private void OnUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        Refresh();
    }

    private void Refresh()
    {
        IReadOnlyCompanion companion = CompanionManager.Instance.Get(_companionType);
        _nameText.text = companion.Name;
        _lockOverlay.SetActive(!companion.IsUnlocked);

        if (companion.IsUnlocked)
        {
            double power = UpgradeManager.Instance.GetAutoPower(companion.Damage);
            _levelText.text = $"Lv.{companion.Level}";
            _detailText.text = $"{companion.AttackName} · 데미지 {power.ToFormattedString()}";
            _actionText.text = companion.IsMaxLevel ? "MAX" : $"{companion.Cost} 레벨업";
            _actionButton.interactable = _levelUpCompanionUseCase.CanExecute(_companionType);
        }
        else
        {
            _levelText.text = string.Empty;
            _detailText.text = companion.AttackName;
            _actionText.text = $"{companion.Cost} 해금";
            _actionButton.interactable = _unlockCompanionUseCase.CanExecute(_companionType);
        }
    }
}
