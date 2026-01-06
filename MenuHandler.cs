using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MenuHandler : MonoBehaviour
{
    public GameObject options,playerInfo,LoadingScreen;
    public Image filler;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void exitGame(){
        Application.Quit();
    }
    public void newGame()
    {
        options.SetActive(false);
        playerInfo.SetActive(true);
    }
    public void loadGame()
    {
        
    }
    public void levelSelector()
    {
        
    }
    public void ConfirmName()
    {
        //StartCoroutine(AsyncLoader("SetDTLevel"));
        StartCoroutine(AsyncLoader("ListLevel"));
    }
    public void Cancel()
    {
        options.SetActive(true);
        playerInfo.SetActive(false);
    }
    IEnumerator AsyncLoader(string sceneName)
    {
        AsyncOperation loading = SceneManager.LoadSceneAsync(sceneName);
        LoadingScreen.SetActive(true);
        
        while (!loading.isDone)
        {
            float loadPercent = Mathf.Clamp01(loading.progress/0.9f);
            filler.fillAmount=loadPercent;
            yield return null;
        }
        LoadingScreen.SetActive(false);
        
    }
}
