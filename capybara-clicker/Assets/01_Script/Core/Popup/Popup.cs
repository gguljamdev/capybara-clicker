using UnityEngine;

// PopupManager가 열고 닫는 모든 팝업의 부모 클래스
public abstract class Popup : MonoBehaviour
{
    // 지금 닫아도 되는지. 연출 중처럼 닫으면 안 되는 팝업이 재정의한다
    public virtual bool CanClose => true;

    public void Close()
    {
        PopupManager.Instance.Close(this);
    }
}
