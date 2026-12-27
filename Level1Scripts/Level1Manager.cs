using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
public class Level1Manager : MonoBehaviour
{
    public GameObject LoadingScreen;
    public GameObject completion,levelIndicator,guide,pointer,pointTxt,icons,missions,settings,newBest,reportScreen,cheatScreen;
    public Camera cam;
    public GameObject EndCutScene;
    public Image filler;
    string currentSceneName;
    public Text scoreTxt, timeScoreTxt,bestTimeTxt;
    public GameObject endScreen,skinChooser,bestTimeLabel,newBestLabel;
    public string skins,secTime,minTime;
    public float timer = 0f;
    public float gameSpeed = 10f;
    public float levelScore=0f;

    public int currentMechanic=0,maxMechanic=0;
    public Text timerTxt;
    bool showInventory=false,showHints=false,showSkin=false;
    playerMovement player;
    
    public bool paused = false,finished=false,viewMechanic=false;
    Text txt;
    public GameObject inventoryScreen,hintScreen,hintFiles,pauseScreen,mechanics,loadingTxt;
    public bool[] unlockedDoors= {false,false,false,false};
    int page=0,pageCount=0;
    public int currentMaxPages = 5;
    
    int highestLevel;
    float saveTimer = 0f,bestTime=0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        maxMechanic=mechanics.transform.childCount;
        skins = PlayerPrefs.GetString("skins");
        currentSceneName = SceneManager.GetActiveScene().name;
        switch (currentSceneName)
        {
            case "ListLevel":
                timer = PlayerPrefs.GetFloat("l1TimeSaved",0f);
                bestTime = PlayerPrefs.GetFloat("l1Score",0);
                break;
            case "StackDTLevel":
                timer = PlayerPrefs.GetFloat("l2TimeSaved",0f);
                bestTime = PlayerPrefs.GetFloat("l2Score",0);
                break;
            case "QueueDTLevel":
                timer = PlayerPrefs.GetFloat("l3TimeSaved",0f);
                bestTime = PlayerPrefs.GetFloat("l3Score",0);
                break;
            case "TreeDTLevel":
                timer = PlayerPrefs.GetFloat("l4TimeSaved",0f);
                bestTime = PlayerPrefs.GetFloat("l4Score",0);
                break;
            case "ComplexityLevel":
                timer = PlayerPrefs.GetFloat("l5TimeSaved",0f);
                bestTime = PlayerPrefs.GetFloat("l5Score",0);
                break;

        }
        
        Debug.Log(bestTime);
        string mode = PlayerPrefs.GetString("mode","");
        if (mode == "offline")
        {
            player = GameObject.Find("Player").GetComponent<playerMovement>();
        }
        
        Debug.Log(skins);
        highestLevel = int.Parse(PlayerPrefs.GetString("highestLevel","0"));
    }

    // Update is called once per frame
    void Update()
    {
        
        if (saveTimer >= 2f)
        {
            saveCurrentTime();
            saveTimer=0f;
        }
        if (Input.GetKeyUp(KeyCode.E))
        {
            displayInventory();
        }
        if (Input.GetKeyUp(KeyCode.Q))
        {
            displayHints();
        }
        if (Input.GetKeyUp(KeyCode.Z) && showHints)
        {
            prevPage();
        }
        if (Input.GetKeyUp(KeyCode.C) && showHints)
        {
            nextPage();
        }
        /*
        if (Input.GetKeyUp(KeyCode.H))
        {
            cam.enabled = false;
            EndCutScene.SetActive(true);
            Invoke("return2Scene",12f);
        }
        */
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            displayPause();
            Cursor.visible = paused;
        }
        if(!paused && !finished)
        {
            timer+=Time.deltaTime;
            
        }
        saveTimer+=Time.deltaTime;
        //hintFiles.SetActive(showHints);
        updateTimer();
       
        
    }
    void saveCurrentTime()
    {
        if(finished) return;
        switch (currentSceneName)
        {
            case "ListLevel":
                PlayerPrefs.SetFloat("l1TimeSaved",timer);
                break;
            case "StackDTLevel":
                PlayerPrefs.SetFloat("l2TimeSaved",timer);
                break;
            case "QueueDTLevel":
                PlayerPrefs.SetFloat("l3TimeSaved",timer);
                break;
            case "TreeDTLevel":
                PlayerPrefs.SetFloat("l4TimeSaved",timer);
                break;
            case "ComplexityLevel":
                PlayerPrefs.SetFloat("l5TimeSaved",timer);
                break;

        }
    }
    private void OnApplicationQuit()
{
    saveCurrentTime();
    PlayerPrefs.Save(); // Flushes RAM to disk on exit
}
    public void unlockDoor(int index)
    {
        unlockedDoors[index]=true;
    }
    public bool getDoorStatus(int index)
    {
        return unlockedDoors[index];
    }
    public void showMechanic(int targetMech)
    {
        currentMechanic = targetMech - 1;
        nextMechanic();
        Invoke("displayInventory",2f);
        //displayInventory();
    }
    public void exitMechanicScreen(){
        showInventory=  false;
        viewMechanic = false;
        inventoryScreen.SetActive(showInventory);
        Cursor.visible = showInventory;
        completion.SetActive(!showHints&&!showInventory);
        levelIndicator.SetActive(!showHints&&!showInventory);
        pointer.SetActive(!showHints&&!showInventory);
        pointTxt.SetActive(!showHints&&!showInventory);
        guide.SetActive(!showHints&&!showInventory);
        icons.SetActive(!showHints&&!showInventory);
        missions.SetActive(!showHints&&!showInventory);
    }
    void displayInventory()
    {
        showInventory=!showInventory;
        viewMechanic = !viewMechanic;
        inventoryScreen.SetActive(showInventory);
        Cursor.visible = showInventory;
        completion.SetActive(!showHints&&!showInventory);
        levelIndicator.SetActive(!showHints&&!showInventory);
        pointer.SetActive(!showHints&&!showInventory);
        pointTxt.SetActive(!showHints&&!showInventory);
        guide.SetActive(!showHints&&!showInventory);
        icons.SetActive(!showHints&&!showInventory);
        missions.SetActive(!showHints&&!showInventory);
    }
    void displayHints()
    {
        showHints=!showHints;
        Cursor.visible=showHints;
        hintScreen.SetActive(showHints);
        completion.SetActive(!showHints&&!showInventory);
        levelIndicator.SetActive(!showHints&&!showInventory);
        pointer.SetActive(!showHints&&!showInventory);
        pointTxt.SetActive(!showHints&&!showInventory);
        guide.SetActive(!showHints&&!showInventory);
        icons.SetActive(!showHints&&!showInventory);
        missions.SetActive(!showHints&&!showInventory);
        if (showHints)
        {
            Invoke("loadClue",1.2f);
        }
        if (!showHints)
        {
            unload();
        }
    }
    public void nextPage()
    {
        if (page < currentMaxPages)
        {
            page++;
        }
        foreach(Transform child in hintFiles.transform)
        {
            if (child.name != "labels")
            {
                child.gameObject.SetActive(false);
            }
            
        }
        hintFiles.transform.GetChild(page).gameObject.SetActive(true);
    }
    public void prevPage()
    {
        if (page > 0)
        {
            page--;
        }
        foreach(Transform child in hintFiles.transform)
        {
            if (child.name != "labels")
            {
                child.gameObject.SetActive(false);
            }
        }
        hintFiles.transform.GetChild(page).gameObject.SetActive(true);
    }
    
    public void openReports(){
        reportScreen.SetActive(true);
    }
    public void closeReports(){
        reportScreen.SetActive(false);
    }



    public void lastMechanic()
    {
        if (currentMechanic > 0)
        {
            currentMechanic--;
        }
        foreach(Transform clip in mechanics.transform)
        {
            clip.gameObject.SetActive(false);
        }
        mechanics.transform.GetChild(currentMechanic).gameObject.SetActive(true);
    }
    public void nextMechanic()
    {
        if (currentMechanic<maxMechanic-1)
        {
            currentMechanic++;
        }
        foreach(Transform clip in mechanics.transform)
        {
            clip.gameObject.SetActive(false);
        }
        mechanics.transform.GetChild(currentMechanic).gameObject.SetActive(true);
    }
    public void unlockPage(int pageNumber)
    {
        hintFiles.transform.GetChild(pageNumber).GetChild(0).gameObject.SetActive(false);
        hintFiles.transform.GetChild(pageNumber).GetChild(1).gameObject.SetActive(true);
    }
    public void menu()
    {
        Debug.Log("Menu Button");
    }
    public void controls()
    {
        Debug.Log("Control Config");
    }
    public void restart()
    {
        Debug.Log("Restart Button");
    }
    void displayPause()
    {   
        
        paused=!paused;
        
        pauseScreen.SetActive(paused);
    }
    public void resetLevel()
    {
        //SceneManager.LoadScene(currentSceneName);
        
        switch (currentSceneName)
        {
            case "ListLevel":
                PlayerPrefs.SetInt("level1progress",0); 
                PlayerPrefs.SetFloat("l1TimeSaved",0);
                StartCoroutine(AsyncLoader(currentSceneName));
                break;
            case "StackDTLevel":
                PlayerPrefs.SetInt("level2progress",0);
                PlayerPrefs.SetFloat("l2TimeSaved",0);
                StartCoroutine(AsyncLoader(currentSceneName)); 
                break;
            case "QueueDTLevel":
                PlayerPrefs.SetInt("level3progress",0);
                PlayerPrefs.SetFloat("l3TimeSaved",0);
                StartCoroutine(AsyncLoader(currentSceneName)); 
                break;
            case "TreeDTLevel":
                PlayerPrefs.SetInt("level5progress",0);
                PlayerPrefs.SetFloat("l4TimeSaved",0); 
                StartCoroutine(AsyncLoader("TreeDTLevel"));
                break;
            case "ComplexityLevel":
                PlayerPrefs.SetInt("level4progress",0);
                PlayerPrefs.SetFloat("l5TimeSaved",0); 
                StartCoroutine(AsyncLoader("ComplexityLevel"));
                break;
            
            
        }
    }
    public void respawn()
    {
        switch (currentSceneName)
        {
            case "ListLevel":
                StartCoroutine(AsyncLoader("ListLevel"));
                break;
            case "TreeDTLevel":
                StartCoroutine(AsyncLoader("TreeDTLevel"));
                break;
            case "QueueDTLevel":
                StartCoroutine(AsyncLoader("QueueDTLevel"));
                break;
            case "ComplexityLevel":
                StartCoroutine(AsyncLoader("ComplexityLevel")); 
                break;
            
            
        }
    }
    void updateTimer()
    {
        int min = (int)Mathf.Floor(timer/60);
        minTime = min<10 ? $"0{min}" : $"{min}";
        float sec = timer - min*60f;
        secTime = (int)sec<10 ? $"0{(int)sec}": $"{(int)sec}";

        timerTxt.text = $"{minTime}:{secTime}";
    }
    void return2Scene()
    {
        EndCutScene.SetActive(false);
        cam.enabled = true;
        endScreen.SetActive(true);
    }
    public void openCheatScreen(){
        cheatScreen.SetActive(true);
    }
    public void closeCheatScreen(){
        cheatScreen.SetActive(false);
    }
    
    public void loadMenu()
    {
        string mode = PlayerPrefs.GetString("mode", "");

    if (mode == "multiplayer" && photonServerSc.Instance != null)
    {
        photonServerSc.Instance.LeaveRoomAndReturnToMenu();
    }
        SceneManager.LoadScene("Menu");
    }
    public void levelFinish()
    {
        Debug.Log("Finish");
        
        paused=true;
        finished=true;
        gameSpeed=0f;
        levelScore = timer;
        cam.enabled = false;
        if (EndCutScene != null)
        {
             EndCutScene.SetActive(true);
             Invoke("return2Scene",12f);     
        }
       
        
        float levelTime = timer;
        int min = (int)Mathf.Floor(levelTime/60);
        float sec = timer%60f;
        if (levelTime >= 60f)
        {
            timeScoreTxt.text = $"{min} :  {(int)sec}s";
        }
        else
        {
            timeScoreTxt.text = $"{(int)sec} seconds";
        }
        if (bestTime != 0f)
        {
            float pb = bestTime;
            int pm = (int)Mathf.Floor(pb/60);
            float ps = bestTime%60f;
            if (bestTime >= 60f)
            {
                bestTimeTxt.text=$"{pm} :  {(int)ps}s";
            }
            else
        {
            bestTimeTxt.text = $"{(int)ps} seconds";
        }
        }
        //timeScoreTxt.text = $"{min} :  {(int)sec}s";
        
        switch (currentSceneName)
        {
            case "ListLevel":
                PlayerPrefs.SetFloat("l1TimeSaved",0);
                Debug.Log("resetTime");
                PlayerPrefs.SetInt("level1progress",0);
                
                if (highestLevel == 0)
                {
                    PlayerPrefs.SetString("highestLevel","1");
                    
                }
                float scoret1 = PlayerPrefs.GetFloat("l1Score",0);
                if (scoret1 == 0f || scoret1 > timer)
                {
                    PlayerPrefs.SetFloat("l1Score",timer);
                    bestTimeTxt.text="";
                    bestTimeLabel.SetActive(false);
                    newBestLabel.SetActive(true);
                    //newBest.SetActive(true);
                }
                
                break;
            case "StackDTLevel":
                PlayerPrefs.SetFloat("l2TimeSaved",0);
                PlayerPrefs.SetInt("level2progress",0);
                if (highestLevel == 1)
                {
                    PlayerPrefs.SetString("highestLevel","2");
                }
                float scoret2 = PlayerPrefs.GetFloat("l2Score",0);
                if (scoret2 == 0f || scoret2 > timer)
                {
                    PlayerPrefs.SetFloat("l2Score",timer);
                    bestTimeTxt.text="";
                    bestTimeLabel.SetActive(false);
                    newBestLabel.SetActive(true);
                    //newBest.SetActive(true);
                }
                
                break;
            case "QueueDTLevel":
                PlayerPrefs.SetFloat("l3TimeSaved",0);
                PlayerPrefs.SetInt("level3progress",0);
                if (highestLevel == 2)
                {
                    PlayerPrefs.SetString("highestLevel","3");
                }
                float scoret3 = PlayerPrefs.GetFloat("l3Score",0);
                if (scoret3 == 0f || scoret3 > timer)
                {
                    PlayerPrefs.SetFloat("l3Score",timer);
                    bestTimeTxt.text="";
                    bestTimeLabel.SetActive(false);
                    newBestLabel.SetActive(true);
                    //newBest.SetActive(true);
                }
                
                break;
            case "TreeDTLevel":
                PlayerPrefs.SetFloat("l4TimeSaved",0);
                PlayerPrefs.SetInt("level5progress",0);
                if (highestLevel == 3)
                {
                    PlayerPrefs.SetString("highestLevel","4");
                }
                float scoret4 = PlayerPrefs.GetFloat("l4Score",0);
                if (scoret4 == 0f || scoret4 > timer)
                {
                    PlayerPrefs.SetFloat("l4Score",timer);
                    bestTimeTxt.text="";
                    bestTimeLabel.SetActive(false);
                    newBestLabel.SetActive(true);
                    //newBest.SetActive(true);
                }
                
                break;
            case "ComplexityLevel":
                PlayerPrefs.SetFloat("l5TimeSaved",0);
                PlayerPrefs.SetInt("level4progress",0);
                if (highestLevel == 4)
                {
                    PlayerPrefs.SetString("highestLevel","5");
                }
                float scoret5 = PlayerPrefs.GetFloat("l5Score",0);
                if (scoret5 == 0f || scoret5 > timer)
                {
                    PlayerPrefs.SetFloat("l5Score",timer);
                    bestTimeTxt.text="";
                    bestTimeLabel.SetActive(false);
                    newBestLabel.SetActive(true);
                    //newBest.SetActive(true);
                }
                
                break;
        }
        
    }
    public void showSkinPicker()
    {
        //showSkin=!showSkin;
        skinChooser.SetActive(true);
    }
    public void hideSkinPicker()
    {
        //showSkin=!showSkin;
        skinChooser.SetActive(false);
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
    public void nxtLevel()
    {
        switch (currentSceneName)
        {
            case "ListLevel":
                StartCoroutine(AsyncLoader("2nd part cinematic"));
                break;
            case "StackDTLevel":
                StartCoroutine(AsyncLoader("Level3Cutscene"));
                break;
            case "QueueDTLevel":
                StartCoroutine(AsyncLoader("l4Cinematic"));
                break;
            case "TreeDTLevel":
                StartCoroutine(AsyncLoader("l5Cinematic"));
                break;
            
        }
        
    }
    public void showSettings()
    {
        settings.SetActive(true);
    }
    public void hideSettings()
    {
        settings.SetActive(false);
    }
    void loadClue()
    {
        loadingTxt.SetActive(true);
        Invoke("openClues",1f);
    }
    public void unload()
    {
        loadingTxt.SetActive(false);
        hintFiles.SetActive(false);
        CancelInvoke("loadClue");
        CancelInvoke("OpenClues");
    }
    void openClues()
    {
        loadingTxt.SetActive(false);
        hintFiles.SetActive(true);

    }
    
}
