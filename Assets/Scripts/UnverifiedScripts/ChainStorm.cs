using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChainStorm : MonoBehaviour
{
    [Header("Area")]
    [SerializeField] private float radius = 10f;
    [SerializeField] private float centerHeight = 2f;   // Central point where the chains are going to point at
    [SerializeField] private LayerMask geometry;        // Layer of allowed geometry (Building, ground, ...)
    [SerializeField] private int randomRays = 25;
    [SerializeField] private int floorChains = 10;      // Always aimed at the floor
    [SerializeField] private float coreRadius = 1.5f;   // Chains end around the centre, not all on one point

    [Header("Chain")]
    [SerializeField] private GameObject chainPrefab;
    [SerializeField] private Vector3 modelAxis = Vector3.up;
    [SerializeField] private float segmentLength = 1f;
    [SerializeField] private float duration = 0.35f;
    [SerializeField] private float maxDelay = 0.5f;

    [Header("Particles")]
    [SerializeField] private ParticleSystem rockBurst;
    [SerializeField] private int rocksPerChain = 10;
    [SerializeField] private ParticleSystem dust;
    [SerializeField] private int dustPerChain = 8;

    // This in-line private class stores Chain info, its a helper for the effect
    private class Chain
    {
        public GameObject root;
        public readonly List<Transform> segments = new List<Transform>();
        public Vector3 hitPoint, normal;
        public float length, delay;
        public bool burst;
    }

    private readonly List<Chain> _chains = new List<Chain>();

    private Vector3 Center => transform.position + Vector3.up * centerHeight;

    private void OnEnable() => StartCoroutine(Erupt());

    private void OnDisable()
    {
        foreach (Chain chain in _chains) Destroy(chain.root);
        _chains.Clear();
    }

    private IEnumerator Erupt()
    {
        // Wait the ability spawner position it first
        yield return null;

        CastChains();

        float time = 0f;
        while (time < maxDelay + duration)
        {
            time += Time.deltaTime;
            foreach (Chain chain in _chains) Animate(chain, time);
            yield return null;
        }
    }

    private void CastChains()
    {
        // Spread the rays evenly around the centre, with a random start
        float startAngle = Random.Range(0f, 360f);

        for (int i = 0; i < randomRays; i++)
        {
            float angle = (startAngle + i * 137.5f + Random.Range(-15f, 15f)) * Mathf.Deg2Rad;
            float y = Random.Range(-0.6f, 0.8f); // -1 is straight down, 1 is straight up
            float flat = Mathf.Sqrt(1f - y * y);

            var direction = new Vector3(Mathf.Cos(angle) * flat, y, Mathf.Sin(angle) * flat);
            TryAddChain(CorePoint(), direction);
        }

        // Find the floor, then aim at random spots on it that are inside the range
        if (!Physics.Raycast(Center, Vector3.down, out RaycastHit floor, radius,
                geometry, QueryTriggerInteraction.Ignore))
            return;

        float floorRadius = Mathf.Sqrt(radius * radius - floor.distance * floor.distance) * 0.95f;

        for (int i = 0; i < floorChains; i++)
        {
            // One chain per slice of the circle, so they can't bunch up on one side
            float angle = (startAngle + (i + Random.value) * 360f / floorChains) * Mathf.Deg2Rad;
            float distance = floorRadius * Random.Range(0.3f, 1f);
            Vector3 target = floor.point + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * distance;

            Vector3 origin = CorePoint();
            TryAddChain(origin, (target - origin).normalized);
        }
    }

    // A random point around the centre, kept above the centre's lower half
    private Vector3 CorePoint()
    {
        Vector3 offset = Random.insideUnitSphere * coreRadius;
        offset.y = Mathf.Max(offset.y, -centerHeight * 0.5f);
        return Center + offset;
    }

    private void TryAddChain(Vector3 origin, Vector3 direction)
    {
        if (!Physics.Raycast(origin, direction, out RaycastHit hit, radius,
                geometry, QueryTriggerInteraction.Ignore))
            return;

        var chain = new Chain
        {
            root = new GameObject("Chain"),
            hitPoint = hit.point,
            normal = hit.normal,
            length = hit.distance,
            delay = Random.Range(0f, maxDelay)
        };

        // The root sits on the surface with its forward pointing at the centre
        chain.root.transform.SetPositionAndRotation(hit.point, Quaternion.LookRotation(-direction));
        chain.root.transform.SetParent(transform, true);

        Quaternion alignment = Quaternion.FromToRotation(modelAxis, Vector3.forward) * chainPrefab.transform.rotation;

        int count = Mathf.CeilToInt(hit.distance / segmentLength);
        for (int i = 0; i < count; i++)
        {
            Transform segment = Instantiate(chainPrefab, chain.root.transform).transform;
            segment.localRotation = alignment;
            segment.gameObject.SetActive(false);
            chain.segments.Add(segment);
        }

        _chains.Add(chain);
    }

    private void Animate(Chain chain, float time)
    {
        if (time < chain.delay) return;

        if (!chain.burst)
        {
            chain.burst = true;
            Burst(rockBurst, rocksPerChain, chain);
            Burst(dust, dustPerChain, chain);
        }

        float t = Mathf.Clamp01((time - chain.delay) / duration);
        float buried = chain.length * (1f - EaseOutBack(t));

        for (int i = 0; i < chain.segments.Count; i++)
        {
            // Segment 0 is the tip that ends up at the centre
            float z = chain.length - (i + 0.5f) * segmentLength - buried;
            chain.segments[i].localPosition = new Vector3(0f, 0f, z);
            chain.segments[i].gameObject.SetActive(z >= 0f); // hidden until out of the surface
        }
    }

    private static void Burst(ParticleSystem particles, int count, Chain chain)
    {
        if (particles == null) return;

        particles.transform.SetPositionAndRotation(chain.hitPoint, Quaternion.LookRotation(chain.normal));
        particles.Emit(count);
    }

    private static float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float p = t - 1f;
        return 1f + c3 * p * p * p + c1 * p * p;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(Center, radius);
    }
}