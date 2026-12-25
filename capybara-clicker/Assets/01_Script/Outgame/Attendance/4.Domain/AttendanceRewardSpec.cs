using System;
using UnityEngine;

// 출석 보상 한 줄의 기획 값 (만든 뒤에는 읽기만 한다)
[Serializable]
public class AttendanceRewardSpec : IAttendanceRewardData
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    public CurrencyType CurrencyType => _currencyType;
    public double Amount => _amount;
}
