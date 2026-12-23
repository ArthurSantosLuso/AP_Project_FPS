public interface IDamageable: IHittable
{
    public bool HasBlood();
    public bool CanDamage();
    public void Damage(float damageValue);
    public void DamageNoStagger(float damageValue);

    void IHittable.OnBulletHit(in BulletHitContext ctx)
    {
        BulletDamage.TryDamage(ctx.Hit.collider, ctx.Damage, ctx.Bullet);
    }
}
