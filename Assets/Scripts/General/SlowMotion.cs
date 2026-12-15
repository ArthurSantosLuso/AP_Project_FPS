using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.Rendering;

public class SlowMotion : MonoBehaviour
{
    public static SlowMotion Instance { get; private set; }

    [SerializeField, Range(0.05f, 1f)] private float slowScale = 0.3f;
    [SerializeField, Min(0.1f)] private float duration = 3f;

    [Header("Volume")]
    [SerializeField] private Volume slowMotionVolume;
    [SerializeField]
    private AnimationCurve animationCurve = new AnimationCurve(
        new Keyframe(0f, 0f),
        new Keyframe(0.1f, 1f),
        new Keyframe(0.8f, 1f),
        new Keyframe(1f, 0f));

    private float _defaultFixedDelta;
    private float _timer;

    private void Awake()
    {
        Instance = this;
        _defaultFixedDelta = Time.fixedDeltaTime;
        SetVolumeWeight(0);
    }

    private void Update()
    {
        if (GameState.IsPaused || _timer <= 0f) return;

        _timer -= Time.unscaledDeltaTime;
        if (_timer <= 0f)
        {
            End();
            return;
        }

        float normalizedtime = 1f - (_timer / duration);
        SetVolumeWeight(animationCurve.Evaluate(normalizedtime));
    }

    public void Begin()
    {
        _timer = duration;
        SetScale(slowScale);
        SetVolumeWeight(animationCurve.Evaluate(0f));
    }

    public void End()
    {
        _timer = 0f;
        SetScale(1f);
        SetVolumeWeight(0);
    }

    private void SetScale(float scale)
    {
        GameState.SetGameplayTimeScale(scale);
        Time.fixedDeltaTime = _defaultFixedDelta * scale;
    }

    private void SetVolumeWeight(float weight)
    {
        if (slowMotionVolume == null) return;

        slowMotionVolume.weight = Mathf.Clamp01(weight);
    }

    private void OnDestroy() => End();
}
