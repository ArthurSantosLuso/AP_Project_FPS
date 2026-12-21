using UnityEngine;

public static class GameState
{
    public static bool IsPaused { get; private set; }
    public static float GameplayTimeScale { get; private set; } = 1f;
    public static event System.Action<bool> OnPauseChanged;

    public static void SetPaused(bool paused) => Apply(paused, force: false);

    // Use for initialization: Applies side effects even if the value is unchanged
    public static void Initialize(bool paused)
    {
        GameplayTimeScale = 1f;
        Apply(paused, force: true);
    }

    public static void SetGameplayTimeScale(float scale)
    {
        GameplayTimeScale = scale;
        if (!IsPaused) Time.timeScale = scale;
    }

    private static void Apply(bool paused, bool force)
    {
        if (!force && IsPaused == paused) return;
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;

        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Confined;
        Cursor.visible = paused;

        OnPauseChanged?.Invoke(paused);
    }

    public static void MainMenu()
    {
        SetPaused(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}