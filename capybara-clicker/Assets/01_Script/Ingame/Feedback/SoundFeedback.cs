using UnityEngine;

// 같은 효과음이 단조롭지 않게 높낮이를 조금씩 바꿔 재생하는 효과음 연출
[RequireComponent(typeof(AudioSource))]
public class SoundFeedback : MonoBehaviour, IFeedback
{
    [Header("음 높낮이")]
    [SerializeField] private float _minPitch = 0.9f;
    [SerializeField] private float _maxPitch = 1.1f;

    private AudioSource _audioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void Play(ClickInfo clickInfo)
    {
        _audioSource.pitch = Random.Range(_minPitch, _maxPitch);
        _audioSource.PlayOneShot(_audioSource.clip);
    }
}
