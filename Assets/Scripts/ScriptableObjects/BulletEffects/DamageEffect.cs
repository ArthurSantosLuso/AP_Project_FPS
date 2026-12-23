using UnityEngine;

[CreateAssetMenu(fileName = "DamageEffect", menuName = "Combat/Effects/DamageEffect")]
public class DamageEffect : BulletEffect
{
    public override void Apply(in BulletHitContext ctx)
    {
        IHittable target = ctx.Hit.collider.GetComponent<IHittable>();
        target?.OnBulletHit(ctx);
    }
}
