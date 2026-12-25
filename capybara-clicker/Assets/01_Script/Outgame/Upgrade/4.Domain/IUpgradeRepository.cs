// 업그레이드 레벨을 저장하고 불러오는 약속. 저장 방식은 구현체가 정한다
public interface IUpgradeRepository
{
    void Save(Upgrade upgrade);

    // 저장된 레벨을 읽는다 (없으면 0)
    int LoadLevel(UpgradeType type);
}
