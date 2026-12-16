using UnityEngine;

// Listens to ParryAbility and plays all parry visuals/feel.
public class ParryFeedback : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ParryAbility _parryAbility;
    [SerializeField] private Animator _weaponAnimator;
    [SerializeField] private ParticleSystem _impactFramePrefab;
    [SerializeField] private GameObject _impactSparkPrefab;
    [SerializeField] private ParryPowerTransfer _powerTransfer;
    [Space]
    [Header("Feel")]
    [SerializeField] private float _effectLifetime = 1.5f;
    [SerializeField] private float _sparkScale = 0.4f;
    [SerializeField] private float _hitStopDuration = 0.16f;
    [SerializeField] private float _shakeTrauma = 0.5f;

    private static readonly int ParryHash = Animator.StringToHash("Parry");
    private static readonly int AbsorbHash = Animator.StringToHash("Absorb");

    private void OnEnable()
    {
        _parryAbility.OnParryStarted += HandleParryStarted;
        _parryAbility.OnParrySuccess += HandleParrySuccess;
    }

    private void OnDisable()
    {
        _parryAbility.OnParryStarted -= HandleParryStarted;
        _parryAbility.OnParrySuccess -= HandleParrySuccess;
    }

    private void HandleParryStarted()
    {
        _weaponAnimator.SetTrigger(ParryHash);
    }

    private void HandleParrySuccess(Parryable parryable)
    {
        _weaponAnimator.SetTrigger(AbsorbHash);

        Vector3 impactPoint = parryable.transform.position;
        SpawnUnscaled(_impactFramePrefab.gameObject, impactPoint, 1f);
        SpawnUnscaled(_impactSparkPrefab, impactPoint, _sparkScale);

        ImpactFrameSequence.Instance?.Play();
        HitStop.Instance?.Freeze(_hitStopDuration);
        CameraShake.Instance?.Shake(_shakeTrauma);
        _powerTransfer?.Charge();
    }

    // Plays in real time, so the effect runs during the hit stop.
    private void SpawnUnscaled(GameObject prefab, Vector3 position, float scale)
    {
        if (prefab == null) return;

        GameObject effect = Instantiate(prefab, position, Quaternion.identity);
        effect.transform.localScale = Vector3.one * scale;
        foreach (ParticleSystem particles in effect.GetComponentsInChildren<ParticleSystem>())
        {
            ParticleSystem.MainModule main = particles.main;
            main.useUnscaledTime = true;
        }

        Destroy(effect, _effectLifetime);
    }
}