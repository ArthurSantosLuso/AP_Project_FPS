public interface IConditionTarget
{
    // changed é null na sincronização inicial (OnEnable)
    void OnConditionChanged(Condition changed, int concluded, int total);
}
