using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// 터치한 자리에 카피바라가 있으면 때리는 클리커
public class Clicker : MonoBehaviour
{
    private Camera _camera;

    private void Awake()
    {
        _camera = Camera.main;
    }

    private void Update()
    {
        HandleClick();
    }

    private void HandleClick()
    {
        // 1. 손을 뗀 프레임에만 처리한다
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasReleasedThisFrame)
        {
            return;
        }

        // 2. UI(팝업, 버튼) 위를 눌렀으면 뒤의 카피바라를 때리지 않는다
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        // 3. 화면 좌표를 월드 좌표로 바꿔 그 자리의 콜라이더를 찾는다
        Vector2 worldPosition = _camera.ScreenToWorldPoint(pointer.position.ReadValue());
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);

        // 4. 카피바라면 클릭 정보를 넘겨 때린다
        if (hitCollider != null && hitCollider.TryGetComponent(out Capybara capybara))
        {
            capybara.Hit(new ClickInfo(UpgradeManager.Instance.ClickPower, worldPosition, ClickType.Manual));
        }
    }
}
