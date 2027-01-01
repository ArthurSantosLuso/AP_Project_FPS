using UnityEngine;

public class BulletAbilityCaster : Ability
{
    [SerializeField] private RevolverShot revolver;

    private BulletData _bullet;
    private float _heldTime;

    public bool IsCharging => _bullet != null;

    // 0 to 1
    public float Progress
    {
        get
        {
            if (!IsCharging) return 0f;
            float duration = _bullet.ability.holdDuration;
            return duration <= 0f ? 1f : Mathf.Clamp01(_heldTime / duration);
        }
    }

    public override void Perform()
    {
        if (IsCharging || owner.CharacterState != Character.State.Normal) return;

        if (!CanAttack())
        {
            PlayActionFailedAudio();
            return;
        }

        _bullet = revolver.GetBulletAt(0);
        _heldTime = 0f;
        owner.ChangeState(Character.State.UsingAbility);
    }

    public override void Cancel()
    {
        revolver.StopBurst();

        if (!IsCharging) return;

        BulletAbility ability = _bullet.ability;

        if (ability.FiresOnRelease && !GameState.IsPaused && _heldTime >= ability.MinHoldTime)
            Release();
        else StopCharging();

            _bullet = null;
        owner.ChangeState(Character.State.Normal);
    }

    protected override bool CanAttack()
    {
        BulletData bullet = revolver.GetBulletAt(0);
        return bullet != null 
            && bullet.ability != null 
            && bullet.ability.CanActivate(new AbilityContext(owner, revolver, bullet));
    }

    private void Update()
    {
        if (!IsCharging || GameState.IsPaused) return;

        // The cylinder changed while charging 
        if (revolver.GetBulletAt(0) != _bullet)
        {
            StopCharging();
            return;
        }

        _heldTime += Time.unscaledDeltaTime;
        if (!_bullet.ability.FiresOnRelease && Progress >= 1f) Release();
    }

    private void Release()
    {
        if (!CanAttack())
        {
            StopCharging();
            PlayActionFailedAudio();
            return;
        }

        var context = new AbilityContext(owner, revolver, _bullet, _heldTime);
        BulletAbility ability = _bullet.ability;
        // Back to normal before the ammo changes
        StopCharging();

        revolver.ConsumeAmmo(ability.ammoCost);
        ability.Activate(context);
        PlayActionAudio();
    }


    private void StopCharging()
    {
        if (!IsCharging) return;

        _bullet = null;
        owner.ChangeState(Character.State.Normal);
    }

    private void OnDisable()
    {
        revolver.StopBurst();
        StopCharging();
    }
}
