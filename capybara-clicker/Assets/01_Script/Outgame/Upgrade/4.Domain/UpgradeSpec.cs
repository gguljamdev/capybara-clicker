using System;
using UnityEngine;

// 업그레이드 한 줄의 기획 값 (만든 뒤에는 읽기만 한다)
[Serializable]
public class UpgradeSpec
{
    [SerializeField] private UpgradeType _type;
    [SerializeField] private string _name;
    [SerializeField] private string _descriptionFormat;
    [SerializeField] private CurrencyType _costCurrencyType;
    [SerializeField] private double _baseCost;
    [SerializeField] private double _costGrowthRate;
    [SerializeField] private double _effectPerLevel;
    [SerializeField] private int _maxLevel;

    public UpgradeType Type => _type;
    public string Name => _name;

    // {0} 자리에 효과 값이 들어가는 설명
    public string DescriptionFormat => _descriptionFormat;
    public CurrencyType CostCurrencyType => _costCurrencyType;
    public double BaseCost => _baseCost;

    // 레벨이 하나 오를 때마다 비용에 곱하는 값
    public double CostGrowthRate => _costGrowthRate;
    public double EffectPerLevel => _effectPerLevel;
    public int MaxLevel => _maxLevel;

    public UpgradeSpec(
        UpgradeType type,
        string name,
        string descriptionFormat,
        CurrencyType costCurrencyType,
        double baseCost,
        double costGrowthRate,
        double effectPerLevel,
        int maxLevel)
    {
        _type = type;
        _name = name;
        _descriptionFormat = descriptionFormat;
        _costCurrencyType = costCurrencyType;
        _baseCost = baseCost;
        _costGrowthRate = costGrowthRate;
        _effectPerLevel = effectPerLevel;
        _maxLevel = maxLevel;
    }

    // JSON에서 되살릴 때 쓴다
    private UpgradeSpec()
    {
    }
}
