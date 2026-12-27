using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
public class level5Tutorial : MonoBehaviour
{
     public TextMeshProUGUI progressPercent;
     public Image puzzleFill,completionFill;
    List<GameObject> achievements = new List<GameObject>();

    public TextMeshPro progressLabel;
    int lvlPhase = 0,pgr=0;
    public bool s1 = false,memStable=false,lightChanged=false,GearsOn=false,mirrorsFixed=false,buttonTry=false,buttonsPowered=false,trial=false,dead=false,l1=true;
    public Text dialogueText,errorTxt;
    public TMP_Text countTxt;
    public Quaternion target,arrowDir;
    Vector3 targetPos;
    public GameObject achievement1,achievement2,achievement3,achievement4;
    public GameObject exitDoor,goals,holder,arrowTarget,arrow,errorMsg,journalBlinkIndicator,mainObj,waves,head,gearSlot,d1,guideBlk,r2Door,r2Quote,chip,sortingMachine,mirr,brokenGrs,sortButton,sign,deathScreen,slidingPuzzle,mainCanvas,dialogueCanvas,temple,closingDoor,puzzleMeter,neonFiller;
    public Transform miniRoom,dd1,dd2,playerPos,spawner,triggers,voices,pos1,pos2,pos3;
    bool nxt=false,entryAdded=false,memLight=false,arrowActive=true,tabActive=false;
    public playerMovement player;
    public Animator a1,a2;
    public CharacterController controller;
    public Level1Manager mainManager;
    string achievementsList="";
    public float currentProgres=0.1f;
        Vector3 fillerOrigin;
        public float currentTarget=10f,currentAchieved=0f,percentProgress=0f,b1=0f,b2=0f,p1=0f,p2=0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        achievementsList=PlayerPrefs.GetString("achievements","");
        achievements.Add(achievement1);
        achievements.Add(achievement2);
        achievements.Add(achievement3);
        achievements.Add(achievement4);
        fillerOrigin = neonFiller.transform.localPosition;
        int progress=PlayerPrefs.GetInt("level4progress",0);
        pgr = progress;
        switch (progress)
        {
            case 0:
                spawnLoc(0);
                finalStart();
                break;
            case 1:
                templeOut();
                l1=false;
                spawnLoc(1);
                room2();
                break;
            case 2:
            templeOut();
                l1=false;
                spawnLoc(2);
                lastRoom();
                break;
        }
    }
    void spawnLoc(int phase)
    {
        controller.enabled = false;
        playerPos.position = spawner.GetChild(phase).position;
        controller.enabled = true;
    }
    // Update is called once per frame
    void Update()
    {
        Vector3 cPos = fillerOrigin;
        currentProgres = currentProgres<0.1f ? 0.1f : currentProgres;
        cPos.y+=(currentProgres+b1+b2);
        neonFiller.transform.localPosition = cPos;
        neonFiller.transform.localScale = new Vector3(5.4f, currentProgres+b1+b2, 1.35f);
        progressLabel.text = $"{Mathf.RoundToInt((percentProgress+p1+p2)*100f)} %";
        progressPercent.text = $"{Mathf.RoundToInt((percentProgress+p1+p2)*100f)} %";
        puzzleFill.fillAmount = percentProgress+p1+p2;
        if (Input.GetKeyDown(KeyCode.C) && tabActive)
        {
            tabActive=false;
            closeSlidingPuzzle();
        }
        if (player.dead&&!dead)
        {
            player.moveable = false;
            dead=true;
            Invoke("playerDead",2f);
            //playerDead();
        }
        if (!player.rotateFree)
        {
            LookAtTarget();
        }
        if (arrowActive)
        {
            GuideArrow();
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
        if (Input.GetKeyDown(KeyCode.LeftShift) && !nxt)
        {
            switch (lvlPhase)
            {
                case 1:
                    dialogueText.text = " This says I can offset the values using... Skulls? I have to find this skulls then.";
                    changeDialogue(1);
                    lvlPhase++;
                    nxt =true;
                    break;
                case 3:
                    lookAtSorter();
                    lvlPhase++;
                    nxt=true;
                    break;
            }
        }
        if (!memLight)
        {
            if (memStable && lightChanged)
            {
                pathReady();
                memLight=true;
            }
        }
        if (!buttonsPowered)
        {
            if (GearsOn && mirrorsFixed)
            {
                sortReady();
                buttonsPowered = true;
            }
        }
        if (trial)
        {
            miniRoom.position = new Vector3(miniRoom.position.x+Time.deltaTime*10f,miniRoom.position.y,miniRoom.position.z);
            dd1.position = new Vector3(dd1.position.x+Time.deltaTime*10f,dd1.position.y,dd1.position.z);
            dd2.position = new Vector3(dd2.position.x+Time.deltaTime*10f,dd2.position.y,dd2.position.z);
            
        }
        if (Input.GetKeyDown(KeyCode.Return)&&dead)
        {
            mainManager.respawn();
        }
    }
    void playerDead()
    {
        
        deathScreen.SetActive(true);
        //mainManager.respawn();
    }
    public void trySkip(){
        GameObject player=GameObject.Find("Player");
        CharacterController controller = player.GetComponent<CharacterController>();
        switch(pgr){
            case 0:
                controller.enabled=false;
                player.transform.position = pos1.position;
                controller.enabled=true;
                break;
            case 1:
                controller.enabled=false;
                player.transform.position = pos2.position;
                controller.enabled=true;
                break;
            case 2:
                sortReady();
                break;
            case 3:
                controller.enabled=false;
                player.transform.position = pos3.position;
                controller.enabled=true;
                break;
            
        }
        pgr++;
    }
    void finalStart()
    {
        dialogueText.text = "Shoot! He already activated it. I have to disable the system before it spread on the entire world.";
        ArrowOn(triggers.GetChild(0).gameObject);
        changeDialogue(0);
    }
    public void lookAtWave()
    {
        dialogueText.text = "That's wierd. Almost looks like radio frequency. Or maybe it is. Have to look at it closely.";
        setViewTarget(waves.transform);
        puzzleMeter.SetActive(true);
        changeDialogue(2);
        ArrowOff();
        mainManager.showMechanic(0);
        templeOut();

    }
    void templeOut()
    {
        Destroy(temple);
        closingDoor.SetActive(true);
    }
    public void clockInput()
    {
        dialogueText.text = "The waves change when I rotate this clock. Like it controls the input. Seems like each input leads to different frequenzy though. I need to investigate more.";
        setViewTarget(waves.transform);
        mainManager.showMechanic(7);
        changeDialogue(3);
        changeGoal(1);
    }
    public void missingGear()
    {
        dialogueText.text = "There seems to be a gear missing here. That prevents this round thing from rotating";
        setViewTarget(gearSlot.transform);
        changeGoal(0);
        changeDialogue(4);
    }
    public void inputComp()
    {
        dialogueText.text = "I knew it has something to do with Big-O output growth. They use this waves to call on their God to ask for rain. I need to set the input to 5 then balance it out.";
        changeGoal(2);
        bool nxt = false;
        lvlPhase = 1;
        changeDialogue(5);
    }
    public void balancedWaves()
    {
        dialogueText.text = "Message received, I guess?";
        goals.transform.GetChild(2).gameObject.SetActive(false);
        setViewTarget(d1.transform);
        PlayerPrefs.SetInt("level4progress",1);
        pgr = 1;
        changeDialogue(6);
        if(!achievementsList.Contains("Resonant Frequency"))
        {
            achievement1.SetActive(true);
        Invoke("hideAchievement",5f);
        achievementsList+="Resonant Frequency-";
        PlayerPrefs.SetString("achievements",achievementsList);
        }
        puzzleMeter.SetActive(false);
        currentProgres = 0f;
        percentProgress = 0f;
    }
    public void room2()
    {
     dialogueText.text = "What's with the lights? Looks like they are highlighting the tiles in the middle. Is this some sort of trial?";
     changeGoal(3);   
     changeDialogue(7);
     puzzleMeter.SetActive(true);
    }
    public void reduceMemory()
    {
        dialogueText.text = "Even this blocks are not safe from the memory crisis. They can handle only one value at a time huh? That explains why they suddenly stopped working. I need to reset them.";
        mainManager.showMechanic(1);
        changeDialogue(8);
        changeGoal(4);
    }
    public void lightTrig()
    {
        dialogueText.text = "\"Mortal flame but blinds the seeker. Cast aside the blinding white; summon the sacred tint, and the sleeping threshold shall awaken\".I knew it, the light has something to do with this.";
        setViewTarget(r2Quote.transform);
        changeDialogue(9);
    }
    void pathReady()
    {
        dialogueText.text = "I think it's all ready. Time for some jumping action.";
        mainManager.showMechanic(2);
        changeGoal(5);
        changeDialogue(10);
    }
    public void room2Done()
    {
        dialogueText.text = "Whooo! That was some real work. Lack of memory really makes process longer.";
        setViewTarget(r2Door.transform);
        goals.transform.GetChild(5).gameObject.SetActive(false);
        PlayerPrefs.SetInt("level4progress",2);
        pgr = 2;
        changeDialogue(11);
        puzzleMeter.SetActive(false);
        if(!achievementsList.Contains("Trading RAM for Tears"))
        {
            achievement2.SetActive(true);
        Invoke("hideAchievement",5f);
        achievementsList+="Trading RAM for Tears-";
        PlayerPrefs.SetString("achievements",achievementsList);
        }
        currentProgres = 0f;
        percentProgress = 0f;
    }
    public void openSlidingPuzzle()
    {
        slidingPuzzle.SetActive(true);
        mainCanvas.SetActive(false);
        dialogueCanvas.SetActive(false);
        Cursor.visible = true;
        player.moveable = false;
        player.rotateFree = false;
        tabActive=true;
    }
    void closeSlidingPuzzle()
    {
        slidingPuzzle.SetActive(false);
        mainCanvas.SetActive(true);
        dialogueCanvas.SetActive(true);
        Cursor.visible = false;
        player.moveable = true;
        player.rotateFree = true;
        freeRotation();
    }
    public void guideBlock()
    {
        dialogueText.text = "Those blocks started moving. Like its guiding me where to go.";
        setViewTarget(guideBlk.transform);
        changeDialogue(12);
    }
    public void guideBlock2()
    {
        dialogueText.text = "They suddenly stopped. But why? I don't think it's finished";
        changeDialogue(13);
    }
    public void lastRoom()
    {
     dialogueText.text="There it is. I just need to grab that chip off his device. But its too high, I need something I can jump to.\n\n[press tab]";
     nxt = false;
     lvlPhase = 3;
     mainManager.showMechanic(5);
     setViewTarget(chip.transform);
     changeDialogue(14); 
     puzzleMeter.SetActive(true);  
    }
    void lookAtSorter()
    {
        dialogueText.text = "I think that can help me. I have to take a look.";
        setViewTarget(sortingMachine.transform);
        changeDialogue(15);
    }
    public void unpowered()
    {
        dialogueText.text = "It's not responding. Maybe its not powered yet. I need to look around.";
        changeGoal(6);
        changeDialogue(16);
    }
    public void brokenGears()
    {
        dialogueText.text = "The gears on this one are all worn down. I have to replace them to recharge the button.";
        setViewTarget(brokenGrs.transform);
        changeDialogue(17);
    }
    public void mirrorsView()
    {
        dialogueText.text = "I guess this one powers the button on the left. How do I do this though?";
        setViewTarget(mirr.transform);
        mainManager.showMechanic(4);
        changeDialogue(18);
    }
    public void setTarget(Transform targetObj)
    {
                player.rotateFree =false;
                Vector3 direction = targetObj.transform.position - head.transform.position;
                target = Quaternion.LookRotation(direction);
                //Invoke("freeRotation",2f);
    }
    public void powerClue()
    {
        dialogueText.text="Hmmm. I think this is what I need to power the buttons below.";
        changeDialogue(19);
    }
    void sortReady()
    {
        dialogueText.text = "Now both buttons are powered. I can now see how this machine works.";
        setViewTarget(sortButton.transform);
        a1.enabled = true;
        a2.enabled = true;
        Invoke("movemove",1.5f);
        changeDialogue(20);
    }
    void movemove()
    {
        a1.enabled = false;
        a2.enabled = false;
        trial=true;
    }
    public void sortOrderClue()
    {
        dialogueText.text="I knew it, this is about sorting. So the worst the order is, the higher it gets. I need to find those blocks first";
        changeGoal(7);
        changeDialogue(21);
    }
    public void finalClue()
    {
        dialogueText.text="\"Only the sage whom suffered through the worst and rise to the best can claim his seat amongst the Gods\". Hmmmm. Best...Worst...Cases?";
        setViewTarget(sign.transform);
        mainManager.showMechanic(6);
        changeDialogue(22);
    }
    public void finish()
    {
        dialogueText.text="Finally...";
        setViewTarget(chip.transform);
        mainManager.finished = true;
        player.moveable = false;
        //Invoke("cutsceneOverlay",1.5f);
        goals.transform.GetChild(7).gameObject.SetActive(false);
        if(!achievementsList.Contains("One Step at a Time"))
        {
            achievement3.SetActive(true);
        Invoke("hideAchievement",5f);
        achievementsList+="One Step at a Time-";
        PlayerPrefs.SetString("achievements",achievementsList);
        }
        changeDialogue(23);
        puzzleMeter.SetActive(false);
    }
    void cutsceneOverlay()
    {
        return;
    }





    //misc
    void LookAtTarget()
    {
        head.transform.rotation = Quaternion.Slerp(head.transform.rotation, target, Time.deltaTime*5);
    }
    public void setViewTarget(Transform targetObj)
    {
                player.rotateFree =false;
                Vector3 direction = targetObj.transform.position - head.transform.position;
                target = Quaternion.LookRotation(direction);
                Invoke("freeRotation",2f);
    }

    void freeRotation()
    {
        player.rotateFree =true;
    }
    void ArrowOn(GameObject trg)
    {
        arrowActive=true;
        arrow.SetActive(true);
        arrowTarget = trg;
    }
    void ArrowOff()
    {
        arrowActive=false;
        arrow.SetActive(false);
    }
    void GuideArrow()
    {
        targetPos = arrowTarget.transform.position;
        targetPos.y = arrow.transform.position.y;
        Vector3 direction = targetPos - arrow.transform.position;
        arrowDir = Quaternion.LookRotation(direction);
        arrow.transform.rotation = Quaternion.Slerp(arrow.transform.rotation, arrowDir, Time.deltaTime*5);
    }
    public void newEntry()
    {
        errorMsg.SetActive(true);
        errorTxt.text="System: New entry has been added to the journal.";
        entryAdded=true;
        Invoke("killErrorTxt",5f);
    }
    
    void killErrorTxt()
    {
        errorMsg.SetActive(false);
    }
    void changeGoal(int goalIndex)
    {
        foreach(Transform child in goals.transform)
        {
            if (child.name != "main")
            {
                child.gameObject.SetActive(false);
            }
        }
        goals.transform.GetChild(goalIndex).gameObject.SetActive(true);
    }
    void changeDialogue(int line)
    {
        foreach(Transform child in voices)
        {
            child.gameObject.SetActive(false);
        }
        voices.GetChild(line).gameObject.SetActive(true);
    }
    public void progressIndicator(float lvl,float ptxt){
        currentProgres+=lvl;
        percentProgress+=ptxt;
    }
    void hideAchievement()
    {
        foreach(GameObject achievement in achievements)
        {
            achievement.SetActive(false);
        }
    }
}
