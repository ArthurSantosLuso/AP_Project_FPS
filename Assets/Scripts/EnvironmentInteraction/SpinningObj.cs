using UnityEngine;

[RequireComponent(typeof(LocalRotator))]
public class SpinningObj : EnviromentalInteraction
{
    [SerializeField] 
    private Vector3 stoppingRotation;

    private LocalRotator _localRotator;

    private void Start()
    {
        _localRotator = GetComponent<LocalRotator>();
    }

    protected override void Interact(Character entity = null)
    {
        _localRotator.ForceRotation();
    }
}
