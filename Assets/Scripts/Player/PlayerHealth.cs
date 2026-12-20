using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : ValueBase, IDamageable, IHealable
{
    [Header("UI Params")]
    [SerializeField] private Slider healthSlider;

    private void Update()
    {
        if (GameState.IsPaused) return;
    }

    public override void ApplyUpgrades()
    {
        //List<UpgradeData> upgrades = GameManager.Instance.PlayerUpgrades
        //    .Where(s => s.UpgradeType == UpgradeData.UpgradeTypes.Life)
        //    .ToList();

        //foreach (UpgradeData upgrade in upgrades)
        //{
        //    maxValue += upgrade.AmountToChange;
        //}
    }

    // Reduce player hp
    public void Damage(float damageValue)
    {
        // Reduce health value
        base.ReduceValue(damageValue, out bool applied);
        // If health did not change, don't continue
        if (!applied) return;

        OnValueChanged?.Invoke(0, currentValue, maxValue);
        healthSlider.value = currentValue;

        if (CameraShake.Instance != null) //trigger camera shake
        {
            // Multiplies by the value of the damage
            // Big damage = big shake, Small damage = small shake
            CameraShake.Instance.Shake(damageValue/* * shakeIntensityMultiplier, shakeDuration*/);
        }

        if (DamageFlash.Instance != null) // Trigger image damage flash
        {
            // if health is above or equal to 50
            bool isLowHealth = (currentValue / (float)maxValue) <= 0.5f;

            // if health is bellow 50
            DamageFlash.Instance.CallFlash(0.2f, isLowHealth);
        }

        VerifyLife();
    }

    // Check if player died
    private void VerifyLife()
    {
        if (currentValue <= 0)
        {
            KillPlayer();
        }
    }

    // Trigger player death 
    private void KillPlayer()
    {
        // Death logic
        //LevelManager.Instance.DisplayDeathScreen();
        //GameManager.Instance.StopPlayerActions();
        LevelManager.Instance.RestartLevel();
    }

    public void AddHP(float value)
    {
        base.IncreaseValue(value, out bool applied);
        // If health did not change, don't continue
        if (!applied) return;

        OnValueChanged?.Invoke(0, currentValue, maxValue);
    }

    public bool CanDamage()
    {
        return currentValue > 0;
    }

    public void DamageNoStagger(float damageValue)
    {
        Damage(damageValue);
        healthSlider.value = currentValue;
    }

    public void Heal(float amount)
    {
        AddHP(amount);
    }

    public bool NeedsHealing() => currentValue < maxValue;

    public void ToggleInvulnerability() => canBeAltered = !canBeAltered;
    
    public bool HasBlood()
    {
        return true;
    }
}
