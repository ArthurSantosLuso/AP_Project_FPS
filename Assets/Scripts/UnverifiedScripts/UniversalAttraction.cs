
using UnityEngine;

public class UniversalAttraction : MonoBehaviour
{
    [SerializeField] private Transform attractorPoint;
    [Range(0f, 1f)]
    [SerializeField] private float pullStrength = 0f;
    [SerializeField] private float pullDuration = 0.5f;
    [Min(0.001f)]
    [SerializeField] private float radius = 2000f;
    [Min(0.01f)]
    [SerializeField] private float falloff = 0.001f;
    [SerializeField] private Renderer[] targetRenderers;


    //shader graph ids
    private MaterialPropertyBlock block;

    private static readonly int AttractorID = Shader.PropertyToID("_AttractorWS");
    private static readonly int StrengthID = Shader.PropertyToID("_PullStrength");
    private static readonly int RadiusID = Shader.PropertyToID("_Radius");
    private static readonly int FalloffID = Shader.PropertyToID("_Falloff");

    private float _pullTime;
    private bool _pulling = false;

    private void Awake()
    {
        block = new MaterialPropertyBlock();

        if (targetRenderers == null || targetRenderers.Length == 0)
            targetRenderers = GetComponentsInChildren<Renderer>();

        foreach (Renderer rend in targetRenderers)
        {
            if (rend == null) continue;

            rend.GetPropertyBlock(block);

            block.SetFloat(StrengthID, pullStrength);
            block.SetFloat(RadiusID, radius);
            block.SetFloat(FalloffID, falloff);

            rend.SetPropertyBlock(block);
        }
    }

    public void SetAttractionPoint(Transform target)
    {
        attractorPoint = target;
        _pullTime = 0f;
        _pulling = true;
    }

    private void LateUpdate()
    {
        if (!_pulling || attractorPoint == null) return;

        _pullTime += Time.deltaTime;
        float t = Mathf.Clamp01(_pullTime / pullDuration);
        pullStrength = t;

        foreach (Renderer rend in targetRenderers)
        {
            if (rend == null) continue;

            rend.GetPropertyBlock(block);

            block.SetVector(AttractorID, attractorPoint.position);
            block.SetFloat(StrengthID, pullStrength);
            block.SetFloat(RadiusID, radius);
            block.SetFloat(FalloffID, falloff);

            rend.SetPropertyBlock(block);
        }
    }
}
