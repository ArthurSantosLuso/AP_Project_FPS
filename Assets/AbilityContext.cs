public readonly struct AbilityContext
{
    public readonly Character Owner;
    public readonly RevolverShot Revolver;
    public readonly BulletData Bullet;

    public AbilityContext(Character owner, RevolverShot revolver, BulletData bullet)
    {
        Owner = owner;
        Revolver = revolver;
        Bullet = bullet;
    }
}
