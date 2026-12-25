-- Supabase의 SQL Editor에서 한 번 실행한다.

-- 유저 데이터: 유저마다 한 행. 재화, 업그레이드, 동료, 출석, 룰렛, 퀘스트 기록을 JSON 하나로 저장한다.
create table player_data (
    user_id uuid primary key references auth.users (id) on delete cascade,
    data jsonb not null default '{}'::jsonb
);

-- 랭킹: 서버가 유저 데이터를 저장할 때마다 전투력을 계산해 넣는다.
create table rankings (
    user_id uuid primary key references auth.users (id) on delete cascade,
    nickname text not null,
    power double precision not null
);

create index rankings_power_idx on rankings (power desc);

-- 기획 데이터: 게임이 시작할 때 읽는다. 값을 바꾸면 빌드하지 않아도 다음 접속부터 적용된다.
create table upgrade_specs (
    type text primary key,
    name text not null,
    description_format text not null,
    cost_type text not null,
    base_cost double precision not null,
    cost_growth_rate double precision not null,
    effect_per_level double precision not null,
    max_level integer not null
);

create table companion_specs (
    type text primary key,
    name text not null,
    attack_name text not null,
    base_cost double precision not null,
    cost_per_level double precision not null,
    base_damage double precision not null,
    damage_per_level double precision not null,
    max_level integer not null,
    attack_interval real not null
);

create table attendance_rewards (
    day integer primary key,
    type text not null,
    amount double precision not null
);

create table roulette_rates (
    slot integer primary key,
    type text not null,
    amount double precision not null,
    weight double precision not null
);

-- 조건이 업그레이드 레벨(UpgradeLevel)일 때만 target_upgrade_type을 채운다.
create table quest_specs (
    id integer primary key,
    name text not null,
    condition_type text not null,
    target_upgrade_type text,
    target_value double precision not null,
    reward_type text not null,
    reward_amount double precision not null
);

-- Supabase는 새 테이블을 API에 저절로 열지 않으므로, 읽고 쓸 권한을 테이블마다 연다.
grant select on upgrade_specs, companion_specs, attendance_rewards, roulette_rates, quest_specs to anon, authenticated;
grant select, insert, update on player_data to authenticated;
grant select, insert, update on rankings to service_role;

-- 게임에 든 공개 키로는 기획 데이터를 읽기만 할 수 있고, 유저 데이터는 로그인한 본인의 행만 다룰 수 있다.
-- rankings에는 정책을 두지 않는다. 비밀 키를 쓰는 서버만 읽고 쓸 수 있다.
alter table player_data enable row level security;
alter table rankings enable row level security;
alter table upgrade_specs enable row level security;
alter table companion_specs enable row level security;
alter table attendance_rewards enable row level security;
alter table roulette_rates enable row level security;
alter table quest_specs enable row level security;

create policy "본인의 유저 데이터만" on player_data
    for all to authenticated using (auth.uid() = user_id) with check (auth.uid() = user_id);
create policy "누구나 읽기" on upgrade_specs for select using (true);
create policy "누구나 읽기" on companion_specs for select using (true);
create policy "누구나 읽기" on attendance_rewards for select using (true);
create policy "누구나 읽기" on roulette_rates for select using (true);
create policy "누구나 읽기" on quest_specs for select using (true);
