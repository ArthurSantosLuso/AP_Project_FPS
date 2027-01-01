using UnityEngine;
using System.Collections.Generic;


public abstract class BulletAbility : ScriptableObject
{
    [Min(0f)] public float holdDuration = 1f;
    [Min(0f)] public int ammoCost = 1;
    public List<AbilityRequirement> requirements = new();

    /// <summary>
    /// True: Fires when the key is released. False: Fires when the hold time is complete
    /// </summary>
    public virtual bool FiresOnRelease => false;
    public virtual float MinHoldTime => 0f;

    public virtual bool CanActivate(AbilityContext ctx)
    {
        if (ctx.Revolver.GetAmmo(ctx.Bullet) < ammoCost) return false;

        foreach (AbilityRequirement requirement in requirements) 
            if (requirement != null && !requirement.IsMet(ctx)) return false;

        return true;
    }

    public abstract void Activate(AbilityContext ctx);
}
