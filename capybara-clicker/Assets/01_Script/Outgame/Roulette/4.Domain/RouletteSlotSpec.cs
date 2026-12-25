using System;
using UnityEngine;

// 룰렛 한 칸의 기획 값 (만든 뒤에는 읽기만 한다)
[Serializable]
public class RouletteSlotSpec
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;
    [SerializeField] private int _weight;

    public CurrencyType CurrencyType => _currencyType;

    // 보상 개수 (0 이하이면 당첨되지 않는다)
    public double Amount => _amount;

    // 당첨 가중치. 모든 칸의 합에 대한 비율이 확률이 된다 (0 이하이면 당첨되지 않는다)
    public int Weight => _weight;

    public RouletteSlotSpec(CurrencyType currencyType, double amount, int weight)
    {
        _currencyType = currencyType;
        _amount = amount;
        _weight = weight;
    }

    // JSON에서 되살릴 때 쓴다
    private RouletteSlotSpec()
    {
    }
}
