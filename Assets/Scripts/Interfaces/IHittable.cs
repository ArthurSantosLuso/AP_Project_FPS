public interface IHittable
{
    void OnBulletHit(in BulletHitContext ctx);
}
