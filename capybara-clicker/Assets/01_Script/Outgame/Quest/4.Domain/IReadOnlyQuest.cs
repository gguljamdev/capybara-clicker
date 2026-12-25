// 퀘스트를 읽기만 하는 약속. UI는 이것으로 표시만 한다
public interface IReadOnlyQuest
{
    int Id { get; }
    string Name { get; }

    // 지금까지 채운 값 (목표를 넘지 않는다)
    double Progress { get; }

    double TargetValue { get; }
    Currency Reward { get; }

    // 목표를 채웠고 아직 받지 않았는지
    bool CanClaim { get; }

    // 보상을 이미 받았는지
    bool IsClaimed { get; }
}
