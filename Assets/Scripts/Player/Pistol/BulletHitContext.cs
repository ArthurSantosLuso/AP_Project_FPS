using UnityEngine;

public readonly struct BulletHitContext
{
    public readonly RaycastHit Hit;
    public readonly GameObject Owner;
    public readonly float Damage;
    public readonly BulletData Bullet;
    public readonly float BonusRadius; 

    public BulletHitContext(RaycastHit hit, GameObject owner, float damage, BulletData bullet, float bonusRadius = 0f)
    {
        Hit = hit;
        Owner = owner;
        Damage = damage;
        Bullet = bullet;
        BonusRadius = bonusRadius;
    }
}
