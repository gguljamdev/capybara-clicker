// 저장을 얼마나 서둘러야 하는지
public enum SavePriority
{
    // 잦게 바뀌는 값. 변경이 멈출 때까지 기다렸다가 모아서 저장한다 (골드)
    Normal,

    // 잃으면 안 되는 값. 다음 프레임에 바로 저장한다 (젬, 룰렛, 출석)
    Immediate
}
