using UnityEngine;
using UnityEngine.SceneManagement;

public class Cheats : PausableMonoBehaviour
{
    [Header("Health Cheats Config")]
    [SerializeField] private KeyCode invulnerabilityKey;
    [SerializeField] private KeyCode damageSelfKey;
    [SerializeField] private int damageSelfAmount;
    [Header("Bullets Cheat Config")]
    [SerializeField] private KeyCode addAmmoKey;
    [SerializeField] private BulletData fireBullet;
    [SerializeField] private BulletData waterBullet;
    [SerializeField] private BulletData iceBullet;
    [Header("Level Cheat")]
    [SerializeField] private KeyCode forceOpenKey;
    [SerializeField] private GameObject ForceOpen;
    [SerializeField] private GameObject hush;

    private PlayerHealth _health;
    private RevolverShot _revolver;

    private void Start()
    {
        _health = GetComponent<PlayerHealth>();
        _revolver = GetComponentInChildren<RevolverShot>();
        _revolver.AddAmmo(waterBullet, 99);
    }

    private void Update()
    {
        if (Input.GetKeyDown(addAmmoKey) && _revolver != null)
        {
            _revolver.AddAmmo(fireBullet, 6);
            _revolver.AddAmmo(waterBullet, 10);
            _revolver.AddAmmo(iceBullet, 6);
        }

        if (Input.GetKeyDown(invulnerabilityKey) && _health != null)
        {
            _health.ToggleInvulnerability();
        }

        if (Input.GetKeyDown(damageSelfKey) && _health != null)
        {
            _health.DamageNoStagger(damageSelfAmount);
        }

        if (Input.GetKeyDown(forceOpenKey))
        {
            ForceOpen.SetActive(false);
        }

        if (Input.GetKeyDown(KeyCode.F8))
        {
            SceneManager.LoadScene(0);
        }

        if (Input.GetKeyDown(KeyCode.F10))
        {
            hush.SetActive(!hush.activeSelf);
        }
    }
}
