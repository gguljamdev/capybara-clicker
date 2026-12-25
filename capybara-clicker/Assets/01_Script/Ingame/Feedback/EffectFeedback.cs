using UnityEngine;

// 맞은 자리에 파티클 이펙트를 재생하는 연출
public class EffectFeedback : MonoBehaviour, IFeedback
{
    [Header("참조")]
    [SerializeField] private ParticleSystem _effectPrefab;

    public void Play(ClickInfo clickInfo)
    {
        // 프리팹이 비어 있으면 조용히 넘기지 않고 알린다
        if (_effectPrefab == null)
        {
            Debug.LogError("EffectFeedback: 파티클 이펙트 프리팹이 연결되지 않았습니다.", this);
            return;
        }

        EffectPlayer.Play(_effectPrefab, clickInfo.HitPosition);
    }
}
