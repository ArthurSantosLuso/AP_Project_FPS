public readonly struct AbilityContext
{
    public readonly Character Owner;
    public readonly RevolverShot Revolver;
    public readonly BulletData Bullet;
    public readonly float HeldTime;

    public AbilityContext(Character owner, RevolverShot revolver, BulletData bullet, float heldTime = 0f)
    {
        Owner = owner;
        Revolver = revolver;
        Bullet = bullet;
        HeldTime = heldTime;
    }
}
