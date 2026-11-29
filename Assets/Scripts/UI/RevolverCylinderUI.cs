using UnityEngine;

public class RevolverCylinderUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RevolverShot revolver;

    [Header("Options")]
    [SerializeField] private bool invertScroll = false;

    private int lastRotation;
    private int lastRotationFrame = -1;

    /// <summary>
    /// Direction (+1 / -1) of the scroll-driven rotation made this frame, or 0 if the
    /// cylinder was not rotated by scrolling this frame (e.g. a bullet was used up).
    /// </summary>
    public int RotationThisFrame => lastRotationFrame == Time.frameCount ? lastRotation : 0;

    private void Update()
    {
        if (GameState.IsPaused) return;

        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Approximately(scroll, 0f)) return;

        bool down = scroll < 0f;
        if (invertScroll) down = !down;

        // Record the direction before rotating: RotateCylinder fires OnCylinderChanged
        // synchronously, and listeners (HudDrumRotation) read RotationThisFrame there.
        lastRotation = down ? 1 : -1;
        lastRotationFrame = Time.frameCount;
        revolver.RotateCylinder(lastRotation);
    }
}