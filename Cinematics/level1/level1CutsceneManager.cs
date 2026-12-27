using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class level1CutsceneManager : MonoBehaviour
{
    public GameObject LoadingScreen;
    public Image filler;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            load();
        }
    }
    public void load()
    {
        StartCoroutine(AsyncLoader("l1standup"));
    }
    
    IEnumerator AsyncLoader(string sc)
    {
        AsyncOperation loading = SceneManager.LoadSceneAsync(sc);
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
