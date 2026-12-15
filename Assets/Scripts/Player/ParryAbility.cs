using System;
using UnityEngine;

public class ParryAbility : Ability
{

    [Header("Parrying")]
    [SerializeField] private float parryCooldown = 2f;
    [SerializeField] private AudioClip parrySuccessAudio;


    public event Action OnParryStarted;
    public event Action<Parryable> OnParrySuccess;

    private float _parryTimer;
    private bool _canParry = true;

    private void Update()
    {
        if (GameState.IsPaused) return;

        if (!_canParry)
        {
            _parryTimer += Time.unscaledDeltaTime;

            if (_parryTimer > parryCooldown)
            {
                _canParry = true;
                _parryTimer = 0f;
            }
        }
    }

    public override void Perform()
    {
        if (CanAttack())
        {
            _canParry = false;
            PlayActionAudio();
            OnParryStarted?.Invoke();
        }
    }

    protected override bool CanAttack() => _canParry;

    private void OnTriggerEnter(Collider other)
    {
        Parryable parryable = other.GetComponent<Parryable>();

        if (parryable == null) return;

        parryable.Parry();
        AudioManager.Instance.PlaySound(parrySuccessAudio);
        SlowMotion.Instance.Begin();

        OnParrySuccess?.Invoke(parryable);
    }
}
