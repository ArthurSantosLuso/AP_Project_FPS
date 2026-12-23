using UnityEngine;
using UnityEngine.UIElements;

public class LocalRotator : MonoBehaviour
{
    public enum Axis { X, Y, Z }

    [Header("Rotation")]
    [Tooltip("Which local axis to spin around.")]
    [SerializeField] private Axis axis = Axis.Y;

    [Tooltip("Degrees per second. Negative values spin the other way.")]
    [SerializeField] private float speed = 90f;

    [Header("Stopping")]
    [Tooltip("Degrees over which it slows down before stopping. 0 = sudden freeze")]
    [Min(0f)]
    [SerializeField] private float breakAngle = 45f;

    private Quaternion _startLocalRotation;
    private float _angle;

    private bool _isStopping;
    private bool _isStopped;
    private float _targetAngle;
    private float _remaining;
    private float _direction;

    private void Awake()
    {
        // Remember the original local rotation so the other axes never change.
        _startLocalRotation = transform.localRotation;
    }

    private void Update()
    {
        if (_isStopped) return;

        if (_isStopping) UpdateStopping();
        else _angle = Mathf.Repeat(_angle + speed * Time.deltaTime, 360f);

        ApplyRotation();
    }

    private void ApplyRotation()
    {
        Vector3 axisVector = axis switch
        {
            Axis.X => Vector3.right,
            Axis.Y => Vector3.up,
            _ => Vector3.forward
        };

        // Rotate around the chosen axis in the object's own local space,
        // on top of its starting local rotation.
        transform.localRotation = _startLocalRotation * Quaternion.AngleAxis(_angle, axisVector);
    }

    private void UpdateStopping()
    {
        float currentSpeed = Mathf.Abs(speed);

        if (breakAngle > 0f && _remaining < breakAngle)
        {
            currentSpeed *= Mathf.Max(Mathf.Sqrt(_remaining / breakAngle), 0.1f);
        }

        float step = currentSpeed * Time.deltaTime;

        if (step >= _remaining)
        {
            _angle = _targetAngle;
            _isStopping = false;
            _isStopped = true;
            return;
        }

        _angle = Mathf.Repeat(_angle + step * _direction, 360f);
        _remaining -= step;
    }

    /// <summary>
    /// Keeps spinning the same way until reaching the target, then stops.
    /// </summary>
    /// <param name="target">Dregrees from the starting rotation, on the chosen axis.</param>
    public void ForceRotation(float target)
    {
        _targetAngle = Mathf.Repeat(target, 360f);
        _direction = speed < 0f ? -1f : 1f;

        // Distance to the target, measured only in the current direction
        _remaining = Mathf.Repeat((_targetAngle - _angle) * _direction, 360f);

        // Too close to slwo down nicely? do one more rotation
        while (_remaining < breakAngle) _remaining += 360f;

        _isStopping = true;
        _isStopped = false;
    }

    public void ResumeRotation()
    {
        _isStopping = false;
        _isStopped = false;
    }
}