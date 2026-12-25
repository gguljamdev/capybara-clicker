using System;
using UnityEngine;

// 동료 한 종류의 기획 값 (만든 뒤에는 읽기만 한다)
[Serializable]
public class CompanionSpec
{
    [SerializeField] private CompanionType _type;
    [SerializeField] private string _name;
    [SerializeField] private string _attackName;
    [SerializeField] private double _baseCost;
    [SerializeField] private double _costPerLevel;
    [SerializeField] private double _baseDamage;
    [SerializeField] private double _damagePerLevel;
    [SerializeField] private int _maxLevel;
    [SerializeField] private float _attackInterval;

    public CompanionType Type => _type;
    public string Name => _name;
    public string AttackName => _attackName;
    public double BaseCost => _baseCost;
    public double CostPerLevel => _costPerLevel;
    public double BaseDamage => _baseDamage;
    public double DamagePerLevel => _damagePerLevel;
    public int MaxLevel => _maxLevel;
    public float AttackInterval => _attackInterval;

    public CompanionSpec(
        CompanionType type,
        string name,
        string attackName,
        double baseCost,
        double costPerLevel,
        double baseDamage,
        double damagePerLevel,
        int maxLevel,
        float attackInterval)
    {
        _type = type;
        _name = name;
        _attackName = attackName;
        _baseCost = baseCost;
        _costPerLevel = costPerLevel;
        _baseDamage = baseDamage;
        _damagePerLevel = damagePerLevel;
        _maxLevel = maxLevel;
        _attackInterval = attackInterval;
    }

    // JSON에서 되살릴 때 쓴다
    private CompanionSpec()
    {
    }
}
