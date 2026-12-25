using UnityEngine;

// 파티클 이펙트를 풀에서 꺼내 재생하고, 재생이 끝나면 돌려보내는 정적 클래스
public static class EffectPlayer
{
    public static void Play(ParticleSystem prefab, Vector3 position)
    {
        // 1. 풀에서 꺼내 이전 재생 흔적 없이 처음부터 재생한다
        ParticleSystem effect = ObjectFactory.Create(prefab, position);
        effect.Clear();
        effect.Play();

        // 2. 마지막 입자가 사라질 즈음 풀로 돌려보낸다
        ParticleSystem.MainModule main = effect.main;
        ObjectFactory.Release(effect, main.duration + main.startLifetime.constantMax);
    }
}
