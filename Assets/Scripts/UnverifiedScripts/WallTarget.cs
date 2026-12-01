using System.Collections;
using UnityEngine;
public class WallTarget : MonoBehaviour, IConditionTarget
{
    [SerializeField] private Condition linkedDummy;
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Color killedColor = Color.green;
    [SerializeField] private Camera focusCamera;
    [SerializeField] private float focusDelay = 0.5f;
    [SerializeField] private float focusDuration = 2f;

    private bool isFocused;

    public void OnConditionChanged(Condition changed, int concluded, int total)
    {
        if (changed == null || changed != linkedDummy || !changed.IsConcluded) return;

        targetRenderer.material.color = killedColor; // ou dentro da coroutine, se a moveste
        StartCoroutine(FocusRoutine());
    }

    private IEnumerator FocusRoutine()
    {
        yield return new WaitForSeconds(focusDelay);
        SetFocus(true);
        yield return new WaitForSeconds(focusDuration);
        SetFocus(false);
    }

    private void SetFocus(bool focused)
    {
        isFocused = focused;
        if (focusCamera != null) focusCamera.gameObject.SetActive(focused);
    }

    private void OnDisable()
    {
        // se a parede desaparecer a meio, devolve a câmara e o controlo ao player
        if (isFocused) SetFocus(false);
    }
}