using System;
using UnityEngine;

// 터치와 동료의 공격을 모두 받는 카피바라
public class Capybara : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    // 맞을 때마다 알린다 (카피바라는 누가 듣는지 모른다)
    public event Action<ClickInfo> OnHit;

    private void Awake()
    {
        // 자신과 자식에 붙은 연출 컴포넌트를 모두 찾아 캐싱한다
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void Hit(ClickInfo clickInfo)
    {
        // 1. 대미지만큼 골드를 올린다
        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, clickInfo.Damage));

        // 2. 붙어 있는 연출을 모두 재생한다
        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.Play(clickInfo);
        }

        // 3. 맞았음을 알린다
        OnHit?.Invoke(clickInfo);
    }
}
