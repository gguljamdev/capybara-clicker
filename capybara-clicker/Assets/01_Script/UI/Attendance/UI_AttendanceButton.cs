using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

// 누르면 출석 팝업을 열고, 게임에 들어왔을 때 받을 보상이 있으면 한 번 자동으로 여는 버튼
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;

    private void Start()
    {
        _button.onClick.AddListener(OpenPopup);
        OpenIfClaimableAsync().Forget();
    }

    private async UniTaskVoid OpenIfClaimableAsync()
    {
        if (!AccountManager.IsLoggedIn || !AttendanceManager.Instance.CanClaim)
        {
            return;
        }

        // 팝업 프리팹을 불러올 때까지 기다렸다가 연다
        await UniTask.WaitUntil(() => PopupManager.Instance.IsLoaded, cancellationToken: destroyCancellationToken);
        OpenPopup();
    }

    private void OpenPopup()
    {
        PopupManager.Instance.Show<UI_AttendancePopup>();
    }
}
