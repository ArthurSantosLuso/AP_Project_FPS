using UnityEngine;
using System.Collections;
using UnityEngine.AI;
using TMPro.EditorUtilities;

public class Freezable : MonoBehaviour, IFreezable
{
    [SerializeField] private float unfreezeGraceTime = 0.1f;
    [SerializeField] private Animator entityAnimator;
    [SerializeField] private GameObject frozenVFX;
    [SerializeField] private NavMeshAgent agent;


    /// <summary>
    /// Get if entity is frozen or not
    /// </summary>
    public bool IsFrozen { get; private set; }

    private IDamageNotifier _notifier;
    private GameObject _currentVFX;
    private float _timeLeft;
    private float _frozenAt;

    private void Awake()
    {
        _notifier = GetComponentInParent<IDamageNotifier>();
        if (agent == null) agent = GetComponentInParent<NavMeshAgent>();
    }

    private void OnEnable()
    {
        if (_notifier != null) _notifier.Damaged += OnDamaged;
    }

    private void OnDisable()
    {
        if (_notifier != null) _notifier.Damaged -= OnDamaged;

        if (!IsFrozen) return;

        // Object is being disabled/destroyed, skip agent logic, just reset state
        IsFrozen = false;
        _timeLeft = 0f;
        if (entityAnimator != null) entityAnimator.speed = 1f;
        DestroyVFX();
    }

    private void Update()
    {
        if (!IsFrozen || GameState.IsPaused) return;

        _timeLeft -= Time.deltaTime;
        if (_timeLeft <= 0f) Unfreeze();
    }

    public void Freeze(float duration)
    {
        _frozenAt = Time.time;

        // Already frozen, extend duration
        _timeLeft = IsFrozen ? Mathf.Max(_timeLeft, duration) : duration;
        if (!IsFrozen) SetFrozen(true);
    }

    public void Unfreeze()
    {
        if (IsFrozen) SetFrozen(false);
    }

    public void OnDamaged(float amount)
    {
        // Ignore damage from the same bullet that applied the freeze
        if (Time.time - _frozenAt < unfreezeGraceTime) return;
        Unfreeze();
    }

    void SetFrozen(bool frozen)
    {
        IsFrozen = frozen;

        AgentStopper.SetAgentEnabled(agent, !frozen);
        if (entityAnimator != null) entityAnimator.speed = frozen ? 0f : 1f;

        foreach (PausableMonoBehaviour pausable in GetComponents<PausableMonoBehaviour>())
        {
            if (frozen) pausable.Pause();
            else pausable.UnPause();
        }
        
        if (!frozen)
        {
            _timeLeft = 0f;
            DestroyVFX();
        }
        else if (frozenVFX != null)
        {
            _currentVFX = Instantiate(frozenVFX, transform.position, transform.rotation, transform);
        }
    }

    private void DestroyVFX()
    {
        if (_currentVFX != null) Destroy(_currentVFX);
        _currentVFX = null;
    }
}
