

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using Photon.Pun;
public class multiplayerManager : MonoBehaviour
{
    public GameObject completion,levelIndicator,guide,pointer,pointTxt,icons,missions,settings,newBest;
    public Transform playerTransform;
    //public Image filler;
    string currentSceneName;
    public Text scoreTxt, timeScoreTxt,bestTimeTxt;
    multiplayerSkinManager skinner;
    public GameObject endScreen,skinChooser,bestTimeLabel,newBestLabel,chatBox,skinAnimations;
    public string skins,secTime,minTime;
    public float timer = 0f;
    public float gameSpeed = 10f;
    public float levelScore=0f;
    public int currentMechanic=0,maxMechanic=0;
    public Text timerTxt;
    bool showInventory=false,showHints=false,showSkin=false,gameOn=false,typing=false;
    playerMovement player;
    public bool paused = false,finished=false,viewTab=false;
    Text txt;
    public GameObject inventoryScreen,hintScreen,hintFiles,pauseScreen,mechanics,loadingTxt;
    public bool[] unlockedDoors= {false,false,false,false};
    int page=0,pageCount=0;
    public int currentMaxPages = 5;
    int highestLevel;
    float bestTime=0f;
    string doneLevels="";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTransform = GetLocalPlayerByName().transform;
        skinner = playerTransform.GetComponent<multiplayerSkinManager>();
        maxMechanic=mechanics.transform.childCount;
        skins = PlayerPrefs.GetString("skins");
        currentSceneName = SceneManager.GetActiveScene().name;
        doneLevels = PlayerPrefs.GetString("finishedLevels","");
        switch (currentSceneName)
        {
            case "multi":
                //timer = PlayerPrefs.GetFloat("l1TimeSaved",0f);
                bestTime = PlayerPrefs.GetFloat("multiplayer1Score",0);
                break;
            case "multiplayerStack":
                //timer = PlayerPrefs.GetFloat("l2TimeSaved",0f);
                bestTime = PlayerPrefs.GetFloat("multiplayer2Score",0);
                break;
            case "multiplayerQueue":
                //timer = PlayerPrefs.GetFloat("l3TimeSaved",0f);
                bestTime = PlayerPrefs.GetFloat("multiplayer3Score",0);
                break;
            case "multiplayerTree":
                //timer = PlayerPrefs.GetFloat("l4TimeSaved",0f);
                bestTime = PlayerPrefs.GetFloat("multiplayer4Score",0);
                break;
            case "multiplayerComplexity":
                //timer = PlayerPrefs.GetFloat("l5TimeSaved",0f);
                bestTime = PlayerPrefs.GetFloat("multiplayer5Score",0);
                break;

        }
        
        
        //Debug.Log(skins);
        //highestLevel = int.Parse(PlayerPrefs.GetString("highestLevel","0"));
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
    {
        Debug.Log("Enter key pressed");
        typing = !typing;
        Cursor.visible = typing;
        chatBox.SetActive(typing);
    }
        if (!typing)
        {
            if (Input.GetKeyUp(KeyCode.E))
        {
            showInventory = !showInventory;
            displayInventory(showInventory);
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
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            displayPause();
            if (!finished)
            {
                Cursor.visible = paused;
            }
            else
            {
                Cursor.visible = true;
            }
            
        }
        }
        
        if(gameOn && !finished)
        {
            timer+=Time.deltaTime;
            
        }
        //saveTimer+=Time.deltaTime;
        //hintFiles.SetActive(showHints);
        updateTimer();
       
        
    }
    void saveCurrentTime()
    {
        switch (currentSceneName)
        {
            case "multi":
                PlayerPrefs.SetFloat("listMultiplayer",timer);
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
    displayInventory(true); // Explicitly force it OPEN
}

void displayInventory(bool forceOpen)
{
    showInventory = forceOpen; // Set it directly instead of toggling (!)
    
    inventoryScreen.SetActive(showInventory);
    Cursor.visible = showInventory;
    completion.SetActive(!showHints && !showInventory);
    levelIndicator.SetActive(!showHints && !showInventory);
    pointer.SetActive(!showHints && !showInventory);
    pointTxt.SetActive(!showHints && !showInventory);
    guide.SetActive(!showHints && !showInventory);
    icons.SetActive(!showHints && !showInventory);
    missions.SetActive(!showHints && !showInventory);
}

    
    /*
    public void showMechanic(int targetMech)
    {
        currentMechanic = targetMech - 1;
        //Invoke("nextMechanic",1f);
        nextMechanic();
        displayInventory();
        
    }
    void displayInventory()
    {
        showInventory=!showInventory;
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
    */
    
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

    void displayPause()
    {   
        
        paused=!paused;
        
        pauseScreen.SetActive(paused);
    }
   
    void updateTimer()
    {
        int min = (int)Mathf.Floor(timer/60);
        minTime = min<10 ? $"0{min}" : $"{min}";
        float sec = timer - min*60f;
        secTime = (int)sec<10 ? $"0{(int)sec}": $"{(int)sec}";

        timerTxt.text = $"{minTime}:{secTime}";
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
    public void closeEndScreen(){
        endScreen.SetActive(false);
    }
    public void levelFinish()
    {
        Debug.Log("Finish");
        endScreen.SetActive(true);
        paused=true;
        finished=true;
        gameSpeed=0f;
        levelScore = timer;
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
            case "multi":
                float scoret1 = PlayerPrefs.GetFloat("multiplayer1Score",0);
                if (scoret1 == 0f || scoret1 > timer)
                {
                    PlayerPrefs.SetFloat("multiplayer1Score",timer);
                    bestTimeTxt.text="";
                    bestTimeLabel.SetActive(false);
                    newBestLabel.SetActive(true);
                    
                    //newBest.SetActive(true);
                }
                checkFinishedLevel("m1");
                break;
            case "multiplayerStack":
                float scoret2 = PlayerPrefs.GetFloat("multiplayer2Score",0);
                if (scoret2 == 0f || scoret2 > timer)
                {
                    PlayerPrefs.SetFloat("multiplayer2Score",timer);
                    bestTimeTxt.text="";
                    bestTimeLabel.SetActive(false);
                    newBestLabel.SetActive(true);
                    //newBest.SetActive(true);
                }
                checkFinishedLevel("m2");
                break;
            case "multiplayerQueue":
                float scoret3 = PlayerPrefs.GetFloat("multiplayer3Score",0);
                if (scoret3 == 0f || scoret3 > timer)
                {
                    PlayerPrefs.SetFloat("multiplayer3Score",timer);
                    bestTimeTxt.text="";
                    bestTimeLabel.SetActive(false);
                    newBestLabel.SetActive(true);
                    //newBest.SetActive(true);
                }
                checkFinishedLevel("m3");
                break;
            case "multiplayerTree":
                float scoret4 = PlayerPrefs.GetFloat("multiplayer4Score",0);
                if (scoret4 == 0f || scoret4 > timer)
                {
                    PlayerPrefs.SetFloat("multiplayer4Score",timer);
                    bestTimeTxt.text="";
                    bestTimeLabel.SetActive(false);
                    newBestLabel.SetActive(true);
                    //newBest.SetActive(true);
                }
                checkFinishedLevel("m4");
                break;
            case "multiplayerComplexity":
                float scoret5 = PlayerPrefs.GetFloat("multiplayer5Score",0);
                if (scoret5 == 0f || scoret5 > timer)
                {
                    PlayerPrefs.SetFloat("multiplayer5Score",timer);
                    bestTimeTxt.text="";
                    bestTimeLabel.SetActive(false);
                    newBestLabel.SetActive(true);
                    //newBest.SetActive(true);
                }
                checkFinishedLevel("m5");
                break;
            
        }
        
    }
    void checkFinishedLevel(string lname){
        if(!doneLevels.Contains(lname)){
            string temp = doneLevels+lname;
            PlayerPrefs.SetString("finishedLevels",temp);
            skinAnimations.SetActive(true);
        }
    }
    public void showSkinPicker()
    {
        //showSkin=!showSkin;
        Debug.Log("hit");
        skinChooser.SetActive(true);
    }
    public void hideSkinPicker()
    {
        //showSkin=!showSkin;
        skinChooser.SetActive(false);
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
    public void timerStart()
    {
        gameOn = true;
    }
    GameObject GetLocalPlayerByName()
    {
        // Find all GameObjects with PhotonView components in the scene
        PhotonView[] allViews = FindObjectsByType<PhotonView>(FindObjectsSortMode.None);

        foreach (PhotonView pv in allViews)
        {
            // Check if the object name matches and photonView.IsMine is true
            if (pv.gameObject.name.Contains("Player") && pv.IsMine)
            {
                return pv.gameObject;
            }
        }

        //Debug.LogWarning("Local player with name '" + objectName + "' not found.");
        return null;
    }
    public void gskin(){
        skinner.setSkin2Gangsta();
    }
        public void nskin(){
        skinner.setSkin2Normal();
    }
        public void dskin(){
        skinner.setSkin2Detective();
    }
        public void pskin(){
        skinner.setSkin2Police();
    }
    
}
