using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Effects/Spawn Storm")]
public class SpawnStormEffect : BulletEffect
{
    [SerializeField] private GameObject stormPrefab;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float surfaceOffset = 1.5f; // Keeps the center out of walls
    [SerializeField] private float maxDrop = 20f;

    public override void Apply(in BulletHitContext ctx)
    {
        Vector3 position = ctx.Hit.point + ctx.Hit.normal * surfaceOffset;

        if (Physics.Raycast(position + Vector3.up * 0.1f, Vector3.down, out RaycastHit ground, maxDrop, groundMask, QueryTriggerInteraction.Ignore))
            position = ground.point;

        Instantiate(stormPrefab, position, Quaternion.identity);
    }
}
