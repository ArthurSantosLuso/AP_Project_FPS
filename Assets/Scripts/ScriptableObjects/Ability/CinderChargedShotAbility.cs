using UnityEngine;

[CreateAssetMenu(fileName = "CinderChargedShotAbility", menuName = "Scriptable Objects/Abilities/Cinder")]
public class CinderChargedShotAbility : BulletAbility
{
    [SerializeField, Min(0f)] private float minChargeTime = 1f;
    [SerializeField] private float damagePerSecond = 10f;
    [SerializeField] private float radiusPerSecond = 1f;

    public override bool FiresOnRelease => true;
    public override float MinHoldTime => minChargeTime;

    private void Reset() => holdDuration = 5f;

    public override void Activate(AbilityContext ctx)
    {
        // Only full completed seconds counts
        int seconds = Mathf.FloorToInt(Mathf.Min(ctx.HeldTime, holdDuration));

        ctx.Revolver.FireCharged(ctx.Bullet, seconds * damagePerSecond, seconds * radiusPerSecond);
    }

}
