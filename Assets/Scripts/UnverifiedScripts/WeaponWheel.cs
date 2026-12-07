using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponWheel : MonoBehaviour
{
    [SerializeField] GameObject wheel;
    [SerializeField, Range(0.05f, 1f)] float slowMotion = 0.2f;

    void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame) SetOpen(true);
        if (Keyboard.current.tabKey.wasReleasedThisFrame) SetOpen(false);
    }

    void SetOpen(bool open)
    {
        wheel.SetActive(open);
        WheelBlurFeature.Active = open;
        Time.timeScale = open ? slowMotion : 1f;
        Cursor.visible = open;
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
    }

    void OnDisable() => SetOpen(false);
}