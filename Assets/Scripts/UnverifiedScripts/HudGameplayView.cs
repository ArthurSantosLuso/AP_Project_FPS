using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rafael.Hud
{
    public sealed class HudGameplayView : MonoBehaviour
    {
        [SerializeField] private Image healthFill;
        //[SerializeField] private HudBrushFill dashFill;
        //[SerializeField] private HudBrushFill parryFill;
        // [SerializeField] private TMP_Text parryStatus;
        // [SerializeField] private TMP_Text healthNumber;
        [SerializeField] private TMP_Text ammoNumber;
        // [SerializeField] private TMP_Text ammoType;
        // [SerializeField] private TMP_Text ammoStatus;
        [SerializeField] private Image bullet;
        [SerializeField] private Image selectedRing;
        [SerializeField] private Image ammoElementMark;
        [SerializeField] private Sprite waterSilhouette;
        [SerializeField] private Sprite fireSilhouette;
        [SerializeField] private Sprite iceSilhouette;

        // Player fields
        private PlayerHealth _health;
        // private FirstPersonMovement _movement;
        // private ParryAbility _parry;
        private RevolverShot _revolver;

        // cooldowns are private, read via reflection (see link.xml)
        private const BindingFlags PRIVATE_FIELDS = BindingFlags.Instance | BindingFlags.NonPublic; 
        //private static readonly FieldInfo _DashTimer = typeof(FirstPersonMovement).GetField("_dashCooldownTimer", PRIVATE_FIELDS);
        //private static readonly FieldInfo _DashCooldown = typeof(FirstPersonMovement).GetField("dashCooldown", PRIVATE_FIELDS);
        //private static readonly FieldInfo _ParryTimer = typeof(ParryAbility).GetField("_parryTimer", PRIVATE_FIELDS);
        //private static readonly FieldInfo _ParryCooldown = typeof(ParryAbility).GetField("parryCooldown", PRIVATE_FIELDS);
        //private static readonly FieldInfo _CanParry = typeof(ParryAbility).GetField("_canParry", PRIVATE_FIELDS);
        private static readonly FieldInfo _NextShotTime = typeof(RevolverShot).GetField("_nextFireTime", PRIVATE_FIELDS);
        private static readonly FieldInfo _FireRate = typeof(RevolverShot).GetField("fireRate", PRIVATE_FIELDS);
        private Material _bulletMaterial;

        private void Awake()
        {
            if (bullet != null && bullet.material != null)
            {
                _bulletMaterial = new Material(bullet.material);
                bullet.material = _bulletMaterial;
            }
        }

        private void Start()
        {
            GameObject player = GameManager.Instance.PlayerLocalInstance;

            if (player != null)
            {
                _health = player.GetComponent<PlayerHealth>();
                // _movement = player.GetComponent<FirstPersonMovement>();
                // _parry = player.GetComponentInChildren<ParryAbility>();
                _revolver = player.GetComponentInChildren<RevolverShot>();
            }
        }

        private void LateUpdate()
        {
            if (GameState.IsPaused) return;

            if (_health != null)
            {
                float ratio = _health.MaxValue > 0f ? Mathf.Clamp01(_health.CurrentValue / _health.MaxValue) : 0f;
                healthFill.fillAmount = Mathf.Ceil(ratio * 5f) / 5f;
                // if (healthNumber != null) healthNumber.text = Mathf.CeilToInt(ratio * 5f) + " / 5";
            }
            //if (_movement != null && _DashTimer != null && _DashCooldown != null)
            //{
            //    float duration = (float)_DashCooldown.GetValue(_movement);
            //    float remaining = (float)_DashTimer.GetValue(_movement);
            //    dashFill.Amount = duration > 0f ? 1f - Mathf.Clamp01(remaining / duration) : 1f;
            //}
            //if (_parry != null && _CanParry != null && _ParryTimer != null && _ParryCooldown != null)
            //{
            //    bool ready = (bool)_CanParry.GetValue(_parry);
            //    float duration = (float)_ParryCooldown.GetValue(_parry);
            //    parryFill.Amount = ready || duration <= 0f ? 1f : Mathf.Clamp01((float)_ParryTimer.GetValue(_parry) / duration);
            //    parryFill.color = ready ? new Color(0.68f, 0.53f, 1f) : new Color(0.48f, 0.38f, 1f);
            //    if (parryStatus != null)
            //    {
            //        parryStatus.text = ready ? "READY" : "CHARGING";
            //        parryStatus.color = ready ? Color.white : new Color(0.8f, 0.75f, 1f);
            //    }
            //}
            if (_revolver == null) return;
            BulletData element = _revolver.GetBulletAt(0);
            int ammunition = _revolver.GetAmmoAt(0);
            ammoNumber.text = ammunition.ToString("00");
            ammoNumber.color = Color.white;
            bool hasAmmo = element != null && ammunition > 0;
            float nextShot = _NextShotTime != null ? (float)_NextShotTime.GetValue(_revolver) : 0f;
            float rate = _FireRate != null ? (float)_FireRate.GetValue(_revolver) : 0f;
            float shotInterval = rate > 0f ? 1f / rate : 0f;
            bool shotReady = hasAmmo && Time.time >= nextShot;
            bullet.fillAmount = !hasAmmo ? 0f : shotReady || shotInterval <= 0f ? 1f :
                1f - Mathf.Clamp01((nextShot - Time.time) / shotInterval);
            //if (ammoStatus != null)
            //{
            //    ammoStatus.text = !hasAmmo ? "NO AMMO" : shotReady ? "READY" : "CHARGING";
            //    ammoStatus.color = Colosr.white;
            //}
            Color tint = new Color(0.92f, 0.92f, 0.92f);
            string label = "EMPTY";
            Sprite silhouette = null;
            if (element != null)
            {
                string elementName = element.name.ToLowerInvariant();
                if (elementName.Contains("water")) { label = "WATER"; tint = new Color(0.04f, 0.65f, 1f); silhouette = waterSilhouette; }
                else if (elementName.Contains("fire")) { label = "FIRE"; tint = new Color(1f, 0.18f, 0.04f); silhouette = fireSilhouette; }
                else if (elementName.Contains("ice")) { label = "ICE"; tint = new Color(0.38f, 0.93f, 1f); silhouette = iceSilhouette; }
                else label = element.name.Replace("Bullet", "").ToUpperInvariant();
            }
            // ammoType.text = label;
            // ammoType.color = Color.Lerp(tint, Color.white, 0.4f);
            selectedRing.color = tint;
            if (ammoElementMark != null)
            {
                ammoElementMark.sprite = silhouette;
                ammoElementMark.enabled = silhouette != null;
            }
            if (_bulletMaterial != null)
            {
                _bulletMaterial.SetColor("_BodyColor", tint);
                _bulletMaterial.SetColor("_ShadowColor", tint * 0.45f);
                _bulletMaterial.SetColor("_EdgeColor", Color.Lerp(tint, Color.white, 0.7f));
            }
        }

        private void OnDestroy()
        {
            if (_bulletMaterial != null) Destroy(_bulletMaterial);
        }
    }
}
