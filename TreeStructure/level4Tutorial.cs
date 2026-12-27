using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
public class level4Tutorial : MonoBehaviour
{
    public TextMeshProUGUI progressPercent;
     public Image puzzleFill,completionFill;
    List<GameObject> achievements = new List<GameObject>();
    public GameObject achievement1,achievement2,achievement3,achievement4;
    public TextMeshPro progressLabel;
    int lvlPhase = 0,keyCount,pgr=0;
    public int activePost = 0;
    float clickRadius = 1.5f;
    List<string> chainList = new List<string>();
    public Text dialogueText,errorTxt;
    public TMP_Text countTxt,keyCountTxt;
    public Quaternion target,arrowDir;
    public GameObject exitDoor,head,tree1,t1Door,buttons,tree2,coloredTray,goals,holder,arrowTarget,arrow,errorMsg,journalBlinkIndicator,mainObj,symbols,deathScreen;
    public GameObject door2,door3,door4,door5,minidoor,puzzleTab,canvasMain,canvasTutorial,skew1,skew2,puzzleTab2,puzzleMeter,neonFiller;
    public Transform targets,postOrderBoxes,displayBoxes,preOrderBoxes,displayBoxes2,triggers;
    //public 
    Vector3 targetPos;
    string achievementsList="";
    public float currentProgres=0.1f;
        Vector3 fillerOrigin;
        public float currentTarget=10f,currentAchieved=0f,percentProgress=0f;
    bool nxt=false,entryAdded=false,keysCollected = false,dead=false,arrowActive=false,puzzleOn=false,sk1=false,sk2=false,puzzleOn2;
    public playerMovement player;
    public bool invComplete=false,lightActive=false,skewDone = false;
    public Level1Manager mainManager;
    public CharacterController controller;
    public Transform playerPos,spawner,voices,key1,key2,key3,key4,pos1,pos2,pos3,pos4;
    public WordTreeHandle sk1Display,sk1Tab,sk2Display,sk2Tab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        achievementsList=PlayerPrefs.GetString("achievements","");
        achievements.Add(achievement1);
        achievements.Add(achievement2);
        achievements.Add(achievement3);
        achievements.Add(achievement4);
        fillerOrigin = neonFiller.transform.localPosition;
        int progress=PlayerPrefs.GetInt("level5progress",0);
        pgr = progress;
        switch (progress)
        {
            case 0:
                spawnLoc(0);
                break;
            case 1:
                spawnLoc(1);
                t1Door.SetActive(false);
                triggers.GetChild(0).gameObject.SetActive(false);
                key1.SetParent(holder.transform);
                key1.gameObject.SetActive(false);
                break;
            case 2:
                spawnLoc(2);
                t1Door.SetActive(false);
                door2.SetActive(false);
                door3.SetActive(false);
                triggers.GetChild(0).gameObject.SetActive(false);
                triggers.GetChild(1).gameObject.SetActive(false);
                key1.SetParent(holder.transform);
                key1.gameObject.SetActive(false);
                key2.SetParent(holder.transform);
                key2.gameObject.SetActive(false);
                break;
            case 3:
                spawnLoc(3);
                t1Door.SetActive(false);
                door2.SetActive(false);
                door3.SetActive(false);
                minidoor.SetActive(false);
                door4.SetActive(false);
                triggers.GetChild(0).gameObject.SetActive(false);
                triggers.GetChild(2).gameObject.SetActive(false);
                triggers.GetChild(1).gameObject.SetActive(false);
                key1.SetParent(holder.transform);
                key1.gameObject.SetActive(false);
                key2.SetParent(holder.transform);
                key2.gameObject.SetActive(false);
                key3.SetParent(holder.transform);
                key3.gameObject.SetActive(false);
                break;
            case 4:
                spawnLoc(4);
                t1Door.SetActive(false);
                door2.SetActive(false);
                door3.SetActive(false);
                minidoor.SetActive(false);
                door4.SetActive(false);
                key1.SetParent(holder.transform);
                key1.gameObject.SetActive(false);
                key2.SetParent(holder.transform);
                key2.gameObject.SetActive(false);
                key3.SetParent(holder.transform);
                key3.gameObject.SetActive(false);
                key4.SetParent(holder.transform);
                key4.gameObject.SetActive(false);
                break;
            case 5:
                spawnLoc(5);
                t1Door.SetActive(false);
                door2.SetActive(false);
                door3.SetActive(false);
                minidoor.SetActive(false);
                door4.SetActive(false);
                door5.SetActive(false);

                break;
        }
        if (progress==0)
        {
            l4Start();
        }
    }
    void ArrowOn(GameObject trg)
    {
        arrowActive=true;
        arrow.SetActive(true);
        arrowTarget = trg;
    }
    public void trySkip(){
        GameObject player=GameObject.Find("Player");
        CharacterController controller = player.GetComponent<CharacterController>();
        switch (pgr)
        {
            case 0:
                //spawnLoc(1);
                t1Door.SetActive(false);
                triggers.GetChild(0).gameObject.SetActive(false);
                t1Door.SetActive(false);
                door2.SetActive(false);
                triggers.GetChild(0).gameObject.SetActive(false);
                triggers.GetChild(1).gameObject.SetActive(false);
                key1.SetParent(holder.transform);
                controller.enabled=false;
                player.transform.position = pos1.position;
                controller.enabled=true;
                key1.gameObject.SetActive(false);
                break;
            case 1:
                //spawnLoc(2);
                t1Door.SetActive(false);
                door2.SetActive(false);
                door3.SetActive(false);
                minidoor.SetActive(false);
                triggers.GetChild(0).gameObject.SetActive(false);
                triggers.GetChild(2).gameObject.SetActive(false);
                triggers.GetChild(1).gameObject.SetActive(false);
                controller.enabled=false;
                player.transform.position = pos2.position;
                controller.enabled=true;
                key1.SetParent(holder.transform);
                key1.gameObject.SetActive(false);
                key2.SetParent(holder.transform);
                key2.gameObject.SetActive(false);
                break;
            case 2:
                //spawnLoc(3);
                t1Door.SetActive(false);
                door2.SetActive(false);
                door3.SetActive(false);
                minidoor.SetActive(false);
                door4.SetActive(false);
                
                triggers.GetChild(0).gameObject.SetActive(false);
                triggers.GetChild(2).gameObject.SetActive(false);
                triggers.GetChild(1).gameObject.SetActive(false);
                
                key1.SetParent(holder.transform);
                key1.gameObject.SetActive(false);
                key2.SetParent(holder.transform);
                key2.gameObject.SetActive(false);
                key3.SetParent(holder.transform);
                key3.gameObject.SetActive(false);
                controller.enabled=false;
                player.transform.position = pos3.position;
                controller.enabled=true;
                break;
            case 3:
                //spawnLoc(4);
                door4.SetActive(false);
                t1Door.SetActive(false);
                door2.SetActive(false);
                door3.SetActive(false);
                minidoor.SetActive(false);
                door4.SetActive(false);
                controller.enabled=false;
                player.transform.position = pos4.position;
                controller.enabled=true;
                key1.SetParent(holder.transform);
                key1.gameObject.SetActive(false);
                key2.SetParent(holder.transform);
                key2.gameObject.SetActive(false);
                key3.SetParent(holder.transform);
                key3.gameObject.SetActive(false);
                key4.SetParent(holder.transform);
                key4.gameObject.SetActive(false);
                break;
            default:
                break;
        }
        pgr++;
    }
    void ArrowOff()
    {
        arrowActive=false;
        arrow.SetActive(false);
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
        currentProgres = currentProgres<0.1f ? 0.1f : currentProgres;
        Vector3 cPos = fillerOrigin;
        cPos.y+=currentProgres;
        neonFiller.transform.localPosition = cPos;
        neonFiller.transform.localScale = new Vector3(5.4f, currentProgres, 1.35f);
        progressLabel.text = $"{Mathf.RoundToInt(percentProgress*100f)} %";
        progressPercent.text = $"{Mathf.RoundToInt(percentProgress*100f)} %";
        puzzleFill.fillAmount = percentProgress;
        if(!skewDone && sk1Display.doorUnlocked && sk2Display.doorUnlocked)
        {
            sk1Display.root=true;
            openDoor1();
            closes1();
            closes2();
            skewDone = true;
        }
        if (player.dead&&!dead)
        {
            player.moveable = false;
            dead=true;
            Invoke("playerDead",2f);
            
        }
        if (Input.GetKeyDown(KeyCode.RightArrow) && puzzleOn)
{
    // Get the current container based on activePost
    Transform root = postOrderBoxes.GetChild(activePost);
    Transform root2 = displayBoxes.GetChild(activePost);
    preorderCheck chk = displayBoxes.GetComponent<preorderCheck>();
    if (root.childCount > 0)
    {
        // 1. Find which child is currently active BEFORE deactivating anything
        int currentActiveIndex = GetActiveChildIndex(root);

        // 2. Deactivate the current child (if one was active)
        if (currentActiveIndex != -1)
        {
            root.GetChild(currentActiveIndex).gameObject.SetActive(false);
            root2.GetChild(currentActiveIndex).gameObject.SetActive(false);
        }

        // 3. Calculate the next index, wrapping around to 0 if at the end
        int nextIndex = (currentActiveIndex + 1) % root.childCount;

        // 4. Activate the next child
        root.GetChild(nextIndex).gameObject.SetActive(true);
        root2.GetChild(nextIndex).gameObject.SetActive(true);
        chk.checkVals();
        Debug.Log($"Post: {activePost} changed from index {currentActiveIndex} to {nextIndex}");
    }
}
if (Input.GetKeyDown(KeyCode.LeftArrow) && puzzleOn)
{
    // Get the current container based on activePost
    Transform root = postOrderBoxes.GetChild(activePost);
    Transform root2 = displayBoxes.GetChild(activePost);
    preorderCheck chk = displayBoxes.GetComponent<preorderCheck>();
    if (root.childCount > 0)
    {
        // 1. Find which child is currently active BEFORE deactivating anything
        int currentActiveIndex = GetActiveChildIndex(root);

        // 2. Deactivate the current child (if one was active)
        if (currentActiveIndex != -1)
        {
            root.GetChild(currentActiveIndex).gameObject.SetActive(false);
            root2.GetChild(currentActiveIndex).gameObject.SetActive(false);
        }

        // 3. Calculate the next index, wrapping around to 0 if at the end
        int nextIndex = (currentActiveIndex - 1 + root.childCount) % root.childCount;

        // 4. Activate the next child
        root.GetChild(nextIndex).gameObject.SetActive(true);
        root2.GetChild(nextIndex).gameObject.SetActive(true);
        chk.checkVals();
        Debug.Log($"Post: {activePost} changed from index {currentActiveIndex} to {nextIndex}");
    }
}
//postorder tablet
if (Input.GetKeyDown(KeyCode.RightArrow) && puzzleOn2)
{
    // Get the current container based on activePost
    Transform root = preOrderBoxes.GetChild(activePost);
    Transform root2 = displayBoxes2.GetChild(activePost);
    postOrderCheck chk = displayBoxes2.GetComponent<postOrderCheck>();
    if (root.childCount > 0)
    {
        // 1. Find which child is currently active BEFORE deactivating anything
        int currentActiveIndex = GetActiveChildIndex(root);

        // 2. Deactivate the current child (if one was active)
        if (currentActiveIndex != -1)
        {
            root.GetChild(currentActiveIndex).gameObject.SetActive(false);
            root2.GetChild(currentActiveIndex).gameObject.SetActive(false);
        }

        // 3. Calculate the next index, wrapping around to 0 if at the end
        int nextIndex = (currentActiveIndex + 1) % 13;

        // 4. Activate the next child
        root.GetChild(nextIndex).gameObject.SetActive(true);
        root2.GetChild(nextIndex).gameObject.SetActive(true);
        chk.checkVals();
        Debug.Log($"Post: {activePost} changed from index {currentActiveIndex} to {nextIndex}");
    }
}
if (Input.GetKeyDown(KeyCode.LeftArrow) && puzzleOn2)
{
    // Get the current container based on activePost
    Transform root = preOrderBoxes.GetChild(activePost);
    Transform root2 = displayBoxes2.GetChild(activePost);
    postOrderCheck chk = displayBoxes2.GetComponent<postOrderCheck>();
    if (root.childCount > 0)
    {
        // 1. Find which child is currently active BEFORE deactivating anything
        int currentActiveIndex = GetActiveChildIndex(root);

        // 2. Deactivate the current child (if one was active)
        if (currentActiveIndex != -1)
        {
            root.GetChild(currentActiveIndex).gameObject.SetActive(false);
            root2.GetChild(currentActiveIndex).gameObject.SetActive(false);
        }

        // 3. Calculate the next index, wrapping around to 0 if at the end
        int nextIndex = (currentActiveIndex - 1+13) % 13;

        // 4. Activate the next child
        root.GetChild(nextIndex).gameObject.SetActive(true);
        root2.GetChild(nextIndex).gameObject.SetActive(true);
        chk.checkVals();
        Debug.Log($"Post: {activePost} changed from index {currentActiveIndex} to {nextIndex}");
    }
}
if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (sk1)
            {
                sk1Display.moveNodeCursorLeft();
                sk1Tab.moveNodeCursorLeft();
            }
            if (sk2)
            {
                sk2Display.moveNodeCursorLeft();
                sk2Tab.moveNodeCursorLeft();
            }
        }
if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (sk1)
            {
                sk1Display.moveNodeCursorRight();
                sk1Tab.moveNodeCursorRight();
            }
            if (sk2)
            {
                sk2Display.moveNodeCursorRight();
                sk2Tab.moveNodeCursorRight();
            }
        }
if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (sk1)
            {
                sk1Display.cursorDown();
                sk1Tab.cursorDown();
            }
            if (sk2)
            {
                sk2Display.cursorDown();
                sk2Tab.cursorDown();
            }
           
        }
if (Input.GetKeyDown(KeyCode.R))
        {
            if (sk1)
            {
                sk1Display.resetTree();
                sk1Tab.resetTree();
            }
            if (sk2)
            {
                sk2Display.resetTree();
                sk2Tab.resetTree();
            }
            
        }
        mouseClick();
        keyCount = 0;
        if (!player.rotateFree)
        {
            LookAtTarget();
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (puzzleOn)
            {
                closeTab();
            }
            if (puzzleOn2)
            {
                closeTab2();
            }
            if (sk1)
            {
                closes1();
            }
            if (sk2)
            {
                closes2();
            }
            
        }
        if (Input.GetKeyDown(KeyCode.LeftShift)&&!nxt)
        {
            switch (lvlPhase)
            {
                case 0:
                    dialogueText.text="There is no key in sight though. I need to find an opening somewhere.";
                    changeDialogue(1);
                    lvlPhase++;
                    nxt=true;
                    break;
                case 1:
                    dialogueText.text = "I think I need to convert it into something though. I wonder what it could be.";
                    lvlPhase++;
                    nxt=true;
                    puzzleMeter.SetActive(true);
                    break;
                case 2:
                    dialogueText.text="Now where are those keys...";
                    changeDialogue(2);
                    lvlPhase++;
                    nxt=true;
                    break;
                case 4:
                    dialogueText.text = "There are 512 possible combinations with this. Thats 500 too many. I need to find some clue about this combination.";
                    lvlPhase++;
                    nxt=true;
                    ArrowOn(targets.GetChild(2).gameObject);
                    break;
                case 5:
                    dialogueText.text = "There's the symbols again. If I remember it correctly thats Left,Root,Right. That's in order this time. *sigh*";
                    lvlPhase++;
                    changeDialogue(6);
                    nxt = true;
                    changeGoal(5);
                    mainManager.showMechanic(7);
                    setViewTarget(symbols.transform);
                    break;
            }

        }
        
        foreach(Transform child in holder.transform)
        {
            
            if (child.name == "key")
            {
                keyCount+=1;
            }
            
        }
        
        if (keyCount == 4 && !keysCollected)
        {
            completeKeys();
            keysCollected = true;
        }
        //countTxt.text=$"[collect the remaining keychains]";
        keyCountTxt.text = $"[ Collect 4 keys ( {keyCount} / 4 ) ]";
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
    int GetActiveChildIndex(Transform parent)
{
    for (int i = 0; i < parent.childCount; i++)
    {
        if (parent.GetChild(i).gameObject.activeSelf)
            return i;
    }
    return -1; // none active
}
    void l4Start()
    {
        dialogueText.text="There's the only exit here. But I need four keys. I think that's overkill.\n\n[Press Tab to continue]";
        changeDialogue(0);
        arrowTarget = triggers.GetChild(0).gameObject;
        setViewTarget(exitDoor.transform);
        nxt=false;
    }
    private void mouseClick()
    {
        if (puzzleOn)
        {if (Input.GetMouseButtonDown(0)) {
        // Create a ray from the camera through the mouse position
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // Perform the raycast
        if (Physics.Raycast(ray, out hit)) {
            // Check if the ray hit the object this script is attached to
            if (hit.transform == transform) {
                // The cursor was over the object when clicked!
                // Do something here, like interact or select
                Debug.Log("Object clicked!");
            }
        }
    }
        }
        
        // Add your click logic here
    }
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
    public void setTarget(Transform targetObj)
    {
                player.rotateFree =false;
                Vector3 direction = targetObj.transform.position - head.transform.position;
                target = Quaternion.LookRotation(direction);
                //Invoke("freeRotation",2f);
    }
    void freeRotation()
    {
        player.rotateFree =true;
    }
    public void openPuzzleTab()
    {
        Cursor.visible = true;
        puzzleOn = true;
        puzzleTab.SetActive(true);
        canvasMain.SetActive(false);
        canvasTutorial.SetActive(false);
        player.moveable = false;
    }
    public void openPuzzleTab2()
    {
        Cursor.visible = true;
        puzzleOn2 = true;
        puzzleTab2.SetActive(true);
        canvasMain.SetActive(false);
        canvasTutorial.SetActive(false);
        player.moveable = false;
    }
    public void closeTab2()
    {
        Cursor.visible = false;
        puzzleOn2 = false;
        puzzleTab2.SetActive(false);
        canvasMain.SetActive(true);
        canvasTutorial.SetActive(true);
        player.moveable = true;
        freeRotation();
    }
    public void closeTab()
    {
        puzzleOn = false;
        Cursor.visible = false;
        puzzleTab.SetActive(false);
        freeRotation();
        canvasMain.SetActive(true);
        canvasTutorial.SetActive(true);
        player.moveable = true;
    }
    public void opens1()
    {
        Cursor.visible = true;
        sk1 = true;
        skew1.SetActive(true);
        canvasMain.SetActive(false);
        canvasTutorial.SetActive(false);
        player.moveable = false;
    }
    public void closes1()
    {
        sk1 = false;
        Cursor.visible = false;
        skew1.SetActive(false);
        freeRotation();
        canvasMain.SetActive(true);
        canvasTutorial.SetActive(true);
        player.moveable = true;
    }
    public void opens2()
    {
        Cursor.visible = true;
        sk2 = true;
        skew2.SetActive(true);
        canvasMain.SetActive(false);
        canvasTutorial.SetActive(false);
        player.moveable = false;
    }
    public void closes2()
    {
        sk2 = false;
        Cursor.visible = false;
        skew2.SetActive(false);
        freeRotation();
        canvasMain.SetActive(true);
        canvasTutorial.SetActive(true);
        player.moveable = true;
    }
    public void lookAtTree1()
    {
        setViewTarget(tree1.transform);
        dialogueText.text="A tree lock mechanism? These library folks are such nerds.\n\n[Press Tab to continue]";
        nxt=false;
        changeGoal(0);
        changeDialogue(3);
        mainManager.showMechanic(0);
    }
    public void openDoor1()
    {
        setViewTarget(t1Door.transform);
        dialogueText.text="That's kinda creative...\n\n[Press Tab to continue]";
        puzzleMeter.SetActive(false);
        currentProgres = 0f;
        percentProgress = 0f;
        nxt=false;
        lvlPhase = 2;

        if(!achievementsList.Contains("Completely One Sided"))
        {
            achievement1.SetActive(true);
        Invoke("hideAchievement",5f);
        achievementsList+="Completely One Sided-";
        PlayerPrefs.SetString("achievements",achievementsList);
        }

        changeDialogue(4);
        PlayerPrefs.SetInt("level5progress",1);
        pgr = 1;
        ArrowOn(targets.GetChild(0).gameObject);
    }
    public void wrongPassword()
    {
        dialogueText.text = "I guess that's not it...";
        changeDialogue(5);
    }
    public void obviousTrap()
    {
        dialogueText.text="I knew 'open' will be a trap. It's too obvious";
    }
    public void lookAtLock()
    {
        dialogueText.text="Another one of those tricky locks. I better check that out.\n\n[Tinker with the lock mechanism]";
        setViewTarget(buttons.transform);
        ArrowOn(targets.GetChild(1).gameObject);
    }
    public void binaryCode()
    {
        dialogueText.text="It seems like a binary coded lock. The entries only varies from 0 and 1.\n\n[Press Tab]";
        nxt=false;
        lvlPhase=4;
        changeGoal(1);
    }
    public void viewTree2()
    {
        dialogueText.text="Another tree mechanism. How is it related to the lock though?\n\n[Investigate the tree mechanism]";
        ArrowOff();
    }
    public void tree2Open()
    {
        dialogueText.text = "Seems like a binary tree. And each leaf node opens a cabinet door. But it is empty. It doesn't make sense.";
        invComplete = true;
        mainManager.showMechanic(1);
    }
    public void tree2Activated()
    {
        dialogueText.text="There it is. Each cabinet actually have a corresponding colored light... and a unique digit? How are they related to that lock? Better look around a bit more";
        lightActive = true;
    }
    public void binaryLockActive()
    {
        dialogueText.text="Thank goodness. Brute forcing that will be my nightmare. The numbers on the tree bothers me though. What are they supposed to stand for?";
        goals.transform.GetChild(1).gameObject.SetActive(false);
        PlayerPrefs.SetInt("level5progress",2);
        ArrowOn(coloredTray);
    }
    public void colorAndDigit()
    {
        //dialogueText.text = "Hmmm... This shelf seems familiar. The color... The digits-- That's right! Maybe it is related to that tree structure. That said, I need to find the other keys for this.";
        //setViewTarget(coloredTray.transform);
        dialogueText.text="Another tree. This time the nodes are already connected. Have to find a clue about this.";
        setViewTarget(tree2.transform);
        changeDialogue(7);
        mainManager.showMechanic(4);
        changeGoal(2);
    }
   
    public void treeRoom()
    {
        dialogueText.text="I hear a door open. I have to check it out.";
        goals.transform.GetChild(2).gameObject.SetActive(false);
        ArrowOn(targets.GetChild(3).gameObject);
    }
    public void treeRoom2()
    {
        dialogueText.text="Another tree. This time the nodes are already connected. Have to find a clue about this.";
        setViewTarget(tree2.transform);
        changeDialogue(7);
    }
    public void preorderDone()
    {
        dialogueText.text="Traversals... It takes me back. I use to organize my files just like this.";
        PlayerPrefs.SetInt("level5progress",2);
        pgr=2;
        ArrowOn(targets.GetChild(4).gameObject);
        changeDialogue(9);
        if(!achievementsList.Contains("Root Privilege"))
        {
            achievement2.SetActive(true);
        Invoke("hideAchievement",5f);
        achievementsList+="Root Privilege-";
        PlayerPrefs.SetString("achievements",achievementsList);
        }
        puzzleMeter.SetActive(false);
        currentProgres = 0f;
        percentProgress = 0f;
    }
    
    void GuideArrow()
    {
        targetPos = arrowTarget.transform.position;
        targetPos.y = arrow.transform.position.y;
        Vector3 direction = targetPos - arrow.transform.position;
        arrowDir = Quaternion.LookRotation(direction);
        arrow.transform.rotation = Quaternion.Slerp(arrow.transform.rotation, arrowDir, Time.deltaTime*5);
    }
    public void binaryClue()
    {
        dialogueText.text="Hmmm... So the code for that lock is based on the color inside the cabinet doors. Its saying something about a sub tree. Better Find these colors first.";
        mainManager.showMechanic(2);
    }
    public void traversal1Clue()
    {
        dialogueText.text="So they assigned those colors with numbers. Then used pre order traversal to arrange the lock. Interesting, I have to figure that out.";
        changeGoal(3);
        changeDialogue(8);
        puzzleMeter.SetActive(true);
        mainManager.showMechanic(5);
    }
    public void postOrderChairs()
    {
        dialogueText.text="They arrange the chairs using postorder traversal. That's some dedication right there. I have to follow their plan.";
        changeGoal(4);
        changeDialogue(10);
        mainManager.showMechanic(6);
        puzzleMeter.SetActive(true);
    }
    public void postOrderDone()
    {
        changeDialogue(11);
        dialogueText.text="That was some work. I feel bad for this library folks";
        PlayerPrefs.SetInt("level5progress",3);
        pgr=3;
        if(!achievementsList.Contains("Saving the Root for Last"))
        {
            achievement3.SetActive(true);
        Invoke("hideAchievement",5f);
        achievementsList+="Saving the Root for Last-";
        PlayerPrefs.SetString("achievements",achievementsList);
        }
        puzzleMeter.SetActive(false);
        currentProgres = 0f;
        percentProgress = 0f;
    }
    public void inorderSteps()
    {
        dialogueText.text="What in the world? Now even the floor is giving up? Only some tiles got left. I have to be careful though...\n\n[Press Tab to continue]";
        lvlPhase = 5;
        nxt = false;
        ArrowOff();
        changeDialogue(12);
        puzzleMeter.SetActive(true);
    }

    void completeKeys()
    {
        changeDialogue(13);
        dialogueText.text = "I got all 4 keys now. Time to get out of here.";
        changeGoal(6);
        mainObj.SetActive(false);
        PlayerPrefs.SetInt("level5progress",4);
        pgr=4;
        ArrowOn(targets.GetChild(5).gameObject);
        puzzleMeter.SetActive(false);
        if(!achievementsList.Contains("Left Behind"))
        {
            achievement4.SetActive(true);
        Invoke("hideAchievement",5f);
        achievementsList+="Left Behind-";
        PlayerPrefs.SetString("achievements",achievementsList);
        }
    }
    //misc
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
