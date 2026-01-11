using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class LoadingScreen : MonoBehaviour
{
    public static LoadingScreen Instance;
    public GameObject loadingPanel;
    public float minimumLoadingTime = 3f;

    void Awake()
    {
        loadingPanel.SetActive(false);
        if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }


    public void LoadAScene(string sceneName)
    {
        loadingPanel.SetActive(true);
        StartCoroutine(_LoadAScene(sceneName));
    }

    IEnumerator _LoadAScene(string _scenename)
    {
        float timer = 0f;

        AsyncOperation operation = SceneManager.LoadSceneAsync(_scenename);
        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f || timer < minimumLoadingTime)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        if(timer >= minimumLoadingTime && operation.progress == 0.9f)
            operation.allowSceneActivation = true;
            loadingPanel.SetActive(false);
        //yield return null;
    }
}
