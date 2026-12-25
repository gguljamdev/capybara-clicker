using System;
using UnityEngine;

// 같은 오브젝트에 붙은 능력을 모아 두고 타입으로 찾아 주는 컴포넌트
public class AbilityContainer : MonoBehaviour
{
    private IAbility[] _abilities;

    // 꼭 있어야 하는 능력을 찾는다 (없으면 예외)
    public T Get<T>() where T : class, IAbility
    {
        if (TryGet(out T ability))
        {
            return ability;
        }

        throw new InvalidOperationException($"{name}에 없는 능력입니다: {typeof(T).Name}");
    }

    // 없을 수도 있는 능력을 찾는다
    public bool TryGet<T>(out T ability) where T : class, IAbility
    {
        // 처음 찾을 때 한 번만 모은다 (다른 컴포넌트의 Awake가 먼저 불러도 된다)
        _abilities ??= GetComponents<IAbility>();

        foreach (IAbility candidate in _abilities)
        {
            if (candidate is T found)
            {
                ability = found;
                return true;
            }
        }

        ability = null;
        return false;
    }
}
