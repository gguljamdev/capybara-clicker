from dataclasses import dataclass
from datetime import datetime, timedelta, timezone

from fastapi import BackgroundTasks, Depends, FastAPI, HTTPException
from fastapi.security import HTTPAuthorizationCredentials, HTTPBearer
from pydantic import BaseModel
from pydantic_settings import BaseSettings, SettingsConfigDict
from supabase import Client, create_client
from supabase_auth.errors import AuthApiError

from src.power import calculate_power

# 하루가 바뀌는 기준이 되는 한국 시간
KST = timezone(timedelta(hours=9))

# 랭킹에서 보여 주는 인원
RANKING_SIZE = 20


# .env나 환경 변수에서 읽는 설정
class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_file=".env")

    supabase_url: str
    supabase_publishable_key: str
    supabase_secret_key: str


# 가입과 로그인 요청의 본문
class AccountRequest(BaseModel):
    email: str
    password: str


# 토큰으로 확인한 유저
@dataclass
class CurrentUser:
    id: str
    token: str


settings = Settings()
app = FastAPI(title="Capybara Server")

# 요청 헤더의 "Authorization: Bearer <토큰>"을 읽는다
bearer_scheme = HTTPBearer()


def make_supabase_client(token: str | None = None) -> Client:
    client = create_client(settings.supabase_url, settings.supabase_publishable_key)

    # 유저의 토큰으로 접속하면 Supabase의 RLS 정책이 본인의 행만 내준다
    if token is not None:
        client.postgrest.auth(token)

    return client


def make_admin_client() -> Client:
    # 비밀 키는 RLS를 거치지 않는다. 모든 유저의 기록이 필요한 랭킹에만 쓴다
    return create_client(settings.supabase_url, settings.supabase_secret_key)


def get_current_user(credentials: HTTPAuthorizationCredentials = Depends(bearer_scheme)) -> CurrentUser:
    """토큰을 검사해 누구의 요청인지 알아낸다. 유저 데이터를 다루는 API는 모두 이 검사를 거친다."""
    try:
        result = make_supabase_client().auth.get_user(credentials.credentials)
    except AuthApiError:
        raise HTTPException(status_code=401, detail="로그인이 필요합니다.")

    return CurrentUser(id=result.user.id, token=credentials.credentials)


@app.get("/")
def root():
    return "카피바라 서버 출동 준비 완료!"


# ---------- 인증 ----------


@app.post("/auth/register")
def register(body: AccountRequest):
    try:
        result = make_supabase_client().auth.sign_up({"email": body.email, "password": body.password})
    except AuthApiError as error:
        if error.code == "user_already_exists":
            raise HTTPException(status_code=400, detail="이미 가입한 이메일입니다.")
        raise

    return {"email": body.email, "access_token": result.session.access_token}


@app.post("/auth/login")
def login(body: AccountRequest):
    try:
        result = make_supabase_client().auth.sign_in_with_password({"email": body.email, "password": body.password})
    except AuthApiError:
        # 이메일과 비밀번호 가운데 무엇이 틀렸는지 알려 주지 않는다
        raise HTTPException(status_code=401, detail="이메일 또는 비밀번호가 올바르지 않습니다.")

    return {"email": body.email, "access_token": result.session.access_token}


# ---------- 유저 데이터 ----------


@app.get("/player")
def get_player(user: CurrentUser = Depends(get_current_user)):
    result = make_supabase_client(user.token).table("player_data").select("data").eq("user_id", user.id).execute()

    # 저장한 적이 없는 유저는 빈 객체로 시작한다
    return result.data[0]["data"] if result.data else {}


@app.post("/player")
def save_player(
    player_data: dict,
    background_tasks: BackgroundTasks,
    user: CurrentUser = Depends(get_current_user),
):
    # 유저의 행이 있으면 고치고, 없으면 새로 만든다
    make_supabase_client(user.token).table("player_data").upsert(
        {"user_id": user.id, "data": player_data},
        on_conflict="user_id",
    ).execute()

    # 랭킹은 응답을 보낸 뒤에 반영한다. 반영하지 못해도 저장 결과에는 영향이 없다
    background_tasks.add_task(update_ranking, user, player_data)

    return player_data


# ---------- 랭킹 ----------


def update_ranking(user: CurrentUser, player_data: dict) -> None:
    # 게임이 보낸 점수를 받지 않고, 저장한 레벨과 기획 데이터로 서버가 전투력을 계산한다
    db = make_supabase_client(user.token)
    power = calculate_power(
        player_data,
        upgrade_specs=db.table("upgrade_specs").select("*").execute().data,
        companion_specs=db.table("companion_specs").select("*").execute().data,
    )

    # 이메일이 다른 유저에게 보이지 않도록 유저 ID로 닉네임을 만든다
    nickname = f"카피바라#{user.id[:4].upper()}"
    make_admin_client().table("rankings").upsert(
        {"user_id": user.id, "nickname": nickname, "power": power},
        on_conflict="user_id",
    ).execute()


@app.get("/ranking")
def get_ranking(user: CurrentUser = Depends(get_current_user)):
    db = make_admin_client()
    top = db.table("rankings").select("nickname, power").order("power", desc=True).limit(RANKING_SIZE).execute().data
    mine = db.table("rankings").select("nickname, power").eq("user_id", user.id).execute().data

    # 나보다 전투력이 높은 유저 수에 1을 더하면 내 순위다
    if mine:
        higher = db.table("rankings").select("user_id", count="exact").gt("power", mine[0]["power"]).limit(1).execute()
        mine[0]["rank"] = higher.count + 1

    # 상위권도 같은 방식으로 세어, 전투력이 같으면 순위도 같다
    for entry in top:
        entry["rank"] = sum(other["power"] > entry["power"] for other in top) + 1

    # 저장한 적이 없는 유저는 순위가 없다
    return {"entries": top, "mine": mine[0] if mine else None}


# ---------- 서버 시각 ----------


@app.get("/time")
def get_time():
    # 기기 날짜를 바꿔 출석 보상을 여러 번 받지 못하도록, 게임은 이 시각으로 하루를 판정한다
    return {"now": datetime.now(KST)}
