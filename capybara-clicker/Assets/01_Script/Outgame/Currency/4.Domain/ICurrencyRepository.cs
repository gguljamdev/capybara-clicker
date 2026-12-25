// 재화 잔액을 저장하고 불러오는 약속. 저장 방식은 구현체가 정한다
public interface ICurrencyRepository
{
    void Save(Currency balance);
    Currency Load(CurrencyType type);
}
