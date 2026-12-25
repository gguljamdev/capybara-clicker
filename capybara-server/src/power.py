def calculate_power(player_data: dict, upgrade_specs: list[dict], companion_specs: list[dict]) -> float:
    """랭킹에 쓰는 전투력. 터치 파워와 동료들의 초당 공격력을 더하며, 게임의 UpgradeManager와 같은 식을 쓴다."""
    upgrades = player_data.get("upgrades", {})
    companions = player_data.get("companions", {})

    # 업그레이드 종류마다 지금 레벨의 효과를 구한다
    effects = {spec["type"]: spec["effect_per_level"] * get_level(upgrades, spec) for spec in upgrade_specs}
    all_rate = 1 + effects["AllPercent"] / 100
    click_rate = (1 + effects["ClickPercent"] / 100) * all_rate
    auto_rate = (1 + effects["AutoPercent"] / 100) * all_rate

    power = (1 + effects["ClickFlat"]) * click_rate
    for spec in companion_specs:
        # 기본 비용이 0인 동료(오리)는 처음부터 함께한다
        level = get_level(companions, spec, min_level=1 if spec["base_cost"] == 0 else 0)
        if level > 0:
            damage = spec["base_damage"] + spec["damage_per_level"] * (level - 1)
            power += (damage + effects["AutoFlat"]) * auto_rate / spec["attack_interval"]

    return power


def get_level(levels: dict, spec: dict, min_level: int = 0) -> int:
    # 저장된 레벨이 기획 범위를 벗어나면 범위 안으로 맞춘다
    return min(max(levels.get(spec["type"], 0), min_level), spec["max_level"])
