using UnityEngine;
using System.Collections.Generic;

public class ConditionWall : MonoBehaviour
{
    [SerializeField] private bool shouldBeDestroyedToCount = true;
    [SerializeField] private List<Condition> conditions;
    [SerializeField] private List<MonoBehaviour> targets; //Rever mais tarde
    [SerializeField] private float disableDelay = 2f; //Rsever mais tarde

    private int concludedCount;

    private void OnEnable()
    {
        concludedCount = 0;
        foreach (Condition condition in conditions)
        {
            if (condition.IsConcluded) concludedCount++;
            condition.OnConcluded += HandleConditionChanged;
        }
        NotifyTargets(null); //Rever mais tarde
        CheckAll();
    }

    private void OnDisable()
    {
        foreach (Condition condition in conditions)
            if (condition != null) condition.OnConcluded -= HandleConditionChanged;
    }

    private void HandleConditionChanged(Condition condition)
    {
        concludedCount += condition.IsConcluded ? 1 : -1;
        NotifyTargets(condition); //Rever mais tarde
        CheckAll();
    }

    private void CheckAll()
    {
        if (concludedCount >= conditions.Count)
        {
            gameObject.SetActive(false);
            Invoke(nameof(DisableWall), disableDelay); //Rever mais tarde
        }
    }

    private void NotifyTargets(Condition changed)
    {
        foreach (MonoBehaviour mb in targets)
            if (mb is IConditionTarget target)
                target.OnConditionChanged(changed, concludedCount, conditions.Count);
    }

    private void DisableWall() => gameObject.SetActive(false); //Rever mais tarde
}
