using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Abilities/Hush")]
public class HushStormAbility : BulletAbility
{
    [SerializeField] private GameObject stormPrefab;
    [SerializeField] private LayerMask groundMask;

    public override void Activate(AbilityContext context)
    {
        // Spawn on the ground under the player
        Vector3 position = context.Owner.transform.position;

        if (Physics.Raycast(position + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 10f,
            groundMask, QueryTriggerInteraction.Ignore))
            position = hit.point;

        Instantiate(stormPrefab, position, Quaternion.identity);
    }
}
