using UnityEngine;
using static Unity.Collections.AllocatorManager;

public class UniversalAttraction : MonoBehaviour
{
    [Header("Pull Animation")]
    [SerializeField] private float pullDuration = 0.5f;
    [Tooltip("X = normalized time (0-1), Y = pull strength (0-1)")]
    [SerializeField] private AnimationCurve pullCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Shader Settings")]
    [Min(0.001f)]
    [SerializeField] private float radius = 2000f;
    [Min(0.01f)]
    [SerializeField] private float falloff = 0.001f;

    [SerializeField] private Renderer[] targetRenderers;

    //shader graph ids

    private static readonly int AttractorID = Shader.PropertyToID("_AttractorWS");
    private static readonly int StrengthID = Shader.PropertyToID("_PullStrength");
    private static readonly int RadiusID = Shader.PropertyToID("_Radius");
    private static readonly int FalloffID = Shader.PropertyToID("_Falloff");

    private MaterialPropertyBlock _block;
    private Transform _attractorPoint;
    private float _pullTime;
    private bool _pulling = false;

    private void Awake()
    {
        _block = new MaterialPropertyBlock();

        if (targetRenderers == null || targetRenderers.Length == 0)
            targetRenderers = GetComponentsInChildren<Renderer>();

        ApplyToRenderers(pullCurve.Evaluate(0f));
    }

    public void SetAttractionPoint(Transform target)
    {
        _attractorPoint = target;
        _pullTime = 0f;
        _pulling = true;
    }

    private void LateUpdate()
    {
        if (!_pulling || _attractorPoint == null) return;

        _pullTime += Time.deltaTime;
        float t = Mathf.Clamp01(_pullTime / pullDuration);

        ApplyToRenderers(pullCurve.Evaluate(t));

        if (t >= 1f) _pulling = false;
    }

    private void ApplyToRenderers(float strength)
    {
        foreach (Renderer rend in targetRenderers)
        {
            if (rend == null) continue;

            rend.GetPropertyBlock(_block);

            if (_attractorPoint != null)
                _block.SetVector(AttractorID, _attractorPoint.position);
            _block.SetFloat(StrengthID, strength);
            _block.SetFloat(RadiusID, radius);
            _block.SetFloat(FalloffID, falloff);

            rend.SetPropertyBlock(_block);
        }
    }
}
