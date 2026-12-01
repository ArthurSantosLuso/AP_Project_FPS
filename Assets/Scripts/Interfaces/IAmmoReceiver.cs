using UnityEngine;

public interface IAmmoReceiver
{
    public void AddAmmo(BulletData bulletData, int amount = 1);
    Transform AbsorbPoint { get; }
}
