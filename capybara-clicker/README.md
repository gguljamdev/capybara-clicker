# 카피바라 클리커 · 클라이언트

Unity 6(`6000.3.22f1`)로 만든 클라이언트 코드입니다.

## 폴더

| 폴더 | 내용 |
| --- | --- |
| `Assets/01_Script/Ingame` | 터치 공격, 타격 연출, 동료 |
| `Assets/01_Script/Outgame` | 재화, 업그레이드, 동료, 출석, 룰렛, 퀘스트, 랭킹, 계정 |
| `Assets/01_Script/UI` | 화면과 팝업 |
| `Assets/01_Script/Core` | 서버 통신, 저장 예약, 서버 시각, 팝업 관리, 오브젝트 풀 |
| `Assets/01_Script/Tests` | 단위 테스트 278개 |
| `Tools/Lint` | 커밋할 때 코딩 컨벤션을 검사하는 프로젝트 |
| `docs/roulette` | 룰렛을 만들 때 쓴 기획서, 구조 결정, 태스크 |

## AI 하네스

| 단계 | 파일 | 하는 일 |
| --- | --- | --- |
| 기획 | [feature-planner](.claude/skills/feature-planner/SKILL.md) | 기획서 → 구조 결정 → 태스크 순서로 문서를 만드는 Skill |
| 구현 | [CLAUDE.md](CLAUDE.md) | 범위, 용어, 코딩 규칙 |
| | [.editorconfig](.editorconfig) | 이름 규칙, 들여쓰기 같은 코딩 컨벤션 |
| | [ingame.md](.claude/rules/ingame.md) · [outgame.md](.claude/rules/outgame.md) · [ui.md](.claude/rules/ui.md) | 폴더마다 지킬 구조 |
| | [add-feedback](.claude/skills/add-feedback/SKILL.md) | 새 타격 연출을 추가하는 Skill |
| | [.mcp.json](.mcp.json) | Unity 에디터 연결 (Unity CLI MCP) |
| 검증 | [domain-tests.sh](.claude/hooks/domain-tests.sh) | 게임 규칙을 고치면 단위 테스트를 실행하는 훅 |
| | [task-reviewer](.claude/agents/task-reviewer.md) | 완료 조건을 검토하는 서브에이전트 |
| | [Husky](../.husky) | 커밋할 때 코딩 컨벤션과 커밋 메시지 규칙 검사 |

## 아웃게임의 다섯 계층

```
UI ─▶ UseCase ─▶ Manager ─▶ Domain ◀─ Repository
```

기능마다 같은 계층으로 나눴습니다. 게임 규칙은 `Domain`에 있고, 저장하는 방법은 `Repository`만 압니다.

## 먼저 볼 만한 코드

| 주제 | 코드 |
| --- | --- |
| 인터페이스로 만든 타격 연출 | [Capybara.cs](Assets/01_Script/Ingame/Capybara/Capybara.cs) · [Feedback](Assets/01_Script/Ingame/Feedback) |
| 업그레이드 구매 | [PurchaseUpgradeUseCase.cs](Assets/01_Script/Outgame/Upgrade/2.UseCase/PurchaseUpgradeUseCase.cs) · [Upgrade.cs](Assets/01_Script/Outgame/Upgrade/4.Domain/Upgrade.cs) |
| 옵저버 패턴으로 이은 퀘스트 | [QuestProgressTracker.cs](Assets/01_Script/Ingame/Quest/QuestProgressTracker.cs) · [QuestManager.cs](Assets/01_Script/Outgame/Quest/3.Manager/QuestManager.cs) · [Quest.cs](Assets/01_Script/Outgame/Quest/4.Domain/Quest.cs) |
| 서버 저장 요청 줄이기 (디바운스) | [SaveScheduler.cs](Assets/01_Script/Core/Save/SaveScheduler.cs) · [ServerPlayerDataRepository.cs](Assets/01_Script/Outgame/PlayerData/ServerPlayerDataRepository.cs) |
| 서버가 계산하는 랭킹 | [ServerRankingRepository.cs](Assets/01_Script/Outgame/Ranking/5.Repository/ServerRankingRepository.cs) · [UI_RankingPopup.cs](Assets/01_Script/UI/Ranking/UI_RankingPopup.cs) · [서버의 main.py](../capybara-server/src/main.py) |
| 로그인부터 게임 시작까지 (`async`/`await`) | [UI_Login.cs](Assets/01_Script/UI/Login/UI_Login.cs) |
| 입력 규칙 (명세 패턴) | [PasswordSpecification.cs](Assets/01_Script/Outgame/Account/4.Domain/PasswordSpecification.cs) |
| Supabase의 기획 데이터 | [GameSpecManager.cs](Assets/01_Script/Outgame/GameSpec/GameSpecManager.cs) |
| 동료의 능력 조합과 FSM | [CompanionController.cs](Assets/01_Script/Ingame/Companion/CompanionController.cs) · [CompanionHfsm.cs](Assets/01_Script/Ingame/Companion/State/CompanionHfsm.cs) |
| 팝업 관리 (Addressables) | [PopupManager.cs](Assets/01_Script/Core/Popup/PopupManager.cs) |
