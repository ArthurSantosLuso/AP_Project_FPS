using UnityEngine;

public abstract class AbilityRequirement : ScriptableObject
{
    public abstract bool IsMet(AbilityContext context);
}
