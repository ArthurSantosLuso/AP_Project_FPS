using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class HudDrumRotation : MonoBehaviour
{
    [SerializeField] private RevolverShot revolver;
    [SerializeField] private RectTransform artwork;
    [SerializeField] private Image[] chamberIcons = new Image[6];
    [SerializeField] private Image[] chamberFills = new Image[6];
    [SerializeField] private TMP_Text ammoNumber;
    [SerializeField, Min(0.01f)] private float rotationDuration = 0.16f;

    private readonly BulletData[] previous = new BulletData[6];
    private readonly BulletData[] chambers = new BulletData[6];
    private readonly BulletData[] current = new BulletData[6];
    private RevolverCylinderUI cylinderUI;
    private BulletData selected;
    private Quaternion restingRotation;
    private float angle, startAngle, targetAngle, elapsed, duration;
    private bool listening;

    private void OnEnable()
    {
        if (artwork == null || revolver == null) return;
        ResolveFills();
        cylinderUI = GetComponent<RevolverCylinderUI>();
        restingRotation = artwork.localRotation;
        angle = startAngle = targetAngle = 0f;
        duration = elapsed = rotationDuration;
        selected = null;
        System.Array.Clear(chambers, 0, chambers.Length);
        System.Array.Clear(previous, 0, previous.Length);
        RefreshInventory(false);
        revolver.OnCylinderChanged += OnCylinderChanged;
        listening = true;
    }

    private void Start() => RefreshInventory(false);

    private void OnDisable()
    {
        if (!listening) return;
        if (revolver != null) revolver.OnCylinderChanged -= OnCylinderChanged;
        if (artwork != null) artwork.localRotation = restingRotation;
        foreach (Image icon in chamberIcons)
            if (icon != null) { icon.sprite = null; icon.enabled = false; }
        if (chamberFills != null)
            foreach (Image fill in chamberFills)
                if (fill != null) { fill.sprite = null; fill.enabled = false; }
        listening = false;
    }

    private void OnCylinderChanged() => RefreshInventory(true);

    private void RefreshInventory(bool animate)
    {
        if (revolver == null || artwork == null) return;
        for (int i = 0; i < current.Length; i++) current[i] = revolver.GetBulletAt(i);
        // each element keeps its chamber
        for (int i = 0; i < chambers.Length; i++)
            if (chambers[i] != null && System.Array.IndexOf(current, chambers[i]) < 0) chambers[i] = null;
        foreach (BulletData data in current)
        {
            if (data == null || System.Array.IndexOf(chambers, data) >= 0) continue;
            int free = System.Array.IndexOf(chambers, null);
            if (free >= 0) chambers[free] = data;
        }
        for (int i = 0; i < chamberIcons.Length && i < chambers.Length; i++)
        {
            if (chamberIcons[i] == null) continue;

            BulletData data = chambers[i];
            Sprite sprite = data != null ? data.bulletIcon : null;

            // Back icon (dim)
            chamberIcons[i].sprite = sprite;
            chamberIcons[i].enabled = sprite != null;

            // Front icon (fills with ammo)
            Image fill = chamberFills[i];
            if (fill == null) continue;

            fill.sprite = sprite;
            fill.enabled = sprite != null;

            if (data != null)
            {
                fill.type = Image.Type.Filled;
                fill.fillMethod = Image.FillMethod.Vertical;
                fill.fillOrigin = (int)Image.OriginVertical.Bottom;
                fill.fillAmount = data.maxAmmo > 0
                    ? Mathf.Clamp01((float)revolver.GetAmmo(data) / data.maxAmmo)
                    : 0f;
            }
        }
        BulletData next = current[0];
        if (next != null && (next != selected || !animate))
        {
            float goal = System.Array.IndexOf(chambers, next) * (360f / chambers.Length);
            if (!animate || selected == null)
            {
                angle = startAngle = targetAngle = goal;
                elapsed = duration;
                artwork.localRotation = restingRotation * Quaternion.Euler(0f, 0f, angle);
            }
            else
            {
                int direction = SelectionDirection();
                float delta = direction > 0 ? Mathf.Repeat(goal - targetAngle, 360f) :
                    -Mathf.Repeat(targetAngle - goal, 360f);
                startAngle = angle;
                targetAngle += delta;
                duration = rotationDuration * Mathf.Clamp(Mathf.Abs(targetAngle - startAngle) / 60f, 1f, 2f);
                elapsed = 0f;
            }
        }
        selected = next;
        System.Array.Copy(current, previous, current.Length);
    }

    private int SelectionDirection()
    {
        int count = 0;
        while (count < previous.Length && previous[count] != null) count++;
        bool forward = count > 1, backward = count > 1;
        for (int i = 0; i < previous.Length; i++)
        {
            if (i < count)
            {
                forward &= current[i] == previous[(i + 1) % count];
                backward &= current[i] == previous[(i + count - 1) % count];
            }
            else if (current[i] != null) forward = backward = false;
        }
        // Ambiguous order (e.g. only two bullets): trust the scroll direction reported by the input script.
        if (forward && backward && cylinderUI != null && cylinderUI.RotationThisFrame != 0)
            return cylinderUI.RotationThisFrame;
        return forward ? 1 : -1;
    }

    private void Update()
    {
        if (GameState.IsPaused) return;

        // Every frame, so the number also follows ammo spent while firing.
        if (ammoNumber != null && revolver != null)
            ammoNumber.text = revolver.GetAmmoAt(0).ToString("00");

        if (artwork == null || elapsed >= duration) return;
        elapsed = Mathf.Min(elapsed + Time.unscaledDeltaTime, duration);
        float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
        angle = Mathf.LerpUnclamped(startAngle, targetAngle, t);
        artwork.localRotation = restingRotation * Quaternion.Euler(0f, 0f, angle);
    }

    private void LateUpdate() => KeepIconsUpright();

    private void KeepIconsUpright()
    {
        if (artwork == null) return;
        Quaternion upright = artwork.parent != null ? artwork.parent.rotation : Quaternion.identity;
        foreach (Image icon in chamberIcons)
            if (icon != null) icon.rectTransform.rotation = upright;
    }

    private void ResolveFills()
    {
        if (chamberFills == null || chamberFills.Length != chamberIcons.Length)
            chamberFills = new Image[chamberIcons.Length];

        for (int i = 0; i < chamberIcons.Length; i++)
        {
            if (chamberFills[i] != null || chamberIcons[i] == null) continue;
            if (chamberIcons[i].transform.childCount == 0) continue;

            chamberFills[i] = chamberIcons[i].transform.GetChild(0).GetComponent<Image>();
        }
    }
}