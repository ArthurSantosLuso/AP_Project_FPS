using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Abilities/Hush")]
public class HushStormAbility : BulletAbility
{
    [Tooltip("BulletData of the projectile that carries the storm")]
    [SerializeField] private BulletData projectile;

    public override void Activate(AbilityContext ctx)
    {
        ctx.Revolver.FireProjectile(projectile);
    }
}
