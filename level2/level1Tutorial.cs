using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using System.Collections.Generic;
using TMPro;
public class level1Tutorial : MonoBehaviour
{
    public TextMeshPro progressLabel;
    public Text subTxt;
    public TextMeshProUGUI progressPercent;
    public Image puzzleFill;
    public dynamicPyra intVec;
    public intArray intArray;
    public Transform holder,skipLocation;
    public Image completionFill;
    public playerMovement player;
    public GameObject head,p1,puzzleMeter,neonFiller,card,cardObj;
    public GameObject movementTarget, listProperties, merger, finish,checkList,itemList,itemCheck,arrow,stringLoc,intLoc,boolLoc,arrayLoc,vecLoc,sideMission,nextRoomPlatform,journalBlinkIndicator;
    public GameObject newArrow, indexCheckpoint,indexStart,indexEnd, shelfView,brokenButton, laserMission,lastMission,mission1,mission2,mission3;
    public GameObject intArrow,boolArrow,vectorArrow,arrayArrow,laserpart2,lasering,exitDoor,buttons,referenceBottle,firstBuilding;
    public GameObject achievement1,achievement2,achievement3,achievement4,deathScreen,movearrow,arrowTarget,bridgeLoc,sortBlock,finalExit,room2,room1,hideRoom1;
    public Quaternion target,arrowDir;
    List<GameObject> achievements = new List<GameObject>();
    public doorOpen4 btnMaster;
    public Level1Manager mainManager;
    public Transform addingCheck;
    public Transform voices,boxParent,b1,b2,b3,b4,b5,highlights;
    int navPhase = -1;
    //public GameObject ;
    Vector3 targetPos;
        public float currentProgres=0.1f;
        Vector3 fillerOrigin;
        public float currentTarget=10f,currentAchieved=0f,percentProgress=0f;
    public listParen yellowHolder,redHolder,blueHolder;
  float rotationx = 0f,rotationy = 0f,completionPercent=0f;
  string achievementsList="";
  public Text tutorialTxt;
    int tutorialPhase=0;
    int pgr = 0;
    string items="";
    public bool moveable = false,arrowActive=false;
    public bool merge = false;
    public bool add = false;
    public bool remove = false;
    public bool sizeLimit = false,overflow=false;
    public bool dataType = false,shelf=false;
    bool ready = false,addNotif=false,arrayStat=false,vectorStat=false,addTutorialDone=false,foundKey=false;
    bool allMax=false,g2=false,g4=false, call=true,pulleyTutorial=false,fall=false;
    public Quaternion Arrtarget;
    int keyCount=0,iCount=0,i1,i2,i3,i4,laserCount=0;
    string mode;
    Vector3 emergencyExitLoc;
    GameObject errorObject;
    Text errorTxt;
    bool entryAdded=false,dead=false,navigationDone=false,mechanicDone=false,timerDone = false,cluesDone=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fillerOrigin = neonFiller.transform.localPosition;
        achievementsList=PlayerPrefs.GetString("achievements","");
        achievements.Add(achievement1);
        achievements.Add(achievement2);
        achievements.Add(achievement3);
        achievements.Add(achievement4);
        GameObject err = GameObject.Find("err");
        errorObject = err.transform.GetChild(0).gameObject;
        errorTxt=errorObject.transform.GetChild(1).GetComponent<Text>();
        tutorialTxt.text = "Try moving the mouse around to rotate the view...";
        mode=PlayerPrefs.GetString("mode");
        int progress=PlayerPrefs.GetInt("level1progress",0);
        pgr = progress;
        completionFill.fillAmount=.25f*progress;
        switch (progress)
        {
            case 0:
                //mainManager.showMechanic(0);
                break;
            case 1:
                finishT1();
                navigationDone = true;
                room2.SetActive(true);
                room1.SetActive(false);
                break;
            case 2:
                lockFixed();
                tutorialPhase=20;
                navigationDone = true;
                room2.SetActive(true);
                room1.SetActive(false);
                break;
            case 3:
                tutorialPhase=20;
                navigationDone = true;
                room2.SetActive(true);
                room1.SetActive(false);
                break;
            default:
                break;

        }
        if (progress > 0)
        {
            player.moveable=true;
        }
        System.GC.Collect();

Resources.UnloadUnusedAssets();
    }
    
    // Update is called once per frame
    void Update()
    {
        Vector3 cPos = fillerOrigin;
        //pgr = progress;

        currentProgres = currentProgres<0.1f ? 0.1f : currentProgres;
        cPos.y+=currentProgres;
        neonFiller.transform.localPosition = cPos;
        neonFiller.transform.localScale = new Vector3(5.4f, currentProgres, 1.35f);
        progressLabel.text = $"{Mathf.RoundToInt(percentProgress*100f)} %";
        progressPercent.text = $"{Mathf.RoundToInt(percentProgress*100f)} %";
        puzzleFill.fillAmount = percentProgress;
        if (player.dead&&!dead)
        {
            player.moveable = false;
            dead=true;
            Invoke("playerDead",2f);
            
        }
        if (arrowActive)
        {
            GuideArrow();
        }
        
        if (Input.GetKeyDown(KeyCode.Return)&&dead)
        {
            mainManager.respawn();
        }
        
        if (Input.GetKeyDown(KeyCode.E)&&navPhase<6){
            switch(navPhase){
                case 4:
                    highlights.GetChild(4).gameObject.SetActive(false);
                    //highlights.GetChild(2).gameObject.SetActive(true);
                    break;
                case 5:
                    highlights.GetChild(5).gameObject.SetActive(true);
                    break;
                default:
                    break;
            }
            navPhase++;
        }
        if(!navigationDone&&(cardObj == null || !cardObj.activeInHierarchy)&&!cluesDone){
            highlights.GetChild(7).gameObject.SetActive(true);
            navPhase = 9;
            cluesDone = true;
        }
        if (Input.GetKeyDown(KeyCode.Q)&&navPhase<11){
            switch(navPhase){
                case 6:
                    highlights.GetChild(5).gameObject.SetActive(false);
                    //highlights.GetChild(2).gameObject.SetActive(true);
                    navPhase++;
                    break;
                case 7:
                    highlights.GetChild(6).gameObject.SetActive(true);
                    lookAtCard();
                    Invoke("unhighlightCard",2f);
                    navPhase++;
                    break;
                case 9:
                    highlights.GetChild(7).gameObject.SetActive(false);
                    navPhase++;
                    break;
                case 10:
                    navigationDone = true;
                    break;
                default:
                    break;
            }
            
        }
        
        if (Input.GetKeyDown(KeyCode.LeftShift)&&!navigationDone&&navPhase<4){
            switch(navPhase){
                case 0:
                    highlights.GetChild(0).gameObject.SetActive(false);
                    highlights.GetChild(1).gameObject.SetActive(true);
                    //dBox.SetActive(false);
                    break;
                case 1:
                    highlights.GetChild(1).gameObject.SetActive(false);
                    highlights.GetChild(2).gameObject.SetActive(true);
                    break;
                case 2:
                    highlights.GetChild(2).gameObject.SetActive(false);
                    highlights.GetChild(3).gameObject.SetActive(true);
                    //dBox.SetActive(true);
                    break;
                case 3:
                    highlights.GetChild(3).gameObject.SetActive(false);
                    highlights.GetChild(4).gameObject.SetActive(true);
                    break;
                default:
                    break;
            }

            
            navPhase++;
            Debug.Log(navPhase);
        }
        if (fall)
        {
            firstBuilding.transform.position-= new Vector3(0,15f*Time.deltaTime,0);
        }
        items="";
        foreach(Transform child in holder)
        {
            if (child.name != "Empty")
            {
                items+=child.name;
            }
            
        }
        if(items.Contains("Lab Room Key")&&items.Contains("Laser Room Key")&&!foundKey)
        {
            listIndex();
            foundKey=true;
        }
        if (intArray.content.Count == 3)
        {
            addingCheck.GetChild(0).gameObject.SetActive(true);
            arrayStat=true;
        }
        if (intVec.content.Count >= 3)
        {
            addingCheck.GetChild(1).gameObject.SetActive(true);
            vectorStat=true;
        }
        if (arrayStat && vectorStat && !add)
        {
            
            sideMission.SetActive(false);
            if (!addTutorialDone)
            {
                tutorialTxt.text="Nice! Now you can try to remove some items from the container. Removing items from array means you can add another object, while removing items from a vector means scaling it down";
        call=false;
        addTutorialDone=true;
                foreach(GameObject child in addingCheck)
            {
                child.SetActive(false);
            }
            
                
            }
add=true;
        }
        iCount=i1+i2+i3+i4;
        keyCount=0;
    if (player == null) {
            if (mode == "offline")
            {
                GameObject pl1 = GameObject.FindGameObjectWithTag("Player");
                player = pl1.GetComponent<playerMovement>();
                p1=pl1;
            }
        // Find ALL objects tagged "Player"
        GameObject[] allPlayers = GameObject.FindGameObjectsWithTag("Player");

        foreach (GameObject p in allPlayers) {
            PhotonView pv = p.GetComponent<PhotonView>();
            
            // Only assign it if it belongs to THIS computer
            if (pv != null && pv.IsMine) {
                player = p.GetComponent<playerMovement>();
                p1=p;
                break; 
            }
        }
    }
        if (head == null&&player!=null)
        {
            foreach(Transform child in p1.transform)
            {
                if (child.name == "head")
                {
                    head=child.gameObject;
                }
            }
        }
        rotationx = player.xrot;
        rotationy = player.yrot;

        
        if (rotationx > 180f && rotationy > 180f && !player.moveable&&navPhase<0)
        {
            navigationTutorial();
        }
        if (!player.rotateFree)
        {
            LookAtTarget();
        }
       
        if (add && !addNotif)
        {
            addAndRemoveCheck();
            addNotif=true;
        }
        foreach(Transform child in holder)
        {
            if(child.name=="Laser Room Key")
            {
                itemCheck.transform.GetChild(0).gameObject.SetActive(true);
                i1=1;
            }
            if(child.name=="Bool Parser")
            {
                itemCheck.transform.GetChild(1).gameObject.SetActive(true);
                i2=1;
            }
            if(child.name=="Charging Room Key")
            {
                itemCheck.transform.GetChild(3).gameObject.SetActive(true);
                i3=1;
            }
            if(child.name.Contains("key"))
            {
                keyCount++;
                if (keyCount == 3)
                {
                    itemCheck.transform.GetChild(2).gameObject.SetActive(true);
                    i4=1;
                }
                
            }
            
        }
        if (iCount == 2 && !g2)
        {
            nextRoom();
            g2=true;
        }
        if (iCount == 4 && !g4)
        {
            nextRoom();
            g4=true;
        }
        if (Input.GetKeyDown(KeyCode.LeftShift)&&navigationDone)
        {
            switch (tutorialPhase)
            {
                case 0:
                    pointToTheBuilder();
                    call=true;
                    tutorialPhase++;
                    break;
                case 1:
                    pointToString();
                    
                    tutorialPhase++;
                    break;
                case 2:
                    stringp2();
                    
                    tutorialPhase++;
                    break;
                case 3:
                    pointToInt();
                    
                    tutorialPhase++;
                    break;
                case 4:
                    intp2();
                    
                    tutorialPhase++;
                    break;
                case 5:
                    pointToBool();
                    
                    tutorialPhase++;
                    break;
                case 6:
                    boolp2();
                    
                    tutorialPhase++;
                    break;
                case 7:
                    listTutorial();
                    
                    tutorialPhase++;
                    break;
                case 8:
                    listp2();
                    
                    tutorialPhase++;
                    break;
                case 9:
                    arraytype();
                    
                    tutorialPhase++;
                    break;
                case 10:
                    arrayp2();
                    
                    tutorialPhase++;
                    break;
                case 11:
                    vectortype();
                    
                    tutorialPhase++;
                    break;
                case 12:
                    addTutorial();
                    call=true;
                    tutorialPhase++;
                    break;
                case 13:
                    extraControls();
                    
                    tutorialPhase++;
                    break;
                case 14:
                    extrap2();
                    tutorialPhase++;
                    break;
                case 15:
                    pointToNext();
                    
                    break;
                case 16:
                    showItemsToFind();
                    break;
                case 17:
                    emergencyBridge();
                    break;
                case 18:
                    bridgeCrossed();
                    break;
                case 19:
                    mergeDone();
                    break;
                
                case 20:
                    break;
                case 21:
                    indexp5();
                    break;
                case 22:
                    changeIndex();
                    break;
                case 23:
                    listMerge();
                    break;
                case 24:
                    mergep2();
                    break;
                case 25:
                    laserDone();
                    break;
                case 26:
                    indexMod();
                    break;
                case 27:
                    indexMod2();
                    break;
                case 28:
                    indexMod3();
                    break;
            }

        }
        if (Input.GetKeyUp(KeyCode.Q)&&entryAdded)
        {
            journalBlinkIndicator.SetActive(false);
            entryAdded=false;
        }
        if (entryAdded)
        {
            journalBlinkIndicator.SetActive(true);
        }
        if (!entryAdded)
        {
            journalBlinkIndicator.SetActive(false);
        }
        if(navigationDone&&!mechanicDone){
            StartMoving();
            mechanicDone = true;
        }
    }
    void unhighlightCard(){
        highlights.GetChild(6).gameObject.SetActive(false);
    }
    void navigationTutorial(){
        navPhase = 0;
        highlights.GetChild(0).gameObject.SetActive(true);
    }
    void ArrowOn(GameObject trg)
    {
        movearrow.SetActive(true);
        arrowActive = true;
        arrowTarget = trg;
    }
    void lookAtCard(){
        //movementTarget.gameObject.SetActive(true);
         Vector3 direction = card.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        
        player.rotateFree =false;
        //tutorialTxt.text = "Now, try to get to the highlighted spot.";
       

        Invoke("freeRotation",2f);
    }
    void addBoxes(){
        b1.SetParent(boxParent);
        b2.SetParent(boxParent);
        b3.SetParent(boxParent);
        b4.SetParent(boxParent);
        b5.SetParent(boxParent);
        //int ind=0;
        for(int i=0;i<5;i++){
            boxParent.GetChild(i).localPosition = new Vector3(-.386f + (.2f * i), 3f, 0f);
        }
        btnMaster.complete = true;
        //b1.localPosition = new Vector3(-.386f + (.2f * currentind), 3f, 0f);
    }
    void ArrowOff()
    {
        movearrow.SetActive(false);
        arrowActive = false;
    }
    void GuideArrow()
    {
        targetPos = arrowTarget.transform.position;
        targetPos.y = movearrow.transform.position.y;
        Vector3 direction = targetPos - movearrow.transform.position;
        arrowDir = Quaternion.LookRotation(direction);
        movearrow.transform.rotation = Quaternion.Slerp(movearrow.transform.rotation, arrowDir, Time.deltaTime*5);
    }
    void playerDead()
    {
        deathScreen.SetActive(true);
    }
    void updateMovementStatus()
    {
        player.moveable=true;
        tutorialTxt.text = "Great! Now try to move around.\nUse W,A,S,D for Directional move and Space to jump. \n\n(Press Left Shift to proceed)";
        
        //Invoke("pointToTheBuilder",4.5f);
    }
 
    void changeVoice(int phase)
    {
        foreach(Transform child in voices)
        {
            child.gameObject.SetActive(false);
        }
        voices.GetChild(phase).gameObject.SetActive(true);
    }
    void pointToTheBuilder()
    {
        movementTarget.gameObject.SetActive(true);
         Vector3 direction = movementTarget.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        
        player.rotateFree =false;
        tutorialTxt.text = "Now, try to get to the highlighted spot.";
       

        Invoke("freeRotation",2f);
    }
    void freeRotation()
    {
        player.rotateFree=true;
    }
    public void trySkip(){
        GameObject player=GameObject.Find("Player");
        CharacterController controller = player.GetComponent<CharacterController>();
        
        switch (pgr)
        {
            case 0:
                controller.enabled=false;
                player.transform.position = skipLocation.GetChild(0).position;
                controller.enabled=true;
                finishT1();
                pgr = 1;
                if(room2){
                    room2.SetActive(true);
                }
                
                //room1.SetActive(false);
                
                break;
            case 1:
                pgr = 2;
                controller.enabled=false;
                player.transform.position = skipLocation.GetChild(1).position;
                controller.enabled=true;
                lockFixed();
                addBoxes();
                tutorialPhase=20;
                
                
                //room1.SetActive(false);
                break;
            case 2:
                controller.enabled=false;
                player.transform.position = skipLocation.GetChild(2).position;
                controller.enabled=true;
                tutorialPhase=20;
                pgr = 3;
                
                
                //room1.SetActive(false);
                break;
            case 3:
                controller.enabled=false;
                player.transform.position = skipLocation.GetChild(3).position;
                controller.enabled=true;
                pgr = 4;
                sortingDone();
                break;
            default:
                break;

        }
        Debug.Log(pgr);
    }
    void StartMoving(){
        updateMovementStatus();
        call=false;
    }
    void LookAtTarget()
    {
        head.transform.rotation = Quaternion.Slerp(head.transform.rotation, target, Time.deltaTime*5);
    }
    public void doorIndicator(Transform doorpos)
    {
                player.rotateFree =false;
                Vector3 direction = doorpos.transform.position - head.transform.position;
                target = Quaternion.LookRotation(direction);
                Invoke("freeRotation",2f);
    }
    public void startListTutorial()
    {
        tutorialTxt.text = "There we go! Now, just a quick refresher. Lets talk about primitive data types\n\n(Press Left Shift to proceed)";
        call=false;
        mainManager.showMechanic(13);
        //first mech
    }
    void pointToString()
    {
        arrow.gameObject.SetActive(true);
        arrow.transform.position=stringLoc.transform.position+new Vector3(0,3f,0);;
         Vector3 direction = stringLoc.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        
        player.rotateFree =false;
        tutorialTxt.text = "These are strings. They are composed with a combination of numbers,letters and other special characters...\n\n(Press Left Shift to proceed)";
       call=false;

        Invoke("freeRotation",2f);
    }
    void stringp2()
    {
        tutorialTxt.text = "Commonly used for words, but it can be whatever you want\n\n(Press Left Shift to proceed)";
        call=false;
    }
    void pointToInt()
    {
        //arrow.gameObject.SetActive(true);
        //arrow.transform.position=intLoc.transform.position+new Vector3(0,3f,0);;
        arrow.gameObject.SetActive(false);
        intArrow.transform.position=intLoc.transform.position+new Vector3(0,3f,0);
        intArrow.SetActive(true);
         Vector3 direction = intLoc.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        
        player.rotateFree =false;
        tutorialTxt.text = "Next are ints. They are whole numbers. There are other numeric types such as float, double, etc...\n\n(Press Left Shift to proceed)";
       call=false;

        Invoke("freeRotation",2f);
    }
    void intp2()
    {
        tutorialTxt.text = "For now, just integers. Basics first.\n\n(Press Left Shift to proceed)";
    }
    void pointToBool()
    {
        intArrow.gameObject.SetActive(false);
        boolArrow.SetActive(true);
       boolArrow.transform.position=boolLoc.transform.position+new Vector3(0,3f,0);
         Vector3 direction = boolLoc.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        
        player.rotateFree =false;
        tutorialTxt.text = "And the last primitive data type - booleans. It's just true or false...\n\n(Press Left Shift to proceed)";
       call=false;

        Invoke("freeRotation",2f);
    }
    void boolp2()
    {
        tutorialTxt.text = "Just like how you prefer your exams :)\n\n(Press Left Shift to proceed)";

    }
    void listTutorial()
    {
        boolArrow.SetActive(false);
        tutorialTxt.text="Now lets talk about lists. They are basically containers. They are used to hold something to be used later.\n\n(Press Left Shift to proceed)";
        mainManager.showMechanic(4);
    }
    void listp2()
    {
        tutorialTxt.text="Keep in mind, they can only take one type of data per list. It will reject wrong types of elements when you push it\n\n(Press Left Shift to proceed)";
    }
    void arraytype()
    {
        tutorialTxt.text="There are two major types of lists - arrays and vectors. Let's start with arrays.\n\n(Press Left Shift to proceed)";
    }
    void arrayp2()
    {
        boolArrow.SetActive(false);
        arrayArrow.SetActive(true);
        arrayArrow.transform.position=arrayLoc.transform.position+new Vector3(0,3f,0);
         Vector3 direction = arrayLoc.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        player.rotateFree =false;
        Invoke("freeRotation",2f);
        tutorialTxt.text="An array is a static type of list. It has predefined size and can only take a specified amount of elements.\n\n(Press Left Shift to proceed)";
    }
    void vectortype()
    {
       
        arrayArrow.SetActive(false);
        vectorArrow.SetActive(true);
        vectorArrow.transform.position=vecLoc.transform.position+new Vector3(0,3f,0);
         Vector3 direction = vecLoc.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        player.rotateFree =false;
        Invoke("freeRotation",2f);
        tutorialTxt.text="On the other hand there's vectors. They are dynamically sized. They shrink and grow depending on the current elements.\n\n[Left Shift]";
    }
    void addTutorial()
    {
        vectorArrow.SetActive(false);
        //sideMission.SetActive(true);
        tutorialTxt.text="The most basic operations for lists are adding and removing. Adding increases the elements and removing do the opposite. Try filling out the containers\n\n [Fill the containers with corresponding data]";
    }
    void removeTutorial()
    {
        tutorialTxt.text="There you go. That's it for the tutorial.\n\n[Left Shift]";
        call=false;
    }
    void extraControls()
    {
        tutorialTxt.text ="Before we proceed, try pressing 'E' to view some important mechanics for this game. If you got stuck on a certain game mechanic, feel free to open the mechanics window. \n\n[Left Shift]";
    }
    void extrap2()
    {
        addTutorialDone=true;
        tutorialTxt.text = "You can also press 'Q' to toggle the player journal. It contains the clues that you may find along the way.\n\n[Left Shift]";
    }
    void pointToNext()
    {
        newArrow.SetActive(true);
        //arrow.transform.position=vecLoc.transform.position+new Vector3(0,5f,0);
        //movementTarget.gameObject.SetActive(true);
         Vector3 direction = nextRoomPlatform.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        
        player.rotateFree =false;
        tutorialTxt.text = "I think the door in this room is broken. Use what you learned to get over that wall.\n\n[Use the pulleys to get to the highlighted spot]";
        mission1.SetActive(true);
        Invoke("pulleyTut",3f);
        Invoke("freeRotation",2f);
        puzzleMeter.SetActive(true);
    }
    void pulleyTut()
    {
        mainManager.showMechanic(6);
    }
 public void finishT1()
    {
        room2.SetActive(true);
        pulleyTutorial=true;
        mission1.SetActive(false);
        tutorialTxt.text = "Whoo! I'm not used to this much exercise.\n\n[Left Shift]";
        currentProgres=0f;
        percentProgress=0f;
        Destroy(room1);
        hideRoom1.SetActive(true);
        changeVoice(0);
        System.GC.Collect();
        puzzleMeter.SetActive(false);
Resources.UnloadUnusedAssets();
        completionFill.fillAmount=.25f;
        PlayerPrefs.SetInt("level1progress",1);
        pgr = 1;
        if(!achievementsList.Contains("Size Matters"))
        {
            achievement1.SetActive(true);
        Invoke("hideAchievement",5f);
        achievementsList+="Size Matters-";
        PlayerPrefs.SetString("achievements",achievementsList);
        }
        
        tutorialPhase=16;
    }
    void showItemsToFind()
    {
        tutorialTxt.text = "Now I need to get out of here. This place is about to collapse\n\n[Cross the bridge]";
        ArrowOn(bridgeLoc);
        changeVoice(1);
    }
    public void collapse()
    {
        tutorialTxt.text = "Oh my! What did I say? I need to get out of there before this building take me down too...\n\n[Left Shift]";
        tutorialPhase=17;
        changeVoice(2);
        ArrowOff();
    }
    void emergencyBridge()
    {
        tutorialTxt.text = "I think there's some reserve bridges here in the storage room. But how do I open it?\n\n[Find a clue on how to open the storage doors]";
        changeVoice(3);
    }
    public void viewPage()
    {
        tutorialTxt.text = "There it is. The engineer actually left a note here on how to use it. What does it say?\n\n[View the note and fix the lock system]";
        mission2.SetActive(true);
        mainManager.showMechanic(7);
        changeVoice(4);
        puzzleMeter.SetActive(true);
    }

    public void bridgeTooSmall()
    {
        
    }
    public void lockFixed()
    {
        mission2.SetActive(false);
        tutorialTxt.text="It's finally fixed. I can open the doors now. But I don't know how. Does it have something to do with the colors of the blocks?\n\n[Find a note about the locker combination]";
        completionFill.fillAmount=.5f;
        if(!achievementsList.Contains("Off By One"))
        {
        achievement2.SetActive(true);
        Invoke("hideAchievement",5f);
        achievementsList+="Off By One-";
        PlayerPrefs.SetString("achievements",achievementsList);
        }

        PlayerPrefs.SetInt("level1progress",2);
        pgr = 2;
        changeVoice(5);
        puzzleMeter.SetActive(false);
        currentProgres=0f;
        percentProgress=0f;
    }
    public void lockCombination()
    {
        mainManager.showMechanic(8);
        tutorialTxt.text = "I think this is it. I knew it has something to do with the colors. Turns out each index should have the right color. Time to get to work. \n\n [Decipher the note and unlock all 4 doors]";
        mission3.SetActive(true);
        changeVoice(6);
        puzzleMeter.SetActive(true);
    }
    public void shortBridge()
    {
        tutorialTxt.text = "The platforms are drifting away. But I think I can still manage this jump. Here comes nothing...";
        changeVoice(7);
        puzzleMeter.SetActive(false);
        currentProgres=0f;
        percentProgress=0f;
    }
    void destroyBuilding()
    {
        firstBuilding.SetActive(false);
    }
    public void bridgeJump()
    {
        Vector3 direction = referenceBottle.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        player.rotateFree =false;
        fall=true;
        Invoke("destroyBuilding",4f);
        Invoke("freeRotation",4f);
        tutorialTxt.text="Just in time...\n\n\n\n[Left Shift]";
        ArrowOn(sortBlock);
        //mainManager.showMechanic(10);
        completionFill.fillAmount =.75f;
        if(!achievementsList.Contains("Address Me Correctly"))
        {
            achievement3.SetActive(true);
        Invoke("hideAchievement",5f);
        achievementsList+="Address Me Correctly-";
        PlayerPrefs.SetString("achievements",achievementsList);
        }

        PlayerPrefs.SetInt("level1progress",3);
        pgr = 3;
        mission3.SetActive(false);
        tutorialPhase=18;
        changeVoice(8);
    }
    public void bridgeCrossed()
    {
        tutorialTxt.text = "My wife used to say my job will definitely kill me... *sigh* I guess women are always right...\n\n[Left shift]";
        tutorialPhase=19;
        changeVoice(9);
    }
   public void mergeDone()
    {
        tutorialTxt.text="I have no time to think, I need to catch up to him! \n\n [Go to the exit]";
        changeVoice(10);
    }
    public void brokenExit()
    {
        Vector3 direction = brokenButton.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        
        player.rotateFree =false;
        Invoke("freeRotation",2f);
        //tutorialTxt.text="No way! The button is broken! I need to use the other door. I think the key is in the laser room\n\n - Go to the laser room";
        tutorialTxt.text="No way! The button is broken! I need to use the other door. \n\n [Go to the Emergency exit]";
        changeVoice(11);
    }
    public void exitRoom()
    {
        puzzleMeter.SetActive(true);
        Vector3 direction = exitDoor.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        emergencyExitLoc = exitDoor.transform.position;
        player.rotateFree =false;
        Invoke("freeRotation",2f);
        tutorialTxt.text="There it is, that's the emergency exit. What's that mechanism on the side? It might be the locking mechanism. I need to figure out what that is.\n\n[Find a note about the locking mechanism]";
        //tutorialPhase=26;
        Invoke("listSort",2f);
        changeVoice(12);
        ArrowOff();
    }
    void listSort()
    {
        mainManager.showMechanic(10);
    }
    public void exitRoomClue()
    {
        tutorialTxt.text = "Hmmm... Insertion sort huh? I wonder how that works. I need to read this carefully.\n\n[Figure out how insertion sort works]\n[Sort the mechanism's piston in ascending order]";
        changeVoice(13);
        mainManager.showMechanic(11);
    }
    public void sortingDone()
    {
        Vector3 direction = emergencyExitLoc - head.transform.position;
        ArrowOn(finalExit);
        target = Quaternion.LookRotation(direction);
        player.rotateFree =false;
        Invoke("freeRotation",2f);
        tutorialTxt.text = "I did it! I can finally get out. Sorting really is a hassle. Gosh, I'm glad computers exist\n\n[Leave...like seriously]";
        changeVoice(14);
        puzzleMeter.SetActive(false);
        currentProgres=0f;
        percentProgress=0f;
    }
    public void newEntry()
    {
        errorObject.SetActive(true);
        errorTxt.text="System: New entry has been added to the journal.";
        entryAdded=true;
        Invoke("killErrorTxt",5f);
    }
    void killErrorTxt()
    {
        errorObject.SetActive(false);
        errorTxt.text="";
    }
























    /// <summary>
    /// /////////////////////////////////////////////////////////////////////////////////////////////
    /// </summary>
    void listIndex()
    {
        tutorialTxt.text = "I got the keys. But I have no way out. I think the power line is messed up. For now I need to find a way to cut it down.\n\n(Press Left Shift to proceed)";
        
    }
    void indexp2()
    {
        tutorialTxt.text = "It's probably a good time to discuss another property of lists, which is index. Index is the order of the elements inside the list. The further the element is in the list, the higher its index is\n\n(Press Left Shift to proceed)";
    }
    void indexp25()
    {
        indexCheckpoint.SetActive(true);
        Vector3 direction = indexCheckpoint.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        
        player.rotateFree =false;
        Invoke("freeRotation",2f);
        tutorialTxt.text="For now lets move closer to see in full details";
    }
    public void indexp3()
    {
        tutorialPhase++;
        Vector3 direction = indexStart.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        
        player.rotateFree =false;
        Invoke("freeRotation",2f);
        tutorialTxt.text="The powerline's boxes has numbers starting from 0, and increases towards the end. They represent the index of the elements on the powerline.\n\n(Press Left Shift to proceed)";
    }
    void indexp4()
    {
        Vector3 direction = indexEnd.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        
        player.rotateFree =false;
        Invoke("freeRotation",2f);
        tutorialTxt.text="Aside from starting at 0, list index are also unique and cannot be assigned to another element. Because of this, they are mostly used as the element's order ID.\n\n(Press Left Shift to proceed)";
    }
    void indexp5()
    {
        tutorialTxt.text="For now, the line is messed up. The elements are not aligned to it's ideal index. Find the scissor to cut the line.\n\n- Find the scissor on the Lab's Cabinet";
        shelf = true;
    }
    public void checkCabinet()
    {
        Vector3 direction = shelfView.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        shelf=false;
        player.rotateFree =false;
        Invoke("freeRotation",2f);
        tutorialPhase=22;
        tutorialTxt.text = "Something about the top shelf feels… off. I think its a good time to talk about reordering elements on the list.\n\n- (press Shift to continue)";
    }
    public void changeIndex()
    {
        tutorialTxt.text="Order of elements in a list can be changed by moving elements around. Moving them around changes their index. The top shelf doesn't follow the order, for now organize the shelf.";

    }
    public void scissorView()
    {
        tutorialTxt.text="There it is! My old, reliable scissor...\n\nThere's also something written here. What is this for?\n\n(press Shift to continue)";
        tutorialPhase=23;
    }
    void listMerge()
    {
        tutorialTxt.text = "You've learned about index, now what if we want to make a bigger list? Let's learn about merging. \n\n-cut the power lines using the mirror";
    }
    public void cutDown()
    {
        tutorialTxt.text = "As you've seen, the list is actually composed of smaller list. Lists can be merged together to make a bigger collection. Just be careful with the order they are added to the bigger list\n\n(press Shift to continue)";
        tutorialPhase=24;
    }
    void mergep2()
    {
        tutorialTxt.text = "When a smaller list is added to a list, the index of it's element is automatically adjusted to the current index. So be careful! \n\n- Fix the order of the power line";
    }
    
    public void laserStart()
    {
        tutorialTxt.text="Nothing seems wierd here. Get to the spot to see the details about this room";
        laserpart2.SetActive(true);
    }
    public void laser2()
    {
        laserpart2.SetActive(false);
        Vector3 direction = lasering.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        
        player.rotateFree =false;
        Invoke("freeRotation",2f);
        tutorialTxt.text = "This laser is the power source. It need to connect to the receiver at the opposite side of this room. The number below shows the max number of bounces.";
        laserMission.SetActive(true);

    }


    void indexMod()
    {
        Vector3 direction = buttons.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        player.rotateFree =false;
        Invoke("freeRotation",2f);
        tutorialTxt.text="I need to use these buttons to make changes behind the glass.\n\n(Left Shift to continue)";
        tutorialPhase=27;
    }
    void indexMod2()
    {
        tutorialTxt.text="You've learned about basic list operations and properties - adding, removing, size, sorting and merging. Let's talk about index-based modification.\n(Left Shift to continue)";
        tutorialPhase=28;
    }
    void indexMod3()
    {
        tutorialTxt.text="As the name implies, list elements can be changed based on the index. You may call the index and assign a new element. Look at how the balls react to the platforms and make changes using the buttons.";
        lastMission.SetActive(true);
    }
    public void lezgo()
    {
        Vector3 direction = exitDoor.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        player.rotateFree =false;
        Invoke("freeRotation",2f);
        lastMission.SetActive(false);
        exitDoor.SetActive(false);
        tutorialTxt.text = "We can go out now! I need to catch up to him fast!\n\n- Get out of the building";
        if(!achievementsList.Contains("Shift Happens"))
        {
            achievement4.SetActive(true);
        Invoke("hideAchievement",5f);
        achievementsList+="Shift Happens-";
        PlayerPrefs.SetString("achievements",achievementsList);
        }
       
        Invoke("hideAchievement",5f);
    }
    void hideAchievement()
    {
        foreach(GameObject achievement in achievements)
        {
            achievement.SetActive(false);
        }
    }
    public void progressIndicator(float lvl,float ptxt){
        currentProgres+=lvl;
        percentProgress+=ptxt;
    }







//-----------------------------------------------------------------------------------------------------------------------------//
//-----------------------------------------------------------------------------------------------------------------------------//
//-----------------------------------------------------------------------------------------------------------------------------//
//-----------------------------------------------------------------------------------------------------------------------------//
//-----------------------------------------------------------------------------------------------------------------------------//
    void listP1()
    {
        listProperties.SetActive(true);
        tutorialTxt.text = "Properties of Arrays and Vectors are listed on the left.\nFor now lets try adding elements on the list.";
        //Invoke("listP2",1.5f);
    }
    void listP2()
    {
        tutorialTxt.text = "Some objects can be grabbed and carried.\nTry grabbing a block and attach it with a glowing one.";
        Invoke("killText",3f);

    }
    void killText()
    {
        tutorialTxt.text = "";
    }
    public void dataTypeTxt()
    {
        tutorialTxt.text = "A list can only accept a designated data type";
        Invoke("killText",3f);
    }

    public void limitReached()
    {
        tutorialTxt.text = "An array also have a predefined size limit";
        Invoke("killText",3f);
    }
    public void mergeTxt()
    {
        merger.gameObject.SetActive(true);
        Vector3 direction = merger.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        
        player.rotateFree =false;
        tutorialTxt.text = "Good! Now bring them together to the highlighted spot\n to create a stair. Remember: order matters in merging";
        Invoke("killText",3f);
         Invoke("freeRotation",2f);
    }
   
    void addAndRemoveCheck()
    {
        checkList.transform.GetChild(0).gameObject.SetActive(true);
        checkList.transform.GetChild(1).gameObject.SetActive(true);
        
    }
    public void limitCheck()
    {
        checkList.transform.GetChild(3).gameObject.SetActive(true);
    }
    public void dtypeCheck()
    {
        checkList.transform.GetChild(4).gameObject.SetActive(true);
    }
    public void mergeCheck()
    {
        checkList.transform.GetChild(2).gameObject.SetActive(true);
    }
    public void FindObj()
    {
        tutorialTxt.text = "Now find the items listed. You need it to proceed.";
        itemList.SetActive(true);
        Invoke("zoomTutorial",3f);
    }
    void zoomTutorial()
    {

        tutorialTxt.text="Use < and > Button to Zoom In/Out";
        Invoke("killText",3f);
        
    }
    public void mirrorReset()
    {
        tutorialTxt.text="Finally, one last round. It seems the number of bounces decreases though";
    }
    void nextRoom()
    {
        if (iCount == 2)
        {
            tutorialTxt.text="I have everything I need here. Proceed to the next room.\n\n(Left Shift to Continue)";
            tutorialPhase=25;

        }
        completionFill.fillAmount=.75f;
    }
    void laserDone()
    {
        tutorialTxt.text="Proceed to the last room and find the other exit door";
        laserMission.SetActive(false);
    }
    void chargeIt()
    {
         tutorialTxt.text="Proceed to the charging room";
         Invoke("killText",3f);
    }
    public void lastRoom()
    {
        tutorialTxt.text="Fina--- crap. The security system is online. This one iterates lines.";
        Invoke("lastOne",5f);
    }
    void lastOne()
    {
        tutorialTxt.text="Only the green one is safe. The rest reset my position. I need to press the button near the door...";
        Invoke("killText",5f);
    }
    public void chargingT()
    {
        tutorialTxt.text="Its powered. Attach the key to the charger to charge it up.";
        Invoke("killText",5f);
    }
}
