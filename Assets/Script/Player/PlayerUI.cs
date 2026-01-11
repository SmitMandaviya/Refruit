using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [Header("UI Panel")]
    public GameObject playerBaseUI;
    public GameObject pausePanel;
    public GameObject settingPanel;
    public GameObject gameOverPanel;

    [Header("Dependency")]
    public PlayerStats playerStats;

    [Header("Health Bar Settings")]
    public Image healthBar;
    public float targetCurrentHealth;

    public bool isPaused;
    
    public string mainMenuSceneName;

    
    void Start()
    {
        isPaused = false;
        healthBar.fillAmount = playerStats.maxHealth / playerStats.maxHealth;
        targetCurrentHealth = playerStats.maxHealth;

        playerBaseUI.SetActive(true);
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);

    }

    public void ReturnToMenu()
    {
        if(LoadingScreen.Instance != null)
            LoadingScreen.Instance.LoadAScene(mainMenuSceneName);
    }

    public void Retry()
    {
        if(LoadingScreen.Instance != null)
            LoadingScreen.Instance.LoadAScene(SceneManager.GetActiveScene().name);
    }

    public void ReumeGame()
    {
        playerBaseUI.SetActive(true);
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    

    
    void Update()
    {
        if(!playerStats.isDead)
        {
            targetCurrentHealth = playerStats.currentHealth / playerStats.maxHealth;
            healthBar.fillAmount = Mathf.MoveTowards(healthBar.fillAmount, targetCurrentHealth, 0.5f * Time.deltaTime);
        }
        
        if(playerStats.isDead)
        {
            playerBaseUI.SetActive(false);
            pausePanel.SetActive(false);
            gameOverPanel.SetActive(true);
        }

        if(Input.GetKeyDown(KeyCode.P))
        {
            isPaused = !isPaused;

            if(isPaused)
            {
                playerBaseUI.SetActive(true);
                pausePanel.SetActive(false);
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            if(!isPaused)
            {
                playerBaseUI.SetActive(false);
                pausePanel.SetActive(true);
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }
}
