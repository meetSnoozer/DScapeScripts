using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
public class level2Tutorial : MonoBehaviour
{
    public TextMeshProUGUI progressPercent;
     public Image puzzleFill;
    public TextMeshPro progressLabel;
    public Level1Manager mng;
    public playerMovement player;
    public GameObject head,stackTarget,gateLock,levelMission,holder,endMission,arrowTarget,arrow,statues,hanoiLock,tubeLock,errorMsg,journalBlinkIndicator,puzzleMeter,neonFiller;
    bool ruinsDone = false,onLook=true,endIndicator=false,arrowActive=false;
    public Image levelfiller;
    Quaternion target,arrowDir;
    Vector3 targetPos;
    public yellowstandChecker ycheck;
    public greyCheck gcheck;
    public blueChecker bcheck;
    public redStandChecker rcheck;
    
    bool entryAdded = false;
    int pgr = 0;
    int tutorialPhase=0;
    int alternateStart=0;
    public Text txt,errorTxt;
    public TMP_Text keyCount;
    int keyCounter=0;
    public string area="";
    public Transform voiceLines,key1,key2,blue1,blue2,blue3,blue4,red1,red2,red3,red4,grey1,grey2,grey3,grey4,yellow1,yellow2,yellow3,yellow4,blueStand,yellowStand,redStand,greyStand,pos1,pos2;
    Transform achievementParent;
    public GameObject blockers, whooTrigger;
    string achievementsList="";
    public bool lastStage = false,coloredBlocks=false,hanoiStage=false;
    public float currentProgres=0.1f;
        Vector3 fillerOrigin;
        public float currentTarget=10f,currentAchieved=0f,percentProgress=0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        achievementsList=PlayerPrefs.GetString("achievements","");
        achievementParent = GameObject.Find("achievements").transform;
        fillerOrigin = neonFiller.transform.localPosition;
        //LookAtLock();
        int progress = PlayerPrefs.GetInt("level2progress",0);
        pgr = progress;
        if (progress== 0)
        {
            confusedDialogue();
        }
        else if (progress == 1)
        {
            changeLine(9);
        }
        else if (progress == 2)
        {
            changeLine(10);
        }
        if (arrowActive)
        {
            GuideArrow();
        }
    }

    // Update is called once per frame
    void Update()
    {   
        Vector3 cPos = fillerOrigin;
        currentProgres = currentProgres<0.1f ? 0.1f : currentProgres;
        cPos.y+=currentProgres;
        neonFiller.transform.localPosition = cPos;
        neonFiller.transform.localScale = new Vector3(5.4f, currentProgres, 1.35f);
        progressLabel.text = $"{Mathf.RoundToInt(percentProgress*100f)} %";
        progressPercent.text = $"{Mathf.RoundToInt(percentProgress*100f)} %";
        puzzleFill.fillAmount = percentProgress;
        GuideArrow();
        int keys=0;
        foreach(Transform item in holder.transform)
        {
            if (item.name.Contains("key"))
            {
                keys++;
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
        keyCount.text=$"{keys}/2";
        if (keys > keyCounter)
        {
            if (keys == 1)
        {
            txt.text = "I need another one. Where should I go now...\n\n[Find the other room]";
            keyCounter=1;
            levelfiller.fillAmount=.33f;
            PlayerPrefs.SetInt("level2progress",1);
            pgr = 1;
            string ky = PlayerPrefs.GetString("level2keys","");
                if (ky == "hanoi")
                {
                    ArrowOn(tubeLock);
                }
                if (ky == "tube")
                {
                    ArrowOn(hanoiLock);
                }
        }
        if (keys == 2)
        {
            txt.text = "I got the keys. Time to unlock that door. I just wish there is no curse waiting for me\n\n[Unlock the gate on the opening room]";
           keyCounter=2;
           levelfiller.fillAmount=.66f;
           PlayerPrefs.SetInt("level2progress",2);
           pgr=2;
           PlayerPrefs.SetString("level2keys","");
           ArrowOn(statues);
           lastStage = true;
        }
        }
        if (!onLook)
        {
            LookAtTarget();
        }
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            switch (tutorialPhase)
        {
            case 0:
                vacation();
                tutorialPhase++;
                break;
            case 1:
                LookAtLock();
                tutorialPhase++;
                break;
            case 2:
                showMainMission();
                LookAtRuin();
                tutorialPhase++;
                break;
        }
        }
        
    }
    public void trySkip(){
        GameObject player=GameObject.Find("Player");
        CharacterController controller = player.GetComponent<CharacterController>();
        blockers.SetActive(false);
        whooTrigger.SetActive(false);
        if (pgr== 0)
        {
            controller.enabled=false;
                player.transform.position = pos1.position;
                controller.enabled=true;
            changeLine(9);
            key1.SetParent(holder.transform);
            key1.gameObject.SetActive(false);
            
            pgr++;
        }
        else if (pgr == 1)
        {
            controller.enabled=false;
                player.transform.position = pos1.position;
                controller.enabled=true;
            changeLine(10);
            key2.SetParent(holder.transform);
            key2.gameObject.SetActive(false);
            pgr++;
        }
        else if (pgr == 2)
        {
            controller.enabled=false;
                player.transform.position = pos2.position;
                controller.enabled=true;
            fixStatues();
            //getOut();
            levelfiller.fillAmount=1f;
            pgr++;
        }
    }
    void fixStatues(){
        rcheck.allRed = true;
        gcheck.allGrey = true;
        bcheck.allBlue = true;
        ycheck.allYel = true;
    }
    void ArrowOn(GameObject trg)
    {
        arrowTarget = trg;
        arrow.SetActive(true);
        arrowActive = true;
    }
    void ArrowOff()
    {
        arrow.SetActive(false);
        arrowActive = false;
    }
    void changeLine(int phase)
    {
        foreach(Transform child in voiceLines)
        {
            child.gameObject.SetActive(false);
        }
        voiceLines.GetChild(phase).gameObject.SetActive(true);
    }
    void GuideArrow()
    {
        targetPos = arrowTarget.transform.position;
        targetPos.y = arrow.transform.position.y;
        Vector3 direction = targetPos - arrow.transform.position;
        arrowDir = Quaternion.LookRotation(direction);
        arrow.transform.rotation = Quaternion.Slerp(arrow.transform.rotation, arrowDir, Time.deltaTime*5);
    }
    void confusedDialogue()
    {
        txt.text = "Are you kidding me? I suppose I should be grateful. It could have been an active volcano. Or a shark tank. But no, it’s just... a desert?. An underground one?\n\n[Left Shift]";
        changeLine(0);
    }
    void vacation()
    {
        txt.text = "*sigh* I guess I could use a little vacation...I need to find a way out of here.\n\n[Left Shift]";
        changeLine(1);
    }
    void LookAtLock()
    {
        Vector3 direction = gateLock.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        player.rotateFree =false;
        onLook = false;
        txt.text = "My gut says I need to get on the other side of that gate.. Looks like it needs two keys, but this room is a total dead end. Time to go poking around elsewhere.\n[Left Shift]";
        changeLine(2);
        ArrowOn(stackTarget);
        Invoke("freeRotation",3f);
    }
    public void GoToStatues()
    {
        txt.text = "What in the world...? Those statues are a total mess. How did the pieces even end up like that? I’d better see if I can put them back where they belong.";
        endMission.SetActive(true);
        Vector3 direction = statues.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        //txt.text = "Maybe there is something behind that pile of rocks? I can't tell from all the way over here... guess I'm getting my steps in today.\n\n[Move closer to investigate the stones]";
        player.rotateFree =false;
        Invoke("freeRotation",3f);
        changeLine(11);
        ArrowOff();
        mng.showMechanic(4);
        puzzleMeter.SetActive(true);
    }
    public void getOut()
    {
        endMission.SetActive(false);
        levelfiller.fillAmount=1f;
        txt.text = "So that's the power of the ancients, huh? No time for talking, time to catch up.\n\n[Get to the portal]";
        changeLine(12);
        PlayerPrefs.SetInt("level2progress",3);
        pgr=3;
        if (!achievementsList.Contains("Altar Gorithm"))
        {
            achievementParent.GetChild(3).gameObject.SetActive(true);
            Invoke("hideAchievement",5f);
            achievementsList+="Altar Gorithm-";
            PlayerPrefs.SetString("achievements",achievementsList);
        }
        puzzleMeter.SetActive(false);
        currentProgres = 0f;
        percentProgress = 0f;
    }
    public void choosePath()
    {
        txt.text = "Whooo! Those rocks are heavy. Now, where should I go? There is two paths from here\n\n[Choose a path to Proceed]";
        changeLine(5);
        if (!achievementsList.Contains("Top Heavy"))
        {
            achievementParent.GetChild(0).gameObject.SetActive(true);
            Invoke("hideAchievement",5f);
            achievementsList+="Top Heavy-";
            PlayerPrefs.SetString("achievements",achievementsList);
        }
        
    } 
    void LookAtRuin()
    {
        Vector3 direction = stackTarget.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        txt.text = "Maybe there is something behind that pile of rocks? I can't tell from all the way over here... guess I'm getting my steps in today.\n\n[Move closer to investigate the stones]";
        player.rotateFree =false;
        Invoke("freeRotation",2f);
        onLook = false;
        changeLine(3);
    }
    public void hanoiView()
    {
        txt.text = "That seems familiar... Oh wait a hanoi tower? What are they doing here.\n\n[Move all blocks to the black holder]";
        hanoiLock.SetActive(true);
        area="hanoi";
        mng.showMechanic(1);
        changeLine(6);
        ArrowOff();
        hanoiStage=true;
        puzzleMeter.SetActive(true);
    }
    public void tubeView()
    {
        txt.text = "That looks interesting... How does that work?";
        //changeLine(7);
        mng.showMechanic(3);
        coloredBlocks = true;
        area ="tube";
        tubeLock.SetActive(true);
        ArrowOff();
        puzzleMeter.SetActive(true);
        
    }  
    void unblock()
    {
        hanoiLock.SetActive(false);
        tubeLock.SetActive(false);
    }
    public void getHanoiKey()
    {
        txt.text = "Done! Talk about a literal LIFO (Last-In, First-Out) workout. My Stack-logic is still sharp!\n\n[Collect the key]";
        if (!achievementsList.Contains("Leaning Tower of Logic"))
        {
            achievementParent.GetChild(1).gameObject.SetActive(true);
            Invoke("hideAchievement",5f);
            achievementsList+="Leaning Tower of Logic-";
            PlayerPrefs.SetString("achievements",achievementsList);
        }
        hanoiStage=false;
        PlayerPrefs.SetString("level2keys",area);
        unblock();
        changeLine(8);
        puzzleMeter.SetActive(false);
        currentProgres = 0f;
        percentProgress = 0f;
    }
    public void getTubeKey()
    {
        txt.text = "Done! Stack with limits? That's a hell of a twist! These people sure is on something.\n\n[Collect the key]";
        unblock();
        PlayerPrefs.SetString("level2keys",area);
        if (!achievementsList.Contains("Push It To The Limit"))
        {
            achievementParent.GetChild(2).gameObject.SetActive(true);
            Invoke("hideAchievement",5f);
            achievementsList+="Push It To The Limit-";
            PlayerPrefs.SetString("achievements",achievementsList);
        }
        puzzleMeter.SetActive(false);
        currentProgres = 0f;
        percentProgress = 0f;
    }
   
    void collectKey()
    {
        
        int keys=0;
        foreach(Transform item in holder.transform)
        {
            if (item.name.Contains("key"))
            {
                keys++;
            }
        }
        Debug.Log(keyCounter);
        keyCount.text=$"{keys}/2";
        if (keys == 1)
        {
            txt.text = "I need another one. Where should I go now...\n\n[Find the other room]";
            changeLine(9);
            string ky = PlayerPrefs.GetString("level2keys","");
                if (ky == "hanoi")
                {
                    ArrowOn(tubeLock);
                }
                if (ky == "tube")
                {
                    ArrowOn(hanoiLock);
                }
        }
        if (keys==2);
        {
            txt.text = "I got the keys. Time to unlock that door. I just wish there is no curse waiting for me\n\n[Unlock the gate on the opening room]";
            changeLine(10);
            levelMission.SetActive(false);
            ArrowOn(statues);
        }
    }
   
    void showMainMission()
    {
        levelMission.SetActive(true);
    }
    void LookAtTarget()
    {
         head.transform.rotation = Quaternion.Slerp(head.transform.rotation, target, Time.deltaTime*5);
    }
    void stackTutorial(){
        ruinsDone=true;
        player.rotateFree = true;
        txt.text = "I can see something glimmering, but these stones are standing in my way. Time to do some DIY demolition. \n\n[Goal: Dismantle the stone stack to clear a path]";
        changeLine(4);
        ArrowOff();
        mng.showMechanic(0);
        //Invoke("freeRotation",3f);
    }
        
    
    public void notify2Stack()
    {
       txt.text = "I can see something glimmering, but these stones are standing in my way. Time to do some DIY demolition. \n\n[Goal: Dismantle the stone stack to clear a path]";
        //Invoke("stackLesson",5f);
        changeLine(4);
        ArrowOff();
        mng.showMechanic(0);
    }
    void stackLesson()
    {
        txt.text = "Stack follows a First In Last Out format and only the top element is accessible.";
        Invoke("killText",5f);
    }
    void killText()
    {
        txt.text="";
    }
    void freeRotation()
    {
        player.rotateFree = true;
        onLook=true;
    }
    void hideAchievement()
    {
        foreach(Transform child in achievementParent)
        {
            child.gameObject.SetActive(false);
        }
    }
    public void findHiddenCat()
    {
        if(!achievementsList.Contains("Tomb Raider"))
        {
            achievementParent.GetChild(4).gameObject.SetActive(true);
            Invoke("hideAchievement",5f);
            achievementsList+="Tomb Raider-";
            PlayerPrefs.SetString("achievements",achievementsList);
        }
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
    public void progressIndicator(float lvl,float ptxt){
        currentProgres+=lvl;
        percentProgress+=ptxt;
    }
}
