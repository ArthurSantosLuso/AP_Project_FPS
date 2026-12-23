using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class EnemyAI : PausableMonoBehaviour
{
    private enum EnemyState
    {
        Patrol,
        Engaged,
        Search
    }

    [Header("References")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private EnemyShooter shooter;
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private Animator animator;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 4f;
    [SerializeField] private float turnSpeed = 8f;

    [Header("Vision")]
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float fieldOfView = 90f;
    [SerializeField] private float eyeHeight = 0.5f;
    [SerializeField] private float senseRange = 3f;
    [SerializeField] private float loseSightTime = 2f;

    [Header("Hearing")]
    [SerializeField] private float hearingRange = 15f;
    [SerializeField] private float closeRange = 5f;

    [Header("Combat")]
    [SerializeField] private float attackRange = 10f;
    [SerializeField] private float minPreferredDistance = 5f;
    [SerializeField] private float maxPreferredDistance = 9f;

    [Header("Patrol")]
    [SerializeField] private float patrolRadius = 6f;
    [SerializeField] private float patrolWaitTime = 2f;

    [Header("Dodge")]
    [SerializeField] private float dodgeDuration = 0.4f;
    [SerializeField] private float parryChance = 0.5f;

    [Header("Animation")]
    [SerializeField] private float animationDamp = 0.1f;

    private EnemyState _state = EnemyState.Patrol;
    private Transform _player;
    private Vector3 _personalSpaceDirection;
    private Vector3 _sideDirection;
    private Vector3 _startPosition;
    private float _patrolWaitTimer;
    private float _preferredDistance;
    private float _repositionTimer;
    private bool _isDodging;
    private float _loseSightTimer;
    private Vector3 _lastSeenPosition;

    public bool IsDodging => _isDodging;

    private void Start()
    {
        agent.speed = walkSpeed;
        _player = FindFirstObjectByType<FirstPersonMovement>().transform;
        _startPosition = transform.position;

        enemyHealth.Damaged += _ => EnterEngaged();
        enemyHealth.Dodged += StartDodge;
        enemyHealth.Dodged += EnterEngaged;
    }

    private void Update()
    {
        UpdateAnimator();

        if (GameState.IsPaused || _isDodging || !agent.enabled || !agent.isOnNavMesh) return;

        switch (_state)
        {
            case EnemyState.Patrol:
                UpdatePatrol();
                break;
            case EnemyState.Engaged:
                UpdateEngaged();
                break;
            case EnemyState.Search:
                UpdateSearch();
                break;
        }
    }

    private void UpdatePatrol()
    {
        if (CanSense())
        {
            EnterEngaged();
            return;
        }

        Patrol();
    }

    private void UpdateEngaged()
    {
        if (CanSeePlayer())
        {
            _lastSeenPosition = _player.position;
            _loseSightTimer = 0f;
            UpdateCombat();
            return;
        }

        if (Vector3.Distance(transform.position, _player.position) <= senseRange)
        {
            _lastSeenPosition = _player.position;
            _loseSightTimer = 0f;
            shooter.SetTargetStatus(false);
            LookAt(_player.position);
            agent.speed = runSpeed;
            agent.SetDestination(_player.position);
            return;
        }

        _loseSightTimer += Time.deltaTime;
        if (_loseSightTimer >= loseSightTime)
        {
            EnterSearch();
            return;
        }
        shooter.SetTargetStatus(false);
        LookAt(_lastSeenPosition);
        agent.SetDestination(_lastSeenPosition);
    }

    private void UpdateCombat()
    {
        _repositionTimer -= Time.deltaTime;
        if (_repositionTimer <= 0f) PickPersonalSpace();

        float distanceToPlayer = Vector3.Distance(transform.position, _player.position);
        MaintainDistance(distanceToPlayer);
        LookAt(_player.position);

        if (distanceToPlayer <= attackRange && CanSeePlayer())
        {
            shooter.SetTargetStatus(true);
            shooter.TryShoot(_player);
        }
        else
        {
            shooter.SetTargetStatus(false);
        }
    }

    private void EnterEngaged()
    {
        if (_state == EnemyState.Engaged) return;

        _state = EnemyState.Engaged;
        agent.updateRotation = false;
        _preferredDistance = Mathf.Min(Random.Range(minPreferredDistance, maxPreferredDistance), detectionRange - 2f);
        _lastSeenPosition = _player.position;
        _loseSightTimer = 0f;

        Vector3 directionFromPlayer = transform.position - _player.position;
        directionFromPlayer.y = 0f;
        _sideDirection = directionFromPlayer.normalized;

        PickPersonalSpace();
    }
    private void EnterSearch()
    {
        _state = EnemyState.Search;
        agent.updateRotation = true;
        agent.speed = runSpeed;

        if (NavMesh.SamplePosition(_lastSeenPosition, out NavMeshHit hit, 3f, NavMesh.AllAreas))
            _lastSeenPosition = hit.position;

        agent.SetDestination(_lastSeenPosition);
    }

    private void UpdateSearch()
    {

        if (CanSense())
        {
            EnterEngaged();
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            EnterPatrol();
    }

    private void EnterPatrol()
    {
        _state = EnemyState.Patrol;
        agent.updateRotation = true;
        agent.speed = walkSpeed;
    }


    private void PickPersonalSpace()
    {
        float spread = Random.Range(-45f, 45f);
        _personalSpaceDirection = Quaternion.Euler(0f, spread, 0f) * _sideDirection;
        _repositionTimer = Random.Range(3f, 5f);
    }

    private void MaintainDistance(float distanceToPlayer)
    {
        const float tolerance = 1f;

        if (distanceToPlayer > _preferredDistance + tolerance)
        {
            agent.speed = runSpeed;
            agent.SetDestination(_player.position);
        }
        else if (distanceToPlayer < _preferredDistance - tolerance)
        {
            agent.speed = walkSpeed;
            Vector3 away = transform.position - _player.position;
            away.y = 0f;
            Vector3 target = _player.position + away.normalized * _preferredDistance;

            if (NavMesh.SamplePosition(target, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                agent.SetDestination(hit.position);
        }
        else
        {
            agent.ResetPath();
        }
    }

    private void LookAt(Vector3 point)
    {
        Vector3 direction = point - transform.position;
        direction.y = 0f;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }

    private bool CanSeePlayer()
    {
        Vector3 eyePosition = transform.position + Vector3.up * eyeHeight;
        Vector3 directionToPlayer = _player.position - eyePosition;

        if (directionToPlayer.magnitude > detectionRange) return false;
        if (Vector3.Angle(transform.forward, directionToPlayer) > fieldOfView / 2f) return false;

        return Physics.Raycast(eyePosition, directionToPlayer, out RaycastHit hit, detectionRange, ~0, QueryTriggerInteraction.Ignore)
            && hit.transform == _player;
    }

    private void Patrol()
    {
        if (agent.pathPending || agent.remainingDistance > agent.stoppingDistance) return;

        _patrolWaitTimer -= Time.deltaTime;
        if (_patrolWaitTimer > 0f) return;

        Vector3 randomPoint = _startPosition + Random.insideUnitSphere * patrolRadius;
        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, patrolRadius, NavMesh.AllAreas))
            agent.SetDestination(hit.position);

        _patrolWaitTimer = patrolWaitTime;
    }

    private void StartDodge()
    {
        StartCoroutine(DodgeRoutine());
    }

    private IEnumerator DodgeRoutine()
    {
        _isDodging = true;
        AgentStopper.SetAgentEnabled(agent, false);
        animator.SetTrigger(Random.value < parryChance ? "Parry" : "Dodge");

        yield return new WaitForSeconds(dodgeDuration);

        AgentStopper.SetAgentEnabled(agent, true);
        _isDodging = false;
    }

    private bool CanSense()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, _player.position);
        return distanceToPlayer <= senseRange || CanSeePlayer();
    }

    public void OnHeardShot(Vector3 origin)
    {

        float distance = Vector3.Distance(transform.position, origin);
        if (distance > hearingRange) return;

        if (distance <= closeRange)
        {
            EnterEngaged();
            return;
        }

        if (_state == EnemyState.Engaged)
        {
            _lastSeenPosition = origin;
            _loseSightTimer = 0f;
            return;
        }

        InvestigateShot(origin);
    }

    private void InvestigateShot(Vector3 origin)
    {
        if (!NavMesh.SamplePosition(origin, out NavMeshHit hit, 3f, NavMesh.AllAreas)) return;

        _lastSeenPosition = hit.position;
        EnterSearch();
    }

    private void OnDrawGizmosSelected()
    {
        // Draw detection range 
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        // Draw attack range
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        // Draw patrol radius
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, patrolRadius);
        // Draw sense range
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, senseRange);
        // Draw hearing high range
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, hearingRange);
        // Draw hearing close range
        Gizmos.color = Color.black;
        Gizmos.DrawWireSphere(transform.position, closeRange);

        //eyesight
        Vector3 eyePosition = transform.position + Vector3.up * eyeHeight;
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(eyePosition, Quaternion.Euler(0f, -fieldOfView / 2f, 0f) * transform.forward * detectionRange);
        Gizmos.DrawRay(eyePosition, Quaternion.Euler(0f, fieldOfView / 2f, 0f) * transform.forward * detectionRange);
    }

    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private void UpdateAnimator()
    {
        float speed = agent.enabled && agent.isOnNavMesh ? agent.velocity.magnitude : 0f;

        float value;
        if (speed <= walkSpeed)
            value = Mathf.InverseLerp(0f, walkSpeed, speed) * 0.5f;
        else
            value = 0.5f + Mathf.InverseLerp(walkSpeed, runSpeed, speed) * 0.5f;

        animator.SetFloat(SpeedHash, value, animationDamp, Time.deltaTime);
    }
}