using UnityEngine;

public class SniperAI : PausableMonoBehaviour
{
    private enum SniperState
    {
        Idle,
        Aiming,
        Watching
    }

    [Header("References")]
    [SerializeField] private EnemyShooter shooter;

    [Header("Vision")]
    [SerializeField] private float detectionRange = 40f;
    [SerializeField] private float fieldOfView = 60f;
    [SerializeField] private float eyeHeight = 0.5f;
    [SerializeField] private float targetHeight = 1f;
    [SerializeField] private float watchTime = 3f;

    [Header("Hearing")]
    [SerializeField] private float hearingRange = 30f;

    [Header("Rotation")]
    [SerializeField] private float turnSpeed = 4f;

    [Header("Scan")]
    [SerializeField] private float scanAngle = 45f;
    [SerializeField] private float scanSpeed = 0.5f;

    private SniperState _state = SniperState.Idle;
    private Transform _player;
    private Vector3 _lastSeenPosition;
    private float _watchTimer;
    private float _scanCenterYaw;
    private float _scanStartTime;


    private void Start()
    {
        _player = FindFirstObjectByType<FirstPersonMovement>().transform;
        EnterScan();
    }

    private void Update()
    {
        if (GameState.IsPaused) return;

        if (CanSeePlayer())
        {
            _state = SniperState.Aiming;
            _lastSeenPosition = _player.position;
            LookAt(_player.position);
            shooter.SetTargetStatus(true);
            shooter.TryShoot(_player);
            return;
        }

        shooter.SetTargetStatus(false);

        if (_state == SniperState.Aiming)
        {
            _state = SniperState.Watching;
            _watchTimer = watchTime;
        }

        if (_state == SniperState.Watching)
        {
            LookAt(_lastSeenPosition);
            _watchTimer -= Time.deltaTime;
            if (_watchTimer <= 0f) EnterScan();
        }

        if (_state == SniperState.Idle)
        {
            float yaw = _scanCenterYaw + Mathf.Sin((Time.time - _scanStartTime) * scanSpeed) * scanAngle;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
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
        Vector3 targetPoint = _player.position + Vector3.up * targetHeight;
        Vector3 directionToPlayer = targetPoint - eyePosition;

        if (directionToPlayer.magnitude > detectionRange) return false;

        Vector3 flatDirection = new Vector3(directionToPlayer.x, 0f, directionToPlayer.z);
        if (Vector3.Angle(transform.forward, flatDirection) > fieldOfView / 2f) return false;

        return Physics.Raycast(eyePosition, directionToPlayer, out RaycastHit hit, detectionRange, ~0, QueryTriggerInteraction.Ignore)
            && hit.transform == _player;
    }

    private void EnterScan()
    {
        _state = SniperState.Idle;
        _scanCenterYaw = transform.eulerAngles.y;
        _scanStartTime = Time.time;
    }

    public void OnHeardShot(Vector3 origin)
    {
        if (_state == SniperState.Aiming) return;
        if (Vector3.Distance(transform.position, origin) > hearingRange) return;

        _lastSeenPosition = origin;
        _state = SniperState.Watching;
        _watchTimer = watchTime;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Vector3 eyePosition = transform.position + Vector3.up * eyeHeight;
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(eyePosition, Quaternion.Euler(0f, -fieldOfView / 2f, 0f) * transform.forward * detectionRange);
        Gizmos.DrawRay(eyePosition, Quaternion.Euler(0f, fieldOfView / 2f, 0f) * transform.forward * detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hearingRange);
    }
}
