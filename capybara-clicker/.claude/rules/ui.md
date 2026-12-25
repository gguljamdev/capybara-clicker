---
paths:
  - "Assets/01_Script/UI/**"
---

## UI 규칙

### 프리팹

- 프리팹은 제목, 내용, 버튼 순서로 구성한다.
- 스크립트는 `UI_` MonoBehaviour로 만들고, 참조는 `[SerializeField]`로 연결한다. 코드로 UI를 새로 만들지 않는다.
- 값은 매니저 이벤트를 구독해 그린다. `Start`에서 구독하고 `OnDestroy`에서 해제한다.
- 게임 규칙을 직접 계산하지 않는다. 버튼 상태는 유스케이스의 `CanExecute`, 입력 검사는 도메인의 명세(`ISpecification<T>`)에 묻는다.

### 애니메이션

- 애니메이션은 DOTween을 활용한다.
- 오브젝트가 사라지면 남은 Tween을 끊는다.

### 팝업

- 팝업은 `Popup`을 상속하고, 프리팹에 어드레서블 라벨 `popup`을 붙인다.
- `PopupManager.Instance.Show<T>()`로 열고 `Close()`로 닫는다. 버튼에 팝업을 연결하지 않는다.
- 팝업이 열리면 뒤쪽 클릭을 막는다. 배경 이미지가 화면을 덮고 터치를 받게 한다.
- 연출 중처럼 닫으면 안 될 때는 `CanClose`를 재정의한다.
