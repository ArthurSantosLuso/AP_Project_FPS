using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Put this on the ability root. Chains burst out of nearby geometry toward the centre.
public class ChainStorm : MonoBehaviour
{
    [Header("Area")]
    [SerializeField] private float radius = 10f;
    [SerializeField] private float centerHeight = 2f;   // where the chains meet, above this object
    [SerializeField] private LayerMask geometry;        // ground and buildings ONLY
    [SerializeField] private int randomRays = 25;       // any direction
    [SerializeField] private int floorChains = 10;      // always aimed at the floor

    [Header("Chain")]
    [SerializeField] private GameObject chainPrefab;    // one straight segment
    [SerializeField] private Vector3 modelAxis = Vector3.up; // axis along the model's length
    [SerializeField] private float segmentLength = 1f;
    [SerializeField] private float duration = 0.35f;
    [SerializeField] private float maxDelay = 0.5f;

    [Header("Particles (children of this object)")]
    [SerializeField] private ParticleSystem rockBurst;
    [SerializeField] private int rocksPerChain = 10;
    [SerializeField] private ParticleSystem dust;
    [SerializeField] private int dustPerChain = 8;

    private class Chain
    {
        public GameObject root;
        public readonly List<Transform> segments = new List<Transform>();
        public Vector3 hitPoint, normal;
        public float length, delay;
        public bool burst;
    }

    private readonly List<Chain> chains = new List<Chain>();

    private Vector3 Center => transform.position + Vector3.up * centerHeight;

    private void OnEnable() => StartCoroutine(Erupt());

    private void OnDisable()
    {
        foreach (Chain chain in chains) Destroy(chain.root);
        chains.Clear();
    }

    private IEnumerator Erupt()
    {
        yield return null; // lets whoever spawned the ability position it first

        CastChains();

        float time = 0f;
        while (time < maxDelay + duration)
        {
            time += Time.deltaTime;
            foreach (Chain chain in chains) Animate(chain, time);
            yield return null;
        }
    }

    private void CastChains()
    {
        for (int i = 0; i < randomRays; i++)
            TryAddChain(Random.onUnitSphere);

        // Find the floor, then aim at random spots on it that are inside the range
        if (!Physics.Raycast(Center, Vector3.down, out RaycastHit floor, radius,
                geometry, QueryTriggerInteraction.Ignore))
            return;

        float floorRadius = Mathf.Sqrt(radius * radius - floor.distance * floor.distance) * 0.95f;

        for (int i = 0; i < floorChains; i++)
        {
            Vector2 spot = Random.insideUnitCircle * floorRadius;
            Vector3 target = floor.point + new Vector3(spot.x, 0f, spot.y);
            TryAddChain((target - Center).normalized);
        }
    }

    private void TryAddChain(Vector3 direction)
    {
        if (!Physics.Raycast(Center, direction, out RaycastHit hit, radius,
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

        Quaternion alignment = Quaternion.FromToRotation(modelAxis, Vector3.forward)
                               * chainPrefab.transform.rotation;

        int count = Mathf.CeilToInt(hit.distance / segmentLength);
        for (int i = 0; i < count; i++)
        {
            Transform segment = Instantiate(chainPrefab, chain.root.transform).transform;
            segment.localRotation = alignment;
            segment.gameObject.SetActive(false);
            chain.segments.Add(segment);
        }

        chains.Add(chain);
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
