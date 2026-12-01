using UnityEngine;

public class CollectBulletOnInteract : Interactable
{
    [Header("Collect Settings")]
    [SerializeField] private BulletData bulletToCollect;
    [SerializeField] private int amountToAdd;
    [SerializeField] private AudioClip collectAudio;
    [SerializeField] private bool breakWhenCollect = true;
    [SerializeField] private UniversalAttraction attraction;
    [SerializeField] private float absorbDuration = 0.5f;

    private bool _collected;

    public override void TryInteract(Character entity = null)
    {
        if (entity == null) return;
        Interact(entity);
    }

    protected override void Interact(Character entity = null)
    {
        if (_collected) return;

        IAmmoReceiver receiver = entity.GetComponentInChildren<IAmmoReceiver>();
        if (receiver == null)
        {
            Debug.Log("receiver is null");
            return;
        }

        _collected = true;
        receiver.AddAmmo(bulletToCollect, amountToAdd);

        if (collectAudio != null)
            AudioManager.Instance.PlaySound(collectAudio);

        if (!breakWhenCollect) return;

        HidePrompt();

        // Stop it from being targeted again while it animates
        foreach (var col in GetComponentsInChildren<Collider>())
            col.enabled = false;

        if (attraction != null)
        {
            attraction.SetAttractionPoint(receiver.AbsorbPoint);
            Destroy(gameObject, absorbDuration);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
