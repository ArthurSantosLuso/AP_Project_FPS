using System.Runtime.InteropServices;
using UnityEngine;

/// <summary>
/// Spins and/or moves back and forth on any axis. When shot, each axis keeps
/// going the same way until it reaches its stop value, then freezes permanently or for X seconds.
/// </summary>
public class SpinningObject : EnvironmentalInteraction
{
    [Header("Rotation")]
    [Tooltip("Degrees per second on each axis. 0 = that axis doesn't rotate.")]
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0f, 90f, 0f);

    [Header("Translation")]
    [Tooltip("Units per second on each axis. 0 = that axis doesn't move.")]
    [SerializeField] private Vector3 moveSpeed;
    [Tooltip("How far each axis travels from the start before coming back. Can be negative.")]
    [SerializeField] private Vector3 moveDistance;

    [Header("Stop Values (relative to the start)")]
    [SerializeField] private Vector3 stopRotation;
    [Tooltip("Stops where the object is when shot, ignoring Stop Position")]
    [SerializeField] private bool stopAtShotPosition = true;
    [SerializeField] private Vector3 stopPosition;

    [Header("Braking")]
    [Tooltip("Degrees over which rotation slows down. 0 = sudden freeze.")]
    [SerializeField, Min(0f)] private float rotationBrake = 45f;
    [Tooltip("Units over which translation slows down. 0 = sudden freeze.")]
    [SerializeField, Min(0f)] private float moveBrake = 0.5f;

    [Header("Timing")]
    [SerializeField] private bool isStopPermanent = true;
    [SerializeField, Min(0.5f)] private float stopTime = 3f;

    private float _stopTimer;

    private readonly Track[] _rotationTracks = { new Track(), new Track(), new Track() };
    private readonly Track[] _moveTracks = { new Track(), new Track(), new Track() };

    private Vector3 _startLocalPosition;
    private Quaternion _startLocalRotation;
    private bool _stopRequested;

    private void Awake()
    {
        _startLocalPosition = transform.localPosition;
        _startLocalRotation = transform.localRotation;
    }

    private void Update()
    {
        if (GameState.IsPaused) return;

        Vector3 angles = Vector3.zero;
        Vector3 offset = Vector3.zero;

        for (int i = 0; i < 3; i++)
        {
            Track rot = _rotationTracks[i];
            rot.Tick(rotationSpeed[i], 360f, rotationBrake, Time.deltaTime);
            angles[i] = rot.Phase;

            float distance = Mathf.Abs(moveDistance[i]);
            if (distance <= 0f) continue;

            Track move = _moveTracks[i];
            move.Tick(moveSpeed[i], distance * 2f, moveBrake, Time.deltaTime);
            offset[i] = Mathf.PingPong(move.Phase, distance) * Mathf.Sign(moveDistance[i]);
        }

        transform.localRotation = _startLocalRotation * Quaternion.Euler(angles);
        transform.localPosition = _startLocalPosition + offset;

        UpdateStopTimer();
    }

    private void UpdateStopTimer()
    {
        if (!_stopRequested || isStopPermanent) return;
        
        for (int i = 0; i < 3; i++)
        {
            if (_rotationTracks[i].IsStopping || _moveTracks[i].IsStopping) return;
        }

        _stopTimer += Time.deltaTime;
        if (_stopTimer >= stopTime) Resume();
    }

    protected override void Interact(Character entity = null)
    {
        Stop(stopRotation, stopAtShotPosition ? null : stopPosition);
    }

    /// <summary>
    /// Stops every moving axis at the given X, Y, Z values.
    /// A null position stops the translation where it is right now.
    /// </summary>
    public void Stop(Vector3 rotation, Vector3? position)
    {
        if (_stopRequested) return; // Extra shots don't restart the braking.
        _stopRequested = true;
        _stopTimer = 0f;

        for (int i = 0; i < 3; i++)
        {
            float angle = Mathf.Repeat(rotation[i], 360f);
            _rotationTracks[i].Stop(rotationSpeed[i], 360f, rotationBrake, angle, angle);

            float distance = Mathf.Abs(moveDistance[i]);
            if (distance <= 0f) continue;

            if (!position.HasValue)
            {
                _moveTracks[i].InstantStop();
                continue;
            }

            float point = Mathf.Clamp(position.Value[i] * Mathf.Sign(moveDistance[i]), 0f, distance);
            _moveTracks[i].Stop(moveSpeed[i], distance * 2f, moveBrake, point, distance * 2f - point);
        }
    }

    public void Resume()
    {
        _stopRequested = false;

        for (int i = 0; i < 3; i++)
        {
            _rotationTracks[i].Resume();
            _moveTracks[i].Resume();
        }
    }
}