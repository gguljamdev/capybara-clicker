using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 잦은 저장 요청을 모아 한 번만 실행하는 스케줄러.
// 마지막 요청 뒤 delay초가 지나면 저장하고(디바운스), 요청이 계속되면 maxDelay초마다 한 번은 저장한다
public class SaveScheduler
{
    private readonly Func<UniTask> _saveAction;
    private readonly float _delaySeconds;
    private readonly float _maxDelaySeconds;

    private CancellationTokenSource _cancellation;

    // 아직 저장하지 않은 요청 가운데 첫 요청의 시각 (없으면 null)
    private double? _firstRequestTime;

    // 다음 프레임에 저장하기로 정해졌는지
    private bool _isUrgent;

    public SaveScheduler(Func<UniTask> saveAction, float delaySeconds, float maxDelaySeconds)
    {
        _saveAction = saveAction;
        _delaySeconds = delaySeconds;
        _maxDelaySeconds = maxDelaySeconds;
    }

    public void Request(SavePriority priority)
    {
        // 1. 이미 다음 프레임에 저장하기로 했으면 그 저장에 함께 실린다
        if (_isUrgent)
        {
            return;
        }

        // 2. 급한 값이거나 오래 미뤘으면 바로, 아니면 delay초 뒤로 다시 미룬다
        double now = Time.realtimeSinceStartupAsDouble;
        _firstRequestTime ??= now;
        _isUrgent = priority == SavePriority.Immediate || now - _firstRequestTime.Value >= _maxDelaySeconds;

        // 3. 앞서 잡아 둔 저장을 취소하고 새로 잡는다
        CancelPending();
        _cancellation = new CancellationTokenSource();
        SaveAfterAsync(_isUrgent ? 0f : _delaySeconds, _cancellation.Token).Forget();
    }

    // 미뤄 둔 저장이 있으면 기다리지 않고 지금 저장한다 (앱이 멈출 때)
    public void Flush()
    {
        if (_firstRequestTime == null)
        {
            return;
        }

        CancelPending();
        ClearRequests();
        _saveAction().Forget();
    }

    private async UniTaskVoid SaveAfterAsync(float seconds, CancellationToken token)
    {
        // 기다리는 동안 새 요청이 오면 취소된다. 0초여도 한 프레임은 기다려 같은 프레임의 변경을 함께 싣는다
        bool isCanceled = await UniTask
            .Delay(TimeSpan.FromSeconds(seconds), ignoreTimeScale: true, cancellationToken: token)
            .SuppressCancellationThrow();
        if (isCanceled)
        {
            return;
        }

        ClearRequests();
        await _saveAction();
    }

    private void CancelPending()
    {
        _cancellation?.Cancel();
        _cancellation?.Dispose();
        _cancellation = null;
    }

    private void ClearRequests()
    {
        _firstRequestTime = null;
        _isUrgent = false;
    }
}
