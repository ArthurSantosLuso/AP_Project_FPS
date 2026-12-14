using System.Threading;
using UnityEngine;

public class SlowMotion : MonoBehaviour
{
    public static SlowMotion Instance { get; private set; }

    [SerializeField, Range(0.05f, 1f)] private float slowScale = 0.3f;
    [SerializeField, Min(0.1f)] private float duration = 3f;

    private float _defaultFixedDelta;
    private float _timer;

    private void Awake()
    {
        Instance = this;
        _defaultFixedDelta = Time.fixedDeltaTime;
    }

    private void Update()
    {
        if (GameState.IsPaused || _timer <= 0f) return;

        _timer -= Time.unscaledDeltaTime;
        if (_timer <= 0f) End();
    }

    public void Begin()
    {
        _timer = duration;
        SetScale(slowScale);
    }

    public void End()
    {
        _timer = 0f;
        SetScale(1f);
    }

    private void SetScale(float scale)
    {
        GameState.SetGameplayTimeScale(scale);
        Time.fixedDeltaTime = _defaultFixedDelta * scale; 
    }

    private void OnDestroy() => End();
}
