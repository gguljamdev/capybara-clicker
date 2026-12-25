using System;

// 재화 잔액을 들고, 더하고 쓰는 일을 한 곳에서 맡는 매니저
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];

    // 잔액을 저장하고 불러오는 저장소 (어디에 저장하는지는 몰라도 된다)
    private ICurrencyRepository _repository;

    // 재화가 바뀌면 알린다 (매니저는 누가 듣는지 모른다)
    public event Action OnCurrencyChanged;

    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스이거나 로그인하지 않았으면 더 진행하지 않는다
        if (Instance != this || !AccountManager.EnsureLoggedIn())
        {
            return;
        }

        // 저장된 잔액을 재화마다 불러온다
        _repository = PlayerDataManager.Instance.CurrencyRepository;
        for (int i = 0; i < _balances.Length; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    public Currency Get(CurrencyType type)
    {
        return _balances[(int)type];
    }

    public void Add(Currency amount)
    {
        // 0이면 바뀔 것이 없다 (음수는 Currency가 만들 때 막는다)
        if (amount.IsZero)
        {
            return;
        }

        ChangeBalance(Get(amount.Type) + amount);
    }

    public bool TrySpend(Currency cost)
    {
        // 잔액이 모자라면 쓰지 않는다
        if (Get(cost.Type) < cost)
        {
            return false;
        }

        ChangeBalance(Get(cost.Type) - cost);
        return true;
    }

    private void ChangeBalance(Currency balance)
    {
        // 바꾸고, 저장하고, 알린다
        _balances[(int)balance.Type] = balance;
        _repository.Save(balance);
        OnCurrencyChanged?.Invoke();
    }
}
