using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class EnemyHealth : ValueBase, IDamageable, IDamageNotifier, IBulletResistance
{
    [SerializeField] private Slider uiHealthBar;
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float targetFlashDuration = 0.06f;
    [SerializeField] private BulletResistance[] resistances;
    [SerializeField] private float dodgeChance = 0.3f;
    [SerializeField] private float dodgeCooldown = 1.5f;

    [Header("Knock back propreties")]
    [SerializeField] private float knockbackDistance = 1.5f;
    [SerializeField] private float knockbackDuration = 0.15f;

    private Coroutine _knockbackCoroutine;
    private NavMeshAgent _agent;
    private Freezable _freezable;
    private float _nextDodgeTime;



    /// <summary>
    /// Raised after damage is applied. Use by anything that want to react to hits.
    /// </summary>
    public event Action<float> Damaged;

    /// <summary>
    /// Raised when the enemy dodges an attack. Use by anything that want to react to dodges.
    /// </summary>
    public event Action Dodged;

    /// <summary>
    /// Raised once when health reaches zero. If nobody subscribes, the enemy is destroyed.
    /// </summary>
    public Action<EnemyHealth> OnDeath;

    private bool _isDead;
    private Dictionary<BulletData, float> _resistanceMap;

    public bool IsDead => _isDead;

    protected override void Awake()
    {
        base.Awake();

        _resistanceMap = new Dictionary<BulletData, float>();
        foreach (var r in resistances)
        {
            if (r.bullet != null)
            {
                _resistanceMap[r.bullet] = r.multiplier;
            }
        }

        _agent = GetComponent<NavMeshAgent>();
        _freezable = GetComponentInChildren<Freezable>();
    }

    public float GetMultiplier(BulletData bullet)
        => bullet != null && _resistanceMap.TryGetValue(bullet, out float m) ? m : 1f; 

    public void Damage(float damageValue)
    {
        if (TryDodge()) return;

        ApplyDamage(damageValue);

        TryFlash();

        if (!_isDead)
            StartKnockback(-transform.forward);
    }

    public void DamageNoStagger(float damageValue)
    {
        if (TryDodge()) return;

        ApplyDamage(damageValue);

        TryFlash();

        if (!_isDead)
            StartKnockback(-transform.forward);
    }

    private void ApplyDamage(float damageValue)
    {
        if (_isDead) return;

        ReduceValue(damageValue, out bool applied);

        if (!applied) return;

        // Notify listeners before death handling,
        // so a killing blow still reaches them while the object exists.
        Damaged?.Invoke(damageValue);

        uiHealthBar.value = currentValue;

        // Verify if entity died
        if (currentValue <= 0f)
            Kill();
    }

    private bool TryDodge()
    {
        if (Time.time < _nextDodgeTime) return false;
        if (UnityEngine.Random.value >= dodgeChance) return false;

        _nextDodgeTime = Time.time + dodgeCooldown;
        Dodged?.Invoke();
        return true;
    }

    private void Kill()
    {
        _isDead = true;

        if (OnDeath != null)
            OnDeath.Invoke(this);   // Whoever listens decides what happens next
        else
            Destroy(gameObject);
    }

    private void TryFlash()
    {
        Renderer renderer = GetComponentInChildren<Renderer>();
        if (renderer != null) StartCoroutine(FlashTarget(renderer));
    }

    private IEnumerator FlashTarget(Renderer targetRenderer)
    {
        var propertyBlock = new MaterialPropertyBlock();
        propertyBlock.SetColor("_BaseColor", flashColor);
        propertyBlock.SetColor("_EmissionColor", flashColor * 2f);
        targetRenderer.SetPropertyBlock(propertyBlock);

        yield return new WaitForSecondsRealtime(targetFlashDuration);

        if (targetRenderer != null) targetRenderer.SetPropertyBlock(null);
    }

    //private void SetAgentStopped(bool stopped)
    //{
    //    AgentStopper.SetAgentState(_agent, stopped);
    //    //if (_agent != null && _agent.enabled && _agent.isOnNavMesh)
    //    //    _agent.isStopped = stopped;
    //}

    private void StartKnockback(Vector3 direction)
    {
        if (_freezable != null && _freezable.IsFrozen) return;

        if (_knockbackCoroutine != null)
            StopCoroutine(_knockbackCoroutine);

        _knockbackCoroutine = StartCoroutine(KnockbackRoutine(direction.normalized));
    }

    private IEnumerator KnockbackRoutine(Vector3 direction)
    {
        Vector3 startPosition = transform.position;
        Vector3 targetPosition = startPosition + direction * knockbackDistance;

        float elapsed = 0f;

        AgentStopper.SetAgentEnabled(_agent, false);

        while (elapsed < knockbackDuration)
        {
            // Freeze landed mid-knockback: stop moving and bail out
            if (_freezable != null && _freezable.IsFrozen)
            {
                _knockbackCoroutine = null;
                yield break;
            }

            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / knockbackDuration));
            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            yield return null;
        }

        transform.position = targetPosition;
        _knockbackCoroutine = null;
        AgentStopper.SetAgentEnabled(_agent, true);
    }

    public bool CanDamage() => !_isDead && currentValue > 0f;
    public bool HasBlood() => true;
}