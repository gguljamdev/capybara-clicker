using UnityEngine;

// 공격할 수 있는 거리까지 카피바라에게 다가가는 이동 능력
[RequireComponent(typeof(StatContainer))]
public class MoveAbility : MonoBehaviour, IAbility
{
    // 카피바라의 어느 쪽에 설지 정하는 위치 차이
    [SerializeField] private Vector2 _targetOffset;
    [SerializeField] private SpriteRenderer _visual;

    private StatContainer _stats;

    private void Awake()
    {
        _stats = GetComponent<StatContainer>();
    }

    public bool IsInRange(Vector2 target)
    {
        float range = _stats.Get(StatId.AttackRange);
        Vector2 toGoal = target + _targetOffset - (Vector2)transform.position;
        return toGoal.sqrMagnitude <= range * range;
    }

    public void TickTowards(Vector2 target, float deltaTime)
    {
        // 1. 목표 자리로 한 걸음 옮긴다
        Vector2 current = transform.position;
        Vector2 goal = target + _targetOffset;
        Vector2 next = Vector2.MoveTowards(current, goal, _stats.Get(StatId.MoveSpeed) * deltaTime);
        transform.position = new Vector3(next.x, next.y, transform.position.z);

        // 2. 가는 방향을 바라본다
        if (!Mathf.Approximately(goal.x, current.x))
        {
            _visual.flipX = goal.x < current.x;
        }
    }
}
