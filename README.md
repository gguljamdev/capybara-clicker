# 카피바라 클리커

온천에 앉아 있는 카피바라를 터치해 골드를 모으고, 업그레이드와 동료로 성장하는 2D 클리커 게임입니다.
Unity 클라이언트와 Python API 서버를 함께 만들었습니다.

| 폴더 | 내용 |
| --- | --- |
| [capybara-clicker](capybara-clicker) | Unity 클라이언트 코드, 단위 테스트, AI 하네스 |
| [capybara-server](capybara-server) | API 서버 코드, 데이터베이스 테이블 |
| [.husky](.husky) | 커밋할 때 코딩 컨벤션과 커밋 메시지 규칙 검사 |

## 사용 기술

- **클라이언트**: Unity 6, C#, UniTask, DOTween, Lean Pool, UnityHFSM, Addressables
- **서버**: Python, FastAPI, Supabase
- **AI**: Claude Code

## 전체 구조

```
             인증 · 유저 데이터 · 랭킹 · 서버 시각
Unity 클라이언트 ───────────────────────▶ API 서버 ──▶ Supabase
        │                                              ▲
        └──────────────────────────────────────────────┘
                       기획 데이터 (읽기만)
```
