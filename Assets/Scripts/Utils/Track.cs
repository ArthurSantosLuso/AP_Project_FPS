using UnityEngine;

/// <summary>
/// A value that loops from 0 to "period" and can brake to a stop.
/// </summary>
public class Track
{
    public float Phase { get; private set; }
    public bool IsStopping => _stopping;

    private float _target;
    private float _remaining;
    private float _direction;
    private bool _stopping;
    private bool _stopped;

    public void Stop(float speed, float period, float brake, float targetA, float targetB)
    {
        if (speed == 0f) return; // This axis isn't moving.

        _direction = Mathf.Sign(speed);

        // Distance to each candidate, only in the current direction.
        float toA = Mathf.Repeat((targetA - Phase) * _direction, period);
        float toB = Mathf.Repeat((targetB - Phase) * _direction, period);

        // Too close to brake nicely? Wait for the next pass.
        while (toA < brake) toA += period;
        while (toB < brake) toB += period;

        _remaining = Mathf.Min(toA, toB);
        _target = Mathf.Repeat(toA <= toB ? targetA : targetB, period);
        _stopping = true;
    }

    public void InstantStop()
    {
        _stopping = false;
        _stopped = true;
    }

    public void Resume()
    {
        _stopping = false;
        _stopped = false;
    }

    public void Tick(float speed, float period, float brake, float deltaTime)
    {
        if (_stopped) return;

        float currentSpeed = Mathf.Abs(speed);

        if (_stopping && _remaining < brake)
            currentSpeed *= Mathf.Max(Mathf.Sqrt(_remaining / brake), 0.1f);

        float step = currentSpeed * deltaTime;

        if (_stopping && step >= _remaining && currentSpeed > 0f)
        {
            Phase = _target;
            _stopping = false;
            _stopped = true;
            return;
        }

        Phase = Mathf.Repeat(Phase + step * Mathf.Sign(speed), period);
        if (_stopping) _remaining -= step;
    }
}
