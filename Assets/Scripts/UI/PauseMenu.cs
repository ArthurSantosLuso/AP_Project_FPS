using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject configPanel;
    [SerializeField] private GameObject keyBidingPanel;


    public void ResumeButton()
    {
        GameState.SetPaused(false);
    }

    public void ConfigButton()
    {
        if (configPanel != null)
        {
            if (configPanel.activeSelf != true)
            {
                configPanel.SetActive(true);
            }
        }
    }

    public void SaveButton()
    {
        // ...Add logic
    }

    public void MainMenuButton()
    {

    }
}
