// 동료 레벨을 저장하고 불러오는 약속. 저장 방식은 구현체가 정한다
public interface ICompanionRepository
{
    void Save(Companion companion);

    // 저장된 레벨을 읽는다 (해금하지 않았으면 0)
    int LoadLevel(CompanionType type);
}
