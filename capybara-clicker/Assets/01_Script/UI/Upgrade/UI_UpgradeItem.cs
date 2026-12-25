using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 업그레이드 한 줄. 이름, 레벨, 효과, 비용을 보여 주고 누르면 구매한다
public class UI_UpgradeItem : MonoBehaviour
{
    [SerializeField] private UpgradeType _upgradeType;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private readonly PurchaseUpgradeUseCase _purchaseUpgradeUseCase = new PurchaseUpgradeUseCase();

    private void Start()
    {
        if (!AccountManager.IsLoggedIn)
        {
            return;
        }

        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        // 레벨이 오르거나 재화가 바뀌면 다시 그린다
        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.OnUpgradeChanged -= OnUpgradeChanged;
        }

        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    private void OnBuyButtonClicked()
    {
        // 성공하면 이벤트로 화면이 다시 그려진다
        _purchaseUpgradeUseCase.Execute(_upgradeType);
    }

    private void OnUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        if (upgrade.Type == _upgradeType)
        {
            Refresh();
        }
    }

    private void Refresh()
    {
        IReadOnlyUpgrade upgrade = UpgradeManager.Instance.Get(_upgradeType);
        _nameText.text = upgrade.Spec.Name;
        _levelText.text = $"Lv.{upgrade.Level}";
        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect.ToFormattedString());
        _costText.text = upgrade.IsMaxLevel ? "MAX" : upgrade.Cost.ToFormattedString();
        _buyButton.interactable = _purchaseUpgradeUseCase.CanExecute(_upgradeType);
    }
}
