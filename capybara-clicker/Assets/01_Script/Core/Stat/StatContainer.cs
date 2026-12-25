using System;
using System.Collections.Generic;
using UnityEngine;

// 이동 속도, 공격 간격 같은 수치를 종류별로 들고 있는 컴포넌트
public class StatContainer : MonoBehaviour
{
    [Serializable]
    private struct StatEntry
    {
        public StatId Id;
        public float Value;
    }

    [SerializeField] private StatEntry[] _entries = Array.Empty<StatEntry>();

    private Dictionary<StatId, float> _values;

    // Inspector에서 넣은 값을 처음 쓸 때 한 번 딕셔너리로 옮긴다
    private Dictionary<StatId, float> Values => _values ??= CreateValues();

    public float Get(StatId id)
    {
        if (Values.TryGetValue(id, out float value))
        {
            return value;
        }

        throw new InvalidOperationException($"{name}에 없는 수치입니다: {id}");
    }

    public void Set(StatId id, float value)
    {
        Values[id] = value;
    }

    private Dictionary<StatId, float> CreateValues()
    {
        Dictionary<StatId, float> values = new Dictionary<StatId, float>();
        foreach (StatEntry entry in _entries)
        {
            values.Add(entry.Id, entry.Value);
        }

        return values;
    }
}
