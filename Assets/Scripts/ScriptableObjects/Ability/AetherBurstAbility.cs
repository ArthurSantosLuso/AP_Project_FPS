using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Abilities/Aether")]
public class AetherBurstAbility : BulletAbility
{
    [SerializeField, Min(1f)] private float shotsPerSecond = 10f;

    // Reset to zero every new asset, the cost is the ammo itself
    private void Reset() => ammoCost = 0;

    // Needs at least one bullet, no matter what the ammo cost says
    public override bool CanActivate(AbilityContext ctx) =>
        base.CanActivate(ctx) && ctx.Revolver.GetAmmo(ctx.Bullet) > 0;

    public override void Activate(AbilityContext ctx) =>
        ctx.Revolver.StartBurst(ctx.Bullet, shotsPerSecond);
}
