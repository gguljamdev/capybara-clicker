---
paths:
  - "Assets/01_Script/Ingame/**"
---

## 인게임 구조

공격 한 번이 골드와 연출로 이어지는 흐름이다. 코드는 `Assets/01_Script/Ingame`에 둔다.

```
Clicker(터치) ──────┐                              ┌─ CurrencyManager.Add(골드)
                    ├─ Hit(ClickInfo) ─▶ Capybara ─┼─ IFeedback.Play(ClickInfo) × 연출 수
AttackAbility(동료) ┘                              └─ OnHit 이벤트 ─▶ QuestProgressTracker
```

### 카피바라와 연출

- 대미지는 모두 `Capybara.Hit(ClickInfo)`을 거친다. 골드를 다른 곳에서 직접 올리지 않는다.
- `ClickInfo`는 대미지·맞은 위치·`ClickType`을 담은 읽기 전용 구조체다. 연출에는 이것 하나만 넘긴다.
- `Capybara`에 연출 코드를 직접 넣지 않는다.
- 새 연출은 `IFeedback`을 구현한 컴포넌트로 만들어 `Capybara` 자식에 붙인다(`add-feedback` Skill).
- 이미 있는 연출 코드는 고치지 않는다.
- 공격을 세거나 기록하는 기능은 `Capybara`에 넣지 않고 `OnHit`을 구독한다(예: `QuestProgressTracker`).

### 동료

- 동료마다 다른 행동은 능력(`IAbility`) 컴포넌트로 만들어 프리팹에 붙인다. `CompanionType`으로 갈라지는 `if`·`switch`를 쓰지 않는다.
- `CompanionController`는 붙어 있는 능력을 조합하고, 대기·이동·공격의 전환은 `CompanionHfsm`에 맡긴다.
- 상태 머신은 `ICompanionActor`만 안다. 테스트에서는 가짜 동료를 끼운다.

### 공통

- 골드·파워 같은 저장 데이터는 인게임에 두지 않고 아웃게임 매니저를 읽고 부르기만 한다.
- 자주 만들고 없애는 프리팹(대미지 숫자, 이펙트, 투사체)은 `Instantiate`·`Destroy` 대신 `ObjectFactory`로 꺼내고 돌려보낸다.
- 연출은 DOTween을 쓰고, 다시 쓰는 오브젝트는 `OnDisable`이나 재생 직전에 이전 Tween을 끊는다.
