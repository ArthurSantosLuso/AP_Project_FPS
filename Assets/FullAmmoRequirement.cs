using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Requirements/Full Ammo")]
public class FullAmmoRequirement : AbilityRequirement
{
    public override bool IsMet(AbilityContext context)
    {
        return context.Revolver.GetAmmo(context.Bullet) >= context.Bullet.maxAmmo;
    }
}