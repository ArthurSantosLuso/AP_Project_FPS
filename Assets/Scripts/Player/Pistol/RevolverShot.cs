using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RevolverShot : Ability, IAmmoReceiver
{
    [Header("References")]
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform shotPoint;
    [SerializeField] private PistolShootVFX shootVFX;

    [Header("Firing")]
    [SerializeField] private float fireRate = 2f;

    [Header("Aiming")]
    [SerializeField] private Camera aimCamera;
    [SerializeField] private LayerMask aimMask = -0;
    [SerializeField] private float maxAimDistance = 100f;

    [Header("Collecting")]
    [SerializeField] private bool equipOnCollect = true;

    [Header("Revolver Configuration")]
    [Tooltip("Number of slots (different bullet types) in the cylinder")]
    [SerializeField] private int cylinderSize = 6;

    [Header("Absorb Effect")]
    [Tooltip("Where collected bullets fly towards. Defaults to this transform.")]
    [SerializeField] private Transform absorbPoint;

    public Transform AbsorbPoint => absorbPoint != null ? absorbPoint : transform;

    private float _nextFireTime;
    private Coroutine _burst;
    private List<BulletData> _slots = new List<BulletData>();
    private Dictionary<BulletData, int> _ammo = new Dictionary<BulletData, int>();

    public event Action OnCylinderChanged;

    private void Awake()
    {
        if (shotPoint == null) shotPoint = transform;
        if (aimCamera == null) aimCamera = Camera.main;

        _slots = new List<BulletData>();
        _ammo = new Dictionary<BulletData, int>();
    }

    public BulletData GetBulletAt(int slotIndex) => slotIndex < _slots.Count ? _slots[slotIndex] : null;

    public int GetAmmoAt(int slotIndex)
    {
        BulletData data = GetBulletAt(slotIndex);
        return data != null && _ammo.TryGetValue(data, out int amount) ? amount : 0;
    }

    public int GetAmmo(BulletData data) =>
        data != null && _ammo.TryGetValue(data, out int amount) ? amount : 0;

    /// <summary>
    /// Get the rotation of the shot.
    /// If it identifies a target, put the bullet rotation to the target direction.
    /// </summary>
    /// <returns></returns>
    private Quaternion GetShotRotation()
    {
        Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        Vector3 target = Physics.Raycast(ray, out RaycastHit hit, maxAimDistance, aimMask, QueryTriggerInteraction.Ignore)
            ? hit.point
            : ray.GetPoint(maxAimDistance);

        Vector3 dir = target - shotPoint.position;
        return dir.sqrMagnitude > 0.001f ? Quaternion.LookRotation(dir) : shotPoint.rotation;
    }

    private Bullet Launch(BulletData data)
    {
        // Call Method to trigger VFX
        shootVFX.TriggerVFX();

        // Instantiate and store bullet game object
        GameObject go = Instantiate(data.bulletPrefab);
        // Setup the bullet
        Bullet bullet = go.GetComponent<Bullet>();
        bullet.SetupBullet(data, shotPoint.position, GetShotRotation(), gameObject);
        return bullet;
    }

    /// <summary>
    /// Instantiate and setup the bullet.
    /// </summary>
    private void SpawnBullet()
    {
        // Get the bullet data
        BulletData bulletData = _slots[0];
        // The slot stays in the cylinder even at 0
        _ammo[bulletData]--;

        Launch(bulletData);

        if (_ammo[bulletData] <= 0)
            SelectNextBulletWithAmmo();

        OnCylinderChanged?.Invoke();
    }

    public void FireProjectile(BulletData projectile)
    {
        Launch(projectile);
        AlertNearbyEnemies();
        SlowMotion.Instance.End();
    }

    /// <summary>
    /// Fires one bullet with extra damage and area.
    /// </summary>
    public void FireCharged(BulletData data, float bonusDamage, float bonusRadius)
    {
        Launch(data).SetCharge(bonusDamage, bonusRadius);
        AlertNearbyEnemies();
        SlowMotion.Instance.End();
    }

    /// <summary>
    /// Fires every round of this bullet type, one after another.
    /// </summary>
    public void StartBurst(BulletData data, float shotsPerSecond)
    {
        if (_burst != null || GetAmmo(data) <= 0) return;

        // Blocks shooting, weapon swap and other abilities
        owner.ChangeState(Character.State.UsingAbility);
        _burst = StartCoroutine(BurstRoutine(data, 1f / shotsPerSecond));
    }

    private IEnumerator BurstRoutine(BulletData data, float interval)
    {
        float timer = interval; // first shot is immediate

        while (GetAmmo(data) > 0)
        {
            if (!GameState.IsPaused)
            {
                timer += Time.unscaledDeltaTime;

                if (timer >= interval)
                {
                    timer -= interval;

                    _ammo[data]--;
                    Launch(data);
                    PlayActionAudio();
                    AlertNearbyEnemies();
                    SlowMotion.Instance.End();
                    OnCylinderChanged?.Invoke();

                    if (GetAmmo(data) <= 0) break;
                }
            }

            yield return null;
        }

        StopBurst();
    }

    /// <summary>
    /// Stops the burst, if one is running. Unfired rounds stay in the cylinder.
    /// </summary>
    public void StopBurst()
    {
        if (_burst == null) return;

        StopCoroutine(_burst);
        _burst = null;
        owner.ChangeState(Character.State.Normal);

        // Move on if the current slot is now empty
        if (GetAmmoAt(0) == 0)
            SelectNextBulletWithAmmo();
    }

    private void OnDisable() => StopBurst();

    public override void Perform()
    {
        // Verify if can shot
        if (CanAttack())
        {
            // Set next shot time
            _nextFireTime = Time.unscaledTime + 1f / fireRate;
            // Spawn bullet call
            SpawnBullet();
            // Play the shot audio
            PlayActionAudio();
            // Alert nearby enemies that a shot was fired
            AlertNearbyEnemies();

            SlowMotion.Instance.End();
        }
        else
        {
            // Just play audio when out of ammo
            if (GetAmmoAt(0) == 0)
                PlayActionFailedAudio();

            Debug.Log("Cant shot!");
        }
    }

    protected override bool CanAttack()
    {
        if (GetBulletAt(0) == null) return false;
        // No shooting while holding an ability
        if (owner.CharacterState == Character.State.UsingAbility) return false;
        // Player cannot shot if has no ammo or the time for next shot is not full yet
        if (Time.unscaledTime < _nextFireTime || GetAmmoAt(0) < 1) return false;
        else return true;
    }

    public void ConsumeAmmo(int amount)
    {
        BulletData data = GetBulletAt(0);
        if (data == null || amount <= 0) return;

        _ammo[data] = (int)MathF.Max(0, _ammo[data] - amount);

        if (_ammo[data] == 0)
            SelectNextBulletWithAmmo();

        OnCylinderChanged?.Invoke();
    }

    public void AddAmmo(BulletData type, int amount = 1)
    {
        if (!_ammo.ContainsKey(type))
        {
            // no free hole
            if (_slots.Count >= cylinderSize) return;
            _slots.Add(type);
            _ammo[type] = 0;
        }

        int added = Mathf.Min(amount, type.maxAmmo - _ammo[type]);
        if (added <= 0) return;

        _ammo[type] += added;

        OnCylinderChanged?.Invoke();

        if (equipOnCollect)
            EquipBullet(type);
    }

    public void RotateCylinder(int direction)
    {
        if (_slots.Count < 2) return;

        if (direction > 0)
        {
            BulletData first = _slots[0];
            _slots.RemoveAt(0);
            _slots.Add(first);
        }
        else
        {
            BulletData last = _slots[_slots.Count - 1];
            _slots.RemoveAt(_slots.Count - 1);
            _slots.Insert(0, last);
        }
        OnCylinderChanged?.Invoke();
    }

    private void SelectNextBulletWithAmmo()
    {
        int steps = -1;
        for (int i = 1; i < _slots.Count; i++)
        {
            if (GetAmmo(_slots[i]) > 0)
            {
                steps = i;
                break;
            }
        }

        if (steps < 0) return;

        for (int i = 0; i < steps; i++)
            RotateCylinder(1);
    }

    public void EquipBullet(BulletData type)
    {
        int index = _slots.IndexOf(type);
        if (index <= 0) return; // Not in the cylinder, or already equipped;

        int count = _slots.Count;
        if (index <= count / 2)
        {
            for (int i = 0; i < index; i++)
                RotateCylinder(1);
        }
        else
        {
            for (int i = 0; i < count - index; i++)
                RotateCylinder(-1);
        }
    }
    private void AlertNearbyEnemies()
    {
        foreach (EnemyAI enemy in FindObjectsByType<EnemyAI>(FindObjectsSortMode.None))
            enemy.OnHeardShot(transform.position);

        foreach (SniperAI sniper in FindObjectsByType<SniperAI>(FindObjectsSortMode.None))
            sniper.OnHeardShot(transform.position);
    }
}