# 카피바라 클리커 · API 서버

인증, 유저 데이터, 랭킹, 서버 시각을 맡는 FastAPI 서버입니다. 코드는 [src/main.py](src/main.py)에 있고, 랭킹에 쓰는 전투력 계산은 [src/power.py](src/power.py)에 있습니다.

| API | 하는 일 | 토큰 |
| --- | --- | --- |
| `POST /auth/register` | 회원가입 | |
| `POST /auth/login` | 로그인하고 토큰 받기 | |
| `GET /player` | 유저 데이터 불러오기 | 필요 |
| `POST /player` | 유저 데이터 저장하기 | 필요 |
| `GET /ranking` | 전투력 상위 20명과 내 순위 | 필요 |
| `GET /time` | 서버 시각 (출석과 룰렛의 날짜 판정) | |

## 실행 방법

1. Supabase 프로젝트를 만들고 SQL Editor에서 [schema.sql](supabase/schema.sql), [seed.sql](supabase/seed.sql)을 차례로 실행합니다. **Authentication**에서 이메일 확인(Confirm email)은 끕니다.
2. `.env.example`을 `.env`로 복사하고 프로젝트 주소, 공개 키, 비밀 키를 넣습니다. 비밀 키는 서버의 `.env`에만 둡니다.
3. 서버를 켭니다.

```bash
uv sync
uv run uvicorn src.main:app --reload
```

`http://127.0.0.1:8000/docs`에서 API를 바로 호출해 볼 수 있습니다.
