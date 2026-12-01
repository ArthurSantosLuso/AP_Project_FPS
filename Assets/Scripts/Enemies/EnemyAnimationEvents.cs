using UnityEngine;

public class EnemyAnimationEvents : MonoBehaviour
{
    [SerializeField] private EnemyShooter shooter;

    public void Fire()
    {
        shooter.Fire();
    }
}
