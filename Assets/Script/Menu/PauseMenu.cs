using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public PlayerUI playerUI;
    public string menuSceneName;

    public void Resume()
    {
        playerUI.isPaused = false;
        Time.timeScale = 1f;
    }

    public void Setting()
    {
        playerUI.settingPanel.SetActive(true);
    }

    public void ReturnToMenu()
    {
        LoadingScreen.Instance.LoadAScene(menuSceneName);
    }
    
    public void ReturnToMenuPause()
    {
        playerUI.settingPanel.SetActive(false);
    }
}
