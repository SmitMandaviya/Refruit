using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName;
    public GameObject menuCanvas;

    public void StartGame()
    {
        if(LoadingScreen.Instance != null)
        {
            LoadingScreen.Instance.LoadAScene(gameSceneName);
            menuCanvas.SetActive(false);
        }

    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
