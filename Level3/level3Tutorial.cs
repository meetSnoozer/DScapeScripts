using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class level3Tutorial : MonoBehaviour
{
    public TextMeshProUGUI progressPercent;
    public crushZoneGate gateSc;
     public Image puzzleFill;
    int phase = 0,pgr=0;
    GameObject dialogue,gate,trainExit,train,schedule;
    public TextMeshPro progressLabel;
    public playerMovement player;
    public Text errorTxt;
    public GameObject firstMission,conveyorView,crusherView,arrow,arrowTarget,resetButtonView,head,trainMission,portal,bridgeMission,lastTrigger,journalBlinkIndicator,deathScreen,errorMsg,puzzleMeter,neonFiller,lastClue;
    TMP_Text dialogueTxt;
    public Image filler;
    public Quaternion target,arrowDir;
    Quaternion targetloc;
    Vector3 targetPos;
    public bool onLook=true,arrowActive=true;
    public Transform voiceLines,pos1,pos2;
    public Level1Manager mainManager;
    Transform achievements;
    public GameObject carBlocks;
    bool entryAdded=false;
    bool cleared = false,dead=false;
    int stg = 0;
    string achievementsList="";
    public blockCheck blk;
    public float currentProgres=0.1f;
        Vector3 fillerOrigin;
        public float currentTarget=10f,currentAchieved=0f,percentProgress=0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fillerOrigin = neonFiller.transform.localPosition;
        achievementsList=PlayerPrefs.GetString("achievements","");
        achievements = GameObject.Find("achievements").transform;
        int progress = PlayerPrefs.GetInt("level3progress",0);
        pgr = progress;
        dialogue = GameObject.Find("DialogueTxt");
        Debug.Log(progress);
        dialogueTxt = dialogue.GetComponent<TMP_Text>();
        gate = GameObject.Find("gateview");
        trainExit = GameObject.Find("train exit sign");
        train = GameObject.Find("MainCar");
        schedule = GameObject.Find("DepartureOrder");
        if (progress == 2)
        {
            lastStage();
            stg=2;
        }
        if (progress == 1)
        {
            lookAtTrain();
            stg=1;
        }
        if (progress == 0)
        {
            startDialogue();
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
        if(stg==0&&percentProgress>=1f){
            viewExit();
            stg++;
        }
        if (arrowActive)
        {
            GuideArrow();
        }
        
        if (player.dead&&!dead)
        {
            player.moveable = false;
            dead=true;
            Invoke("playerDead",2f);
            
        }
        if (Input.GetKeyDown(KeyCode.Return)&&dead)
        {
            mainManager.respawn();
        }
        if (!onLook)
        {
            LookAtTarget();
        }
        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            switch (phase)
            {
                case 0:
                    startDialogue2();
                    phase++;
                    break;
                case 1:
                    queueIntro();
                    break;
                case 2:
                    lookAtBelt();
                    break;
                case 3:
                    lookAtResetButton();
                    break;
                case 4:
                    lookAtCrusher();
                    break;
                case 5:
                    puzzleStart();
                    break;
                case 6:
                    lookAtTrain();
                    break;
                case 7:
                    lookAtSchedule();
                    break;
            }
        }if (Input.GetKeyUp(KeyCode.Q)&&entryAdded)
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
    }
    void playerDead()
    {
        deathScreen.SetActive(true);
    }
    public void trySkip(){
        GameObject player=GameObject.Find("Player");
        CharacterController controller = player.GetComponent<CharacterController>();
        if(pgr==0){
            gateSc.skipPart();
            pgr++;
        }
        else if(pgr==1){
            controller.enabled=false;
            player.transform.position = pos1.position;
            controller.enabled=true;
            pgr++;
            blockersRemoved();
            carBlocks.SetActive(false);
        }
        else if(pgr>=2){
            controller.enabled=false;
            player.transform.position = pos2.position;
            controller.enabled=true;
        }
    }
    void GuideArrow()
    {
        targetPos = arrowTarget.transform.position;
        targetPos.y = arrow.transform.position.y;
        Vector3 direction = targetPos - arrow.transform.position;
        arrowDir = Quaternion.LookRotation(direction);
        arrow.transform.rotation = Quaternion.Slerp(arrow.transform.rotation, arrowDir, Time.deltaTime*5);
    }
    void changeLine(int phase)
    {
        foreach(Transform child in voiceLines)
        {
            child.gameObject.SetActive(false);
        }
        voiceLines.GetChild(phase).gameObject.SetActive(true);
    }
    public void closeArrow()
    {
        arrow.SetActive(false);
        arrowActive=false;
    }
    void LookAtTarget()
    {
        head.transform.rotation = Quaternion.Slerp(head.transform.rotation, target, Time.deltaTime*5);
    }
    void startDialogue()
    {
        dialogueTxt.text="If he thinks he can build a future out of our scrapped past, he’s dead wrong. \n\n[Left Shift]";
        changeLine(0);
    }
    void startDialogue2()
    {
        dialogueTxt.text = "I'm not coming just to stop him anymore... I have to bury his ideas once and for all.\n\n[Left Shift]";
        changeLine(1);
    }
    void queueIntro()
    {
        dialogueTxt.text = "I need to figure out a way out of here first. I don't think the portal is somewhere near this room.\n\n[Investigate how to open the gate]";
        firstMission.SetActive(true);
        changeLine(2);
    }
    public void intro2Conveyor()
    {
        dialogueTxt.text = "Oh! The gate automatically opens when the items are ready for disposal. It says here the garbages are being fed by a conveyor belt?\n\n[Left Shift]";
        phase = 2;
        arrow.SetActive(false);
        arrowActive = false;
        changeLine(3);
    }
    void lookAtBelt()
    {
        Vector3 direction = conveyorView.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        dialogueTxt.text = "There it is. The items seems color coded. I guess this will be first come first serve.\n\n[Left Shift]";
        phase=3;
        mainManager.showMechanic(0);
        onLook=false;
        player.rotateFree =false;
        Invoke("freeRotation",2.5f);
        changeLine(4);
    }
    void lookAtResetButton()
    {
        Vector3 direction = resetButtonView.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        dialogueTxt.text = "If I'm right that's the reset button, for when the scrap is stuck. I'm impressed, they really think this through...\n\n[Left Shift]";
        phase=4;
        onLook=false;
        player.rotateFree =false;
        Invoke("freeRotation",2.5f);
        changeLine(5);
    }
    void lookAtCrusher()
    {
        Vector3 direction = crusherView.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        dialogueTxt.text = "Finally that's the crusher. It prepares the debris when the container is filled. I definitely don't want to go under that thing, Jeez!\n\n[Left Shift]";
        phase=5;
        onLook=false;
        player.rotateFree =false;
        Invoke("freeRotation",2.5f);
        changeLine(6);
    }
    void puzzleStart()
    {
        dialogueTxt.text = "Enough talking, time to get to work\n\n[Remove all debris from the conveyor belt]";
        changeLine(7);
    }
    void freeRotation()
    {
        //player.rotateFree = true;
        onLook=true;
        player.rotateFree =true;
    }
    public void viewExit()
    {
        Vector3 direction = gate.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        dialogueTxt.text = "That does it. They just have to wait for the truck now. For me, its time to get out.\n\n[Walk out of the Crush Zone]";
        onLook=false;
        arrow.SetActive(true);
        blk.secondStage = true;
        arrowActive=true;
        arrowTarget = gate;
        player.rotateFree =false;
        Invoke("freeRotation",2.5f);
        PlayerPrefs.SetInt("level3progress",1);
        pgr = 1;
        filler.fillAmount=.33f;
        if(!achievementsList.Contains("First Come, First Served"))
        {
            achievements.GetChild(0).gameObject.SetActive(true);
            Invoke("hideAchievement",5f);
            achievementsList+="First Come, First Served-";
            PlayerPrefs.SetString("achievements",achievementsList);
        }
        puzzleMeter.SetActive(false);
        currentProgres = 0f;
        percentProgress = 0f;
        changeLine(8);
    }
    public void viewExit2()
    {
        Vector3 direction = trainExit.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        dialogueTxt.text = "That is the exit. But there's something in the way.\n\n[Left Shift]";
        onLook=false;
        phase = 6;
        player.rotateFree =false;
        Invoke("freeRotation",2.5f);
        changeLine(9);
    }
    void lookAtTrain()
    {
        Vector3 direction = train.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        dialogueTxt.text = "I think I can use the train to get out of here. I need to remove the blocking cars first.\n\n[Left Shift]";
        onLook=false;
        phase = 7;
        arrowTarget=train;
        player.rotateFree =false;
        trainMission.SetActive(true);
        Invoke("freeRotation",2.5f);
        changeLine(10);
    }
    void lookAtSchedule()
    {
        Vector3 direction = schedule.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        dialogueTxt.text = "Wait what's that? A color coded schedule? does it have something to do with the blocking cars?\n\n[Investigate The Cars]";
        onLook=false;
        mainManager.showMechanic(2);
        changeLine(11);
        player.rotateFree =false;
        puzzleMeter.SetActive(true);
        Invoke("freeRotation",2.5f);
    }
    public void arrivedOnCars()
    {
        arrow.SetActive(false);
        arrowActive = false;
    }
    public void blockersRemoved()
    {
        arrow.SetActive(true);
        arrowActive=true;
        arrowTarget = train;
        if(cleared) return;
        dialogueTxt.text = "I think it's good to go. Time to ride this bad boy...\n\n[Ride the train out of the junkyard.]";
        PlayerPrefs.SetInt("level3progress",2);
        pgr=2;
        filler.fillAmount=.67f;
        changeLine(12);
        cleared=true;
        puzzleMeter.SetActive(false);
        currentProgres = 0f;
        percentProgress = 0f;
        if(!achievementsList.Contains("Right of Way"))
        {
            achievements.GetChild(1).gameObject.SetActive(true);
            Invoke("hideAchievement",5f);
            achievementsList+="Right of Way-";
            PlayerPrefs.SetString("achievements",achievementsList);
        }
    }
    public void queueBridge(){
        dialogueTxt.text = "That's an interesting bridge.\n\n[Enter the portal]";
        PlayerPrefs.SetInt("level3progress",3);
        pgr = 3;
        bridgeMission.SetActive(false);
        filler.fillAmount=1f;
        changeLine(15);
        puzzleMeter.SetActive(false);
        currentProgres = 0f;
        percentProgress = 0f;
        if(!achievementsList.Contains("Queued to Perfection"))
        {
            achievements.GetChild(2).gameObject.SetActive(true);
            Invoke("hideAchievement",5f);
            achievementsList+="Queued to Perfection-";
            PlayerPrefs.SetString("achievements",achievementsList);
        }
    }
    void hideAchievement()
    {
        foreach(Transform child in achievements)
        {
            child.gameObject.SetActive(false);
        }
    }
    public void lastStage()
    {
         puzzleMeter.SetActive(true);
        mainManager.showMechanic(4);
        arrow.SetActive(true);
        arrowActive=true;
        arrowTarget = lastClue;
        dialogueTxt.text = "Oh no! The portal is on another island. There seems to be a bridge here. How do I access it?\n\n[Find a clue to cross the island]";
        Vector3 direction = portal.transform.position - head.transform.position;
        target = Quaternion.LookRotation(direction);
        lastTrigger.SetActive(false);
        player.rotateFree =false;
        onLook=false;
        changeLine(13);
        Invoke("freeRotation",2.5f);
    }
    public void queueClue()
    {
        dialogueTxt.text = "There it is, a note about the bridge.\n\n[Read the note to construct the bridge]";
        arrowActive = false;
        arrow.SetActive(false);
        bridgeMission.SetActive(true);
        changeLine(14);
    }
    public void newEntry()
    {
        errorTxt.text="System: New entry has been added to the journal.";
        errorMsg.SetActive(true);
        entryAdded=true;
        Invoke("killErrorTxt",5f);
    }
    void killErrorTxt()
    {
        errorMsg.SetActive(false);
        errorTxt.text="";
    }
    public void progressIndicator(float lvl,float ptxt){
        currentProgres+=lvl;
        percentProgress+=ptxt;
    }
}
