using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MenuHandler : MonoBehaviour
{
    public GameObject options,playerInfo,LoadingScreen,levels,exitScreen,LogInForm,settings,credits,creditTxt,logChoice,achievementScreen,library,reportScreen;
    public Image filler;
    public photonServerSc serverScript;
    public AudioSource bkgMusic;
    Vector3 pos;
    public Transform fabCheck;
    bool creditRoll=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake(){
        //Application.targetFrameRate=60;
    }
    void Start()
    {
        string sk = PlayerPrefs.GetString("favSkin","nSkin");
        setFavoriteSkin(sk);
        pos = creditTxt.transform.position;
        bkgMusic.volume = PlayerPrefs.GetFloat("MusicVolume",1f);
        Application.targetFrameRate = 300; // uncap for testing
        QualitySettings.vSyncCount = 0; 
    }

    // Update is called once per frame
    void Update()
    {
        if (creditRoll)
        {
            creditTxt.transform.position+=new Vector3(0,70f*Time.deltaTime,0);
        }
    }
    public void exitGame(){
        Application.Quit();
    }
    public void openReportScreen()
    {
        reportScreen.SetActive(true);
    }
    public void newGame()
    {
        options.SetActive(false);
        playerInfo.SetActive(true);
    }
    public void showLibrary()
    {
        library.SetActive(true);
    }
    public void hideLibrary()
    {
        library.SetActive(false);
    }
    public void loadGame()
    {
        
    }
    public void levelSelector()
    {
        
    }
    public void selectLevel3()
    {
        //PlayerPrefs.SetString("mode","offline");
        int progress = PlayerPrefs.GetInt("level3progress",0);
        //serverScript.disableNetSync();
        if (progress > 0)
        {
            StartCoroutine(AsyncLoader("QueueDTLevel"));
        }
        else
        {
            StartCoroutine(AsyncLoader("Level3CutScene"));
        }
    }
    public void selectLevel4()
    {
        int progress = PlayerPrefs.GetInt("level5progress",0);
        if (progress == 0)
        {
            StartCoroutine(AsyncLoader("l4Cinematic"));
        }
        else
        {
            StartCoroutine(AsyncLoader("TreeDTLevel"));
        }
        
        
    }
    public void selectLevel5()
    {
        //StartCoroutine(AsyncLoader("ComplexityLevel"));
        int progress = PlayerPrefs.GetInt("level4progress",0);
        if (progress == 0)
        {
            StartCoroutine(AsyncLoader("l5Cinematic"));
        }
        else
        {
            StartCoroutine(AsyncLoader("ComplexityLevel"));
        }
    }
    public void selectLevel2()
    {
        //serverScript.disableNetSync();
        //PlayerPrefs.SetString("mode","offline");
        int progress = PlayerPrefs.GetInt("level2progress",0);
        if (progress > 0)
        {
            StartCoroutine(AsyncLoader("StackDTLevel"));
        }
        else
        {
            StartCoroutine(AsyncLoader("2nd part cinematic"));
        }
    }
    public void ConfirmName()
    {
        //serverScript.disableNetSync();
        //PlayerPrefs.SetString("mode","offline");
        int progress = PlayerPrefs.GetInt("level1progress",0);
        if (progress > 0)
        {
            StartCoroutine(AsyncLoader("ListLevel"));
        }
        else
        {
            StartCoroutine(AsyncLoader("l1cBackup"));
        }
        //StartCoroutine(AsyncLoader("SetDTLevel"));
        
    }
    public void offlineMode()
    {
        PlayerPrefs.SetString("mode","offline");
    }
    public void multiMode()
    {
        PlayerPrefs.SetString("mode","multiplayer");
    }
    public void tryMultiplayerMode()
    {
        multiMode();
        StartCoroutine(AsyncLoader("ListLevel"));
    }
    public void Cancel()
    {
        options.SetActive(true);
        playerInfo.SetActive(false);
    }
    public void closeLevels()
    {
        levels.SetActive(false);
        options.SetActive(true);
    }
    public void openLevels()
    {
        levels.SetActive(true);
        options.SetActive(false);
    }
    public void exitNotif()
    {
        exitScreen.SetActive(true);
        Debug.Log("exit screen");
    }
    public void exitCancel()
    {
        exitScreen.SetActive(false);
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
    public void showLogIn()
    {
        LogInForm.SetActive(true);
        logChoice.SetActive(false);
    }
    public void closeLogIn()
    {
        LogInForm.SetActive(false);
    }
    public void tryLogIn()
    {
        
    }
    public void showSettings()
    {
        settings.SetActive(true);
    }
    public void hideSettings()
    {
        settings.SetActive(false);
    }
    public void showCredits()
    {
        credits.SetActive(true);
        creditTxt.transform.position=pos;
        creditRoll=true;
        Invoke("hideCredits",48f);
    }
    void hideCredits()
    {
        credits.SetActive(false);
    }
    public void hideAchievements()
    {
        achievementScreen.SetActive(false);
    }
    public void previewSkin2(){
        StartCoroutine(AsyncLoader("s2Preview"));
    }
    public void previewSkin3(){
        StartCoroutine(AsyncLoader("s4Preview"));
    }
    public void previewSkin4(){
        StartCoroutine(AsyncLoader("s3Preview"));
    }
    public void setFavoriteSkin(string sName){
        resetFabIndicator();
        switch (sName)
        {
            case "gSkin":
                PlayerPrefs.SetString("favSkin","gSkin");
                fabCheck.GetChild(1).gameObject.SetActive(true);
                break;
            case "dSkin":
                PlayerPrefs.SetString("favSkin","dSkin");
                fabCheck.GetChild(2).gameObject.SetActive(true);
                break;
            case "nSkin":
                PlayerPrefs.SetString("favSkin","nSkin");
                fabCheck.GetChild(0).gameObject.SetActive(true);
                break;
            case "pSkin":
                PlayerPrefs.SetString("favSkin","pSkin");
                fabCheck.GetChild(3).gameObject.SetActive(true);
                break;
            default:
                break;
        }
    }
    void resetFabIndicator(){
        foreach (Transform child in fabCheck)
        {
            child.gameObject.SetActive(false);
        }
    }
}
