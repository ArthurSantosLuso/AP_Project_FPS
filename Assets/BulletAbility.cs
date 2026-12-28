using UnityEngine;
using System.Collections.Generic;


public abstract class BulletAbility : ScriptableObject
{
    [Min(0f)] public float holdDuration = 1f;
    [Min(0f)] public int ammoCost = 1;
    public List<AbilityRequirement> requirements = new();

    public bool CanActivate(AbilityContext context)
    {
        if (context.Revolver.GetAmmo(context.Bullet) < ammoCost) return false;

        foreach (AbilityRequirement requirement in requirements) 
            if (requirement != null && !requirement.IsMet(context)) return false;

        return true;
    }

    public abstract void Activate(AbilityContext context);
}
