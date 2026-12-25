using UnityEngine;
using UnityEngine.UI;

// 누르면 룰렛 팝업을 여는 버튼
public class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private Button _button;

    private void Start()
    {
        _button.onClick.AddListener(OpenPopup);
    }

    private void OpenPopup()
    {
        PopupManager.Instance.Show<UI_RoulettePopup>();
    }
}
