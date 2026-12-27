using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class level2CutsceneManager : MonoBehaviour
{
    public GameObject LoadingScreen;
    public Image filler;
    float cutsceneTime = 0f,lTime;
    string scene;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var currentScene = SceneManager.GetActiveScene();
        var currentSceneName = currentScene.name;
        scene = currentSceneName;
        switch (currentSceneName)
        {
            case "2nd part cinematic":
                lTime = 8f;
                break;
            case "l4Cinematic":
                lTime = 20f;
                break;
            case "l5CInematic":
                lTime = 33f;
                break;
        }       
        
    }

    // Update is called once per frame
    void Update()
    {
        cutsceneTime+=Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)||cutsceneTime>=lTime)
        {
            load();
        }
    }
    public void load()
    {
        switch (scene)
        {
            case "2nd part cinematic":
                StartCoroutine(AsyncLoader("StackDTLevel"));
                break;
            case "l4Cinematic":
                StartCoroutine(AsyncLoader("TreeDTLevel"));
                break;
            case "l5CInematic":
                StartCoroutine(AsyncLoader("ComplexityLevel"));
                break;
        }
        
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
