using UnityEngine;

public class ParryReward : MonoBehaviour
{
    [SerializeField] private ParryAbility _parryAbility;
    [SerializeField] private BulletData _bulletToAdd;
    [SerializeField] private RevolverShot _revolver;
    [SerializeField] private int _amount = 2;

    private void OnEnable() => _parryAbility.OnParrySuccess += HandleParrySuccess;
    private void OnDisable() => _parryAbility.OnParrySuccess -= HandleParrySuccess;

    private void HandleParrySuccess(Parryable _)
    {
        _revolver.AddAmmo(_bulletToAdd, _amount);
    }
}
