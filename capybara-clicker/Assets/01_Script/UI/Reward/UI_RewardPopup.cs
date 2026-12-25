using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 받은 보상을 보여 주는 팝업. 보상을 받은 팝업 위에 쌓인다
public class UI_RewardPopup : Popup
{
    [SerializeField] private RectTransform _card;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private Image _icon;
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private float _openDuration = 0.35f;

    private void Awake()
    {
        _closeButton.onClick.AddListener(Close);
    }

    private void Start()
    {
        // 카드가 작은 크기에서 튀어나온다
        _card.DOScale(0.6f, _openDuration).From().SetEase(Ease.OutBack);
    }

    private void OnDestroy()
    {
        _card.DOKill();
    }

    public void Bind(string title, Currency reward)
    {
        bool isGold = reward.Type == CurrencyType.Gold;
        _titleText.text = title;
        _icon.sprite = isGold ? _goldIcon : _gemIcon;
        _amountText.text = $"+{reward.ToFormattedString()} {(isGold ? "골드" : "젬")}";
    }
}
