// 카피바라가 맞았을 때 재생할 연출의 약속. 구현한 컴포넌트를 카피바라에 붙이면 함께 재생된다
public interface IFeedback
{
    void Play(ClickInfo clickInfo);
}
