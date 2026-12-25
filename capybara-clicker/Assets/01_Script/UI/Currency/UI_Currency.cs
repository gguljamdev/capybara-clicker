using System;
using TMPro;
using UnityEngine;

// 재화가 바뀔 때마다 골드와 젬 숫자를 갱신하는 HUD. 연출이 끝날 때까지 일부 금액의 표시를 늦출 수 있다
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    // 재화마다 표시를 늦추고 있는 금액 (실제 잔액에서 이만큼 빼고 보여 준다)
    private readonly double[] _heldAmounts = new double[(int)CurrencyType.Count];

    private void Start()
    {
        if (!AccountManager.IsLoggedIn)
        {
            return;
        }

        CurrencyManager.Instance.OnCurrencyChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    // 이미 지급된 금액을 ReleaseDisplay를 부를 때까지 숫자에서 빼고 보여 준다
    public void HoldDisplay(Currency amount)
    {
        _heldAmounts[(int)amount.Type] += amount.Amount;
        Refresh();
    }

    // 늦춰 둔 금액을 다시 더해 보여 준다
    public void ReleaseDisplay(Currency amount)
    {
        int index = (int)amount.Type;
        _heldAmounts[index] = Math.Max(0, _heldAmounts[index] - amount.Amount);
        Refresh();
    }

    private void Refresh()
    {
        // 씬을 내리는 중이면 매니저가 먼저 사라졌을 수 있다
        if (CurrencyManager.Instance == null)
        {
            return;
        }

        _goldText.text = GetDisplayed(CurrencyType.Gold).ToFormattedString();
        _gemText.text = GetDisplayed(CurrencyType.Gem).ToFormattedString();
    }

    private Currency GetDisplayed(CurrencyType type)
    {
        return CurrencyManager.Instance.Get(type) - new Currency(type, _heldAmounts[(int)type]);
    }
}
