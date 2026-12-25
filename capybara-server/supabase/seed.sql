-- 기획 데이터의 처음 값. schema.sql 다음에 실행한다.

insert into upgrade_specs
    (type, name, description_format, cost_type, base_cost, cost_growth_rate, effect_per_level, max_level)
values
    ('ClickFlat', '귤 간식', '클릭 데미지 {0}', 'Gold', 10, 1.15, 1, 100),
    ('ClickPercent', '온천 힐링', '클릭 데미지 {0}%', 'Gold', 100, 1.2, 5, 50),
    ('AutoFlat', '오리 친구', '오리 친구 데미지 {0}', 'Gold', 50, 1.18, 1, 100),
    ('AutoPercent', '카피바라 모자', '오리 친구 데미지 {0}%', 'Gold', 200, 1.22, 5, 50),
    ('AllPercent', '황금 카피바라', '모든 데미지 {0}%', 'Gem', 10, 1.5, 10, 10);

insert into companion_specs
    (type, name, attack_name, base_cost, cost_per_level, base_damage, damage_per_level, max_level, attack_interval)
values
    ('Duck', '오리', '귤 투척', 0, 50, 1, 1, 100, 1),
    ('Crocodile', '악어', '근접 물기', 15, 15, 3, 2, 100, 1.5),
    ('Eagle', '독수리', '똥 투사체', 30, 30, 5, 3, 100, 2),
    ('Frog', '개구리', '혀 공격', 80, 80, 8, 5, 100, 1.2);

insert into attendance_rewards (day, type, amount)
values
    (1, 'Gold', 100),
    (2, 'Gold', 100),
    (3, 'Gem', 5),
    (4, 'Gold', 100),
    (5, 'Gold', 100),
    (6, 'Gem', 5),
    (7, 'Gem', 100);

insert into roulette_rates (slot, type, amount, weight)
values
    (0, 'Gem', 1, 35),
    (1, 'Gem', 2, 25),
    (2, 'Gem', 3, 18),
    (3, 'Gem', 5, 12),
    (4, 'Gem', 10, 7),
    (5, 'Gem', 30, 3);

insert into quest_specs
    (id, name, condition_type, target_upgrade_type, target_value, reward_type, reward_amount)
values
    (1, '첫 클릭', 'TotalClicks', null, 1, 'Gem', 10),
    (2, '클릭 입문', 'TotalClicks', null, 10, 'Gem', 20),
    (3, '클릭 숙련', 'TotalClicks', null, 100, 'Gem', 50),
    (4, '클릭 마스터', 'TotalClicks', null, 1000, 'Gem', 100),
    (5, '클릭 레전드', 'TotalClicks', null, 10000, 'Gem', 300),
    (6, '파워업 시작', 'UpgradeLevel', 'ClickFlat', 5, 'Gem', 30),
    (7, '파워업 중급', 'UpgradeLevel', 'ClickFlat', 10, 'Gem', 60),
    (8, '파워업 고급', 'UpgradeLevel', 'ClickFlat', 25, 'Gem', 150),
    (9, '자동화 시작', 'UpgradeLevel', 'AutoFlat', 1, 'Gem', 50),
    (10, '자동화 마스터', 'UpgradeLevel', 'AutoFlat', 10, 'Gem', 200),
    (11, '부자의 시작', 'TotalGoldEarned', null, 10000, 'Gem', 30),
    (12, '골드 수집가', 'TotalGoldEarned', null, 100000, 'Gem', 100),
    (13, '골드 재벌', 'TotalGoldEarned', null, 1000000, 'Gem', 300);
