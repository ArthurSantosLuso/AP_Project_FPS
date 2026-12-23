using System.Collections;
using UnityEngine;

// Put this on the parent of the chains (HushAbility).
// Place the chains in their FINAL (fully out) pose. They start buried and shoot out.
public class ChainEruption : MonoBehaviour
{
    private enum Axis { LocalX, LocalY, LocalZ, WorldUp }

    [Tooltip("The axis that runs along the length of the chain")]
    [SerializeField] private Axis axis = Axis.LocalY;
    [SerializeField] private float distance = 5f;    // how far below they start
    [SerializeField] private float duration = 0.35f; // time for one chain to come out
    [SerializeField] private float maxDelay = 0.5f;  // random stagger between chains

    [Header("Particles")]
    [SerializeField] private ParticleSystem rockBurst;
    [SerializeField] private int rocksPerChain = 10;
    [SerializeField] private ParticleSystem dust;

    private Transform[] chains;
    private Vector3[] endPositions;

    private void Awake()
    {
        // Every child is a chain, except the ones used for particles
        var found = new System.Collections.Generic.List<Transform>();
        foreach (Transform child in transform)
        {
            bool isEffect = child.GetComponent<ParticleSystem>() != null
                || (rockBurst != null && rockBurst.transform.IsChildOf(child));

            if (!isEffect) found.Add(child);
        }

        chains = found.ToArray();
        endPositions = new Vector3[chains.Length];

        for (int i = 0; i < chains.Length; i++)
            endPositions[i] = chains[i].localPosition;
    }

    // Replays every time the object is enabled
    private void OnEnable() => StartCoroutine(Erupt());

    private IEnumerator Erupt()
    {
        var starts = new Vector3[chains.Length];
        var delays = new float[chains.Length];
        var groundPoints = new Vector3[chains.Length];
        var burstDone = new bool[chains.Length];

        for (int i = 0; i < chains.Length; i++)
        {
            Vector3 dir = axis switch
            {
                Axis.LocalX => chains[i].right,
                Axis.LocalY => chains[i].up,
                Axis.LocalZ => chains[i].forward,
                _ => Vector3.up
            };

            // If that axis points into the ground, flip it
            if (Vector3.Dot(dir, Vector3.up) < 0f) dir = -dir;

            // Where the chain crosses the ground (the height of this object)
            Vector3 end = transform.TransformPoint(endPositions[i]);
            groundPoints[i] = end - dir * ((end.y - transform.position.y) / Mathf.Max(dir.y, 0.1f));

            starts[i] = endPositions[i] - transform.InverseTransformVector(dir * distance);
            delays[i] = Random.Range(0f, maxDelay);
            chains[i].localPosition = starts[i];
        }

        for (float time = 0f; time < maxDelay + duration; time += Time.deltaTime)
        {
            for (int i = 0; i < chains.Length; i++)
            {
                float t = Mathf.Clamp01((time - delays[i]) / duration);
                chains[i].localPosition = Vector3.LerpUnclamped(starts[i], endPositions[i], EaseOutBack(t));

                if (rockBurst != null && !burstDone[i] && time >= delays[i])
                {
                    burstDone[i] = true;
                    rockBurst.transform.position = groundPoints[i];
                    rockBurst.Emit(rocksPerChain);
                    dust.Play();
                }
            }
            yield return null;
        }

        for (int i = 0; i < chains.Length; i++)
            chains[i].localPosition = endPositions[i];
    }

    // Shoots out, overshoots a little, then settles
    private static float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float p = t - 1f;
        return 1f + c3 * p * p * p + c1 * p * p;
    }
}