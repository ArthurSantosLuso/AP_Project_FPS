using UnityEngine;
using System.Collections.Generic;

public class ParalysisZone : MonoBehaviour
{
    [SerializeField] private float radius = 10f; // should be the same as ChainStorm.cs
    [SerializeField] private float lifeTime = 4f;
    [SerializeField] private LayerMask enemyMask;

    // Each enemy is frozen once, so damage can still break them free
    private readonly HashSet<IFreezable> _caught = new();
    private float _age;

    private void Update()
    {
        if (GameState.IsPaused) return;

        _age += Time.deltaTime;

        if (_age >= lifeTime)
        {
            Destroy(gameObject);
            return;
        }

        // Search for freezables inside the ability area
        foreach (Collider col in Physics.OverlapSphere(transform.position, radius, enemyMask))
        {
            IFreezable target = col.GetComponentInParent<IFreezable>();

            if (target != null && _caught.Add(target))
                target.Freeze(lifeTime - _age);
        }
    }
}
