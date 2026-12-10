using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponWheel : MonoBehaviour
{
    [SerializeField] private GameObject wheel;
    [SerializeField, Range(0.05f, 1f)] private float slowMotion = 0.2f;

    private void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame) SetOpen(true);
        if (Keyboard.current.tabKey.wasReleasedThisFrame) SetOpen(false);
    }

    private void SetOpen(bool open)
    {
        wheel.SetActive(open);
        WheelBlurFeature.Active = open;
        Time.timeScale = open ? slowMotion : 1f;
        Cursor.visible = open;
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
    }

    private void OnDisable() => SetOpen(false);
}