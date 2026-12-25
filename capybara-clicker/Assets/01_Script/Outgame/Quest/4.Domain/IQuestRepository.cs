// 퀘스트가 세는 누적 기록과 보상을 받은 퀘스트를 저장하고 불러오는 약속
public interface IQuestRepository
{
    // 지금까지 터치한 횟수와 카피바라를 때려 얻은 골드를 저장한다
    void SaveTotals(long totalClicks, double totalGoldEarned);

    long LoadTotalClicks();

    double LoadTotalGoldEarned();

    // 보상을 받은 퀘스트로 저장한다
    void SaveClaimed(int questId);

    // 보상을 받은 퀘스트인지 읽는다
    bool LoadClaimed(int questId);
}
