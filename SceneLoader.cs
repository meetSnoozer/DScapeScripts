using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public GameObject LoadingScreen;
    public Image loadingBar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void LoadLevel(string sceneName)
    {
        StartCoroutine(AsyncLoader(sceneName));
    }
    IEnumerator AsyncLoader(string sceneName)
    {
        LoadingScreen.SetActive(true);
        AsyncOperation loading = SceneManager.LoadSceneAsync(sceneName);
        while (!loading.isDone)
        {
            float loadPercent = Mathf.Clamp01(loading.progress/0.9f);
            loadingBar.fillAmount=loadPercent;
            yield return null;
        }
        LoadingScreen.SetActive(false);
        
    }
}
