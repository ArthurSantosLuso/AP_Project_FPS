using UnityEngine;
using UnityEngine.VFX;

public class IgnoreSlowMotion : MonoBehaviour
{
    private Animator[] _animators;
    private ParticleSystem[] _particles;
    private VisualEffect[] _effects;

    private void Awake()
    {
        _animators = GetComponentsInChildren<Animator>(true);
        _particles = GetComponentsInChildren<ParticleSystem>(true);
        _effects = GetComponentsInChildren<VisualEffect>(true);
    }

    private void OnEnable()
    {
        GameState.OnPauseChanged += Apply;
        Apply(GameState.IsPaused);
    }

    private void OnDisable() => GameState.OnPauseChanged -= Apply;

    private void Apply(bool paused)
    {
        foreach (var a in _animators)
            a.updateMode = paused ? AnimatorUpdateMode.Normal : AnimatorUpdateMode.UnscaledTime;

        foreach (var p in _particles)
        {
            var main = p.main;
            main.useUnscaledTime = !paused;
        }
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;

        foreach (var v in _effects)
            v.playRate = 1f / Time.timeScale;
    }
}