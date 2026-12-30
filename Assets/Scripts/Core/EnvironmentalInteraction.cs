using UnityEngine;

public abstract class EnvironmentalInteraction : Interactable, IHittable
{
    [SerializeField]
    protected BulletData interactionBullet;

    public void OnBulletHit(in BulletHitContext ctx)
    {
        // Verify if it is the bullet it needs to work
        if (ctx.Bullet != interactionBullet) return;

        // Try to interact with it
        TryInteract();
    }

    // This is not needed, but I use this just to avoid 
    // "throw new System.NotImplementedException();"
    public override void TryInteract(Character entity = null)
    {
        // Do the interaction implemented by child class
        Interact();
    }
}
