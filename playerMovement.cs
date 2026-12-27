using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;
public class playerMovement : MonoBehaviour
{
    public AudioSource dropFxSource,grabFXSource;
    public AudioClip dropFXClip,grabFXClip;
    public GameObject Spawner;
    public level3Tutorial tutorial3;
    public level2Tutorial tutorial2;
    public level4Tutorial t4;
    public level5Tutorial t5;
    public Animator anim;
    
    GameObject currentSkin;
    public GameObject WalkingSoundFX,grabGuide,mirrorGuide,puzzleInd;
    public Level1Manager manager;
    public level1Tutorial tutorial;
    
    public holdItem holderScript;
    public dispenseBlock dispenser;
    public rotateWheel rotator;
    public shooterScript shooter;
    public float xrot=0f,yrot=0f,cd=1f;
    Camera mainCam;
    public CharacterController controller;
    Vector3 velocity,delta;
    public Rigidbody grabbedrb; 
    public Transform grabbedobject,draggedobject;
    public GameObject head,holder,feet;
    float x,z,gravity = -9.81f * 2,jumpHeight=5f,grabDistance=0f;
    float speed = 10f,xRotation=0f,yRotation=0f,mouseSpeed=500f,radius=1.2f;
    bool grounded = true,deathPlay=false;
    bool canClimbe = false,dragging=false,running=false,grabbing,restrictrb=false;
    public bool moveable = false, rotateFree= true, freshCut=false,dead=false;
    public Text desc;
    Renderer moveableObj;
    Renderer collectibleObj;
    string mode;
    GameObject hand;
    public GameObject headPrefab,bodyPrefab,gearSlot;
    Vector3 refPoint;
    GameObject crankWheel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //currentSceneName = SceneManager.GetActiveScene().name;
        GameObject pointers = GameObject.Find("pointers");
        mode=PlayerPrefs.GetString("mode");
        //GameObject mng = GameObject.Find("GameStateManager");
        //GameObject mng3 = GameObject.Find("Manager");
        //manager = mng.GetComponent<Level1Manager>();
        //tutorial = mng.GetComponent<level1Tutorial>();
        //tutorial3=mng3.GetComponent<level3Tutorial>();
        //rb=GetComponent<Rigidbody>();
        controller = GetComponent<CharacterController>();
        //controller = GetComponentInChildren<CharacterController>();
        mainCam = GetComponentInChildren<Camera>();
        moveableObj = null;
        collectibleObj=null;
        Spawner = GameObject.Find("Spawner");
        desc = GameObject.Find("pointerText").GetComponent<Text>();
        hand = pointers.transform.Find("hand").gameObject;


    }
    void FixedUpdate(){
        if(hand == null)
        {
            GameObject pointers = GameObject.Find("pointers");
            hand = pointers.transform.Find("hand").gameObject;
        }
        if(grabbedrb!=null){
            moveObject();
            grabGuide.SetActive(true);
        }
        if (grabbedrb == null)
        {
            grabbedobject= null;
            grabbing=false;
            grabGuide.SetActive(false);
        }
        if (restrictrb)
        {
            //Transform refPoint = GameObject.Find("reference").transform;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
    {
        Vector3 dir = hit.point - refPoint;
        //dir.y = 0;
        //Vector3 dir2=new Vector3(dir.x,90f,90f);
        //crankWheel.transform.rotation = Quaternion.LookRotation(dir2);
        float angle = Mathf.Atan2(dir.y, dir.z) * Mathf.Rad2Deg;

crankWheel.transform.rotation = Quaternion.Euler(
    angle,
    90f,
    90f
);
    }
        }
    }
    // Update is called once per frame
    void Update()
    {
        cd-=Time.deltaTime;
        anim.SetBool("grabbing",grabbing);
        if (mainCam == null)
        {
            mainCam=Camera.main;
        }
        if (controller == null)
        {
            controller = GetComponent<CharacterController>();
        }
        
       
            currentSkin = GameObject.FindWithTag("Respawn");
        anim = currentSkin.GetComponent<Animator>();
        
        if (moveable)
        {
            movement();
            controller.Move(velocity*Time.deltaTime);
        }
            

        checkGround();
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!controller.enabled)
            {
                transform.SetParent(null);
                controller.enabled=true;
            }
            JumpHandle();
        }
        if (!manager.paused&&rotateFree&&!manager.viewMechanic)
        {
            rotateView();
        }
       
        if (dragging)
        {
            RotateDrag();
        }

        target();
         if(Input.GetMouseButtonUp(0)){
            releaseObject();
            restrictrb=false;
        }
        if (grabbedrb != null && (Input.GetKey(KeyCode.Z) || Input.GetKey(KeyCode.C)||Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.E)))
        {
            rotateHeldObject();
        }
        
        adjustCamera();
        if (moveableObj != null)
        {
            
        }
        anim.SetBool("running",running);
        if (dead && !deathPlay)
        {
            playDeathAnim();
            deathPlay=true;
        }
        if (mirrorGuide != null)
        {
            mirrorGuide.SetActive(dragging);
        }
        
    }
    void checkGround()
    {
        
        RaycastHit hit;
        if(Physics.Raycast(feet.transform.position,-feet.transform.up,out hit, 0.4f))
        {
            grounded = true;
            anim.SetBool("land",true);
            anim.SetBool("jumping",false);
            if (hit.transform.name == "cart")
            {
                controller.enabled=false;
                transform.SetParent(hit.transform);
            }
         
            if (hit.transform.name == "Grass")
            {
                controller.enabled=false;
            transform.position = Spawner.transform.position;
            controller.enabled=true;
            }
        }
        else
        {
            grounded = false;
            //transform.SetParent(null);
        }
    }
    void movement(){
        velocity.y+=gravity*Time.deltaTime;
        
        z = Input.GetAxisRaw("Vertical");
        x = Input.GetAxisRaw("Horizontal");
        if ((z != 0f || x != 0f)&&grounded)
        {
            running=true;
            WalkingSoundFX.SetActive(true);
        }
        else
        {
            WalkingSoundFX.SetActive(false);
            running=false;
        }

        Vector3 camForward = mainCam.transform.forward;
        camForward.y = 0f;
        camForward.Normalize();
        Vector3 camRight = mainCam.transform.right;
        camRight.y = 0f;
        camRight.Normalize();
        Vector3 moveDirection = (camForward * z + camRight * x).normalized;
        moveDirection *= speed*Time.deltaTime;
        if (moveDirection != Vector3.zero)
    {
        float rotationSpeed = 10f; // Adjust this to make turning snappier or smoother
        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
        headPrefab.transform.rotation = Quaternion.Slerp(headPrefab.transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        bodyPrefab.transform.rotation = Quaternion.Slerp(bodyPrefab.transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
        if (grounded && velocity.y < -2f)
        {
            velocity.y=-2f;
        }
        //Vector3 move = transform.right*x+transform.forward*z;
        //controller.Move(-move*speed*Time.deltaTime);
        controller.Move(moveDirection);

    }
    void rotateView(){
        float mouseX = Input.GetAxis("Mouse X") * mouseSpeed * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSpeed * Time.deltaTime;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation,-90f,90f);
        yRotation += mouseX;
        head.transform.localRotation = Quaternion.Euler(xRotation,0f,0f);
        transform.localRotation= Quaternion.Euler(0f,yRotation,0f);
        if (mouseX < 0f)
        {
            yrot -= mouseX;
        }
        else
        {
            yrot += mouseX;
        }
        if (mouseY < 0f)
        {
            xrot -= mouseY;
        }
        else
        {
            xrot += mouseY;
        }
        
       
    }
    void JumpHandle(){
        anim.SetBool("jumping",true);
        anim.SetBool("land",false);
        if (grounded)
        {
            velocity.y=Mathf.Sqrt(jumpHeight*-2f*gravity);
            
            controller.enabled=true;   
        }
    }
    void target(){  
        RaycastHit hit;
        Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
        LayerMask ignore = LayerMask.GetMask("skip");
       if(Physics.Raycast(mainCam.transform.position, mainCam.transform.forward, out hit, 25.0f,~ignore)){
        
            moveableObj = hit.transform.GetComponent<Renderer>();
            desc.text=hit.transform.name;
            if (hit.transform.name.Contains("Vector"))
            {
                desc.text+="\n(Right Click to cover/uncover)";
            }
            if (puzzleInd!=null)
            {
                if (hit.transform.tag == "postOrderDisp" || hit.transform.tag == "preorderDisp" || hit.transform.tag == "treeC1" || hit.transform.tag == "sliders")
            {
                puzzleInd.SetActive(true);
            }
            else
            {
                puzzleInd.SetActive(false);
            }
            }
            if (hit.rigidbody != null)
            {
                hand.SetActive(true);
            }
            else
            {
                hand.SetActive(false);
            }
            
            if(hit.rigidbody != null && Input.GetMouseButtonDown(0) &&!hit.transform.tag.Contains( "queueCart")){
                if (hit.transform.tag == "powerConnector")
                {
                    GameObject cloneConnector = Instantiate(hit.transform.gameObject,hit.transform.position,Quaternion.identity);
                }
                
                grabObject(hit.transform);
                grabDistance=hit.distance;
            }
            if(hit.rigidbody != null && Input.GetMouseButtonDown(0) && hit.transform.name.Contains( "Crank Holder")){
                
                refPoint = GameObject.Find("reference").transform.position;
                restrictrb=true;
                radius = Vector3.Distance(hit.transform.position,refPoint);
                crankWheel = hit.transform.parent.gameObject;
            }
            if (hit.transform.tag == "door"&&Input.GetMouseButtonUp(0))
            {
                l1door1 door = hit.transform.gameObject.GetComponent<l1door1>();
                door.move();
            }
            if (hit.transform.tag == "crankWheelButton"&&Input.GetMouseButtonUp(0))
            {
                crankerButton crank = hit.transform.gameObject.GetComponent<crankerButton>();
                crank.WheelRotation();
                if (!t5.s1&&gearSlot.transform.GetChild(0)!=null)
                {
                    t5.clockInput();
                    t5.s1 = true;
                }
            }
            if (hit.transform.tag == "drawer" && Input.GetMouseButtonUp(0))
            {
                drawer drawerLayer = hit.transform.gameObject.GetComponent<drawer>();
                drawerLayer.moveLayer();
            }
            if(hit.transform.tag=="collectibleItem"&&Input.GetMouseButtonUp(0)){
                hit.transform.SetParent(holder.transform);
                hit.transform.gameObject.SetActive(false);
                if(hit.transform.name=="Good Gear")
                {
                    BoxCollider boxCol = hit.transform.GetComponent<BoxCollider>();
    if (boxCol != null)
    {
        boxCol.enabled = false;
    }
                }
            }
            if(hit.transform.tag.Contains("lvlClue")&&Input.GetMouseButtonUp(0)){
                //manager.currentMaxPages++;
                Destroy(hit.transform.gameObject);
                //int page = hit.transform.name[hit.transform.name.Length-1]-'0';
                string tag= hit.transform.name;
                switch (tag)
                {
                    case "Mysterious Journal Entry":
                        manager.unlockPage(0);
                        tutorial.newEntry();
                        //tutorial.viewPage();
                        break;
                    case "Mysterious Journal Entry (1)":
                        manager.unlockPage(1);
                        tutorial.newEntry();
                        //tutorial3.intro2Conveyor();
                        //tutorial.viewPage();
                        break;
                    case "Mysterious Journal Entry (2)":
                        manager.unlockPage(2);
                        tutorial.newEntry();
                        tutorial.viewPage();
                        tutorial3.queueClue();
                        break;
                    case "Mysterious Journal Entry (3)":
                        manager.unlockPage(3);
                        tutorial.newEntry();
                        tutorial.lockCombination();
                        break;
                    case "Mysterious Journal Entry (4)":
                        manager.unlockPage(4);
                        tutorial.newEntry();
                        tutorial.exitRoomClue();
                        break;
                    case "Mysterious Journal Entry (5)":
                        manager.unlockPage(0);
                        tutorial3.newEntry();
                        tutorial3.intro2Conveyor();
                        break;
                    case "Mysterious Journal Entry (6)":
                        manager.unlockPage(1);
                        tutorial3.newEntry();
                        //tutorial3.intro2Conveyor();
                        break;
                    case "Mysterious Journal Entry (7)":
                        manager.unlockPage(2);
                        tutorial3.newEntry();
                        tutorial3.queueClue();
                        break;
                    default:
                    case "Memory Card 8":
                        manager.unlockPage(0);
                        t4.binaryClue();
                        t4.newEntry();
                        break;
                    case "Memory Card 9":
                        manager.unlockPage(1);
                        t4.traversal1Clue();
                        t4.newEntry();
                        break;
                    case "Memory Card 10":
                        manager.unlockPage(2);
                        t4.postOrderChairs();
                        t4.newEntry();
                        break;
                    case "Memory Card 11":
                        manager.unlockPage(0);
                        t5.inputComp();
                        t5.newEntry();
                        break;
                    case "Memory Card 12":
                        manager.unlockPage(1);
                        t5.newEntry();
                        t5.reduceMemory();
                        break;
                    case "Memory Card 13":
                        manager.unlockPage(2);
                        t5.newEntry();
                        t5.powerClue();
                        break;
                    case "Memory Card 14":
                        t5.sortOrderClue();
                        manager.unlockPage(3);
                        t5.newEntry();
                        break;
                }
                //manager.unlockPage(0);
                Destroy(hit.transform.gameObject);
            }
            if (hit.transform.tag == "lockerTxt" && Input.GetMouseButtonUp(0))
            {
                Transform held = holderScript.getCurrentHeld();
                TMP_Text text = hit.transform.GetChild(0).GetComponent<TMP_Text>();
                TMP_Text newtext = held.GetChild(0).GetComponent<TMP_Text>();
                text.text = newtext.text;
            }
            if (hit.transform.tag == "lockButton" && Input.GetMouseButtonUp(0))
            {
                buttonPress button = hit.transform.gameObject.GetComponent<buttonPress>();
                button.addValue();
            }
            if(hit.transform.tag=="cabDoor"&& Input.GetMouseButtonUp(0))
            {
                cabdoor cdoor = hit.transform.gameObject.GetComponent<cabdoor>();
                cdoor.openCabinet();
            }
           
            if (hit.transform.tag == "dispenserButton" && Input.GetMouseButtonUp(0))
            {
                //GameObject disp = GameObject.Find("Dispenser");
                //dispenseBlock dispenser = disp.GetComponent<dispenseBlock>();
                dispenser.spawnBlock(hit.transform.name);
            }
            if (hit.transform.name == "Shoot Button" && Input.GetMouseButtonUp(0))
            {
                //GameObject disp = GameObject.Find("Dispenser");
                //dispenseBlock dispenser = disp.GetComponent<dispenseBlock>();
                shooter.shoot();
            }
            if (hit.transform.tag == "keySlot1" && Input.GetMouseButtonUp(0))
            {
                KeySlots keyslot = hit.transform.gameObject.GetComponent<KeySlots>();
                Transform key = holderScript.getCurrentHeld();
                keyslot.insertKey(key, hit.transform);
            }
            if(hit.transform.name=="Dispenser Key Slot" && Input.GetMouseButtonUp(0))
            {
                dispenserKeySlot slot = hit.transform.GetComponent<dispenserKeySlot>();
                Transform key = holderScript.getCurrentHeld();
                slot.checkKey(key);
            }
            if (hit.transform.name.Contains("mirror"))
            {
               dragging=true;
               draggedobject=hit.transform;
               delta=Input.mousePosition;
            }
            if (!hit.transform.name.Contains("mirror"))
            {
               dragging=false;
               //draggedobject=hit.transform;
               //delta=Input.mousePosition;
            }
            if(hit.transform.name=="Rotate Button" && Input.GetMouseButtonUp(0))
            {
                ListRotator rotator = hit.transform.GetComponent<ListRotator>();
                rotator.startRotating();
            }
            if(hit.transform.name=="Shoot Button" && Input.GetMouseButtonDown(0))
            {
                ListShooter lshoot = hit.transform.GetComponent<ListShooter>();
                lshoot.ListShoot();
            }
            if (hit.transform.tag == "rotateWheel"&&Input.GetMouseButtonDown(0))
            {
                rotator.rotateSomeWheel(hit.transform.name);
            }
            if(hit.transform.name=="Link" && Input.GetMouseButtonDown(0))
            {
                link link = hit.transform.GetComponent<link>();
                link.EditLink();
            }if(hit.transform.name=="Door Button"&&Input.GetMouseButtonDown(0))
            {
                diableBlocker door = hit.transform.GetComponent<diableBlocker>();
                door.StopIt();
            }
            if(hit.transform.name=="Door Button"&&Input.GetMouseButtonDown(0))
            {
                level1Door1 door = hit.transform.GetComponent<level1Door1>();
                door.openDoor();
            }
            
            if (hit.transform.name == "Generator" && Input.GetMouseButtonDown(0))
            {
                Transform item = holderScript.getCurrentHeld();
                
                if(holderScript.getCurrentHeld().name.Contains("Power Rod"))
                {
                    generatorSlots gSlot = hit.transform.GetComponent<generatorSlots>();
                    if (gSlot.childrenCount < 4)
                    {
                        item.SetParent(hit.transform);
                    //Transform item = holderScript.getCurrentHeld();
                    gSlot.putIn(item);
                    }
                    
                }
            }
            if(hit.transform.name=="Laser Reset"&&Input.GetMouseButtonDown(0))
            {
                mirrorReset reset = hit.transform.GetComponent<mirrorReset>();
                reset.resetButton();
            }
            if(hit.transform.name=="Claim Button" && Input.GetMouseButtonDown(0))
            {
                claimButton claimButton = hit.transform.GetComponent<claimButton>();
                claimButton.claimItem();
            }
            if(hit.transform.name=="Battery Key Slot" && Input.GetMouseButtonDown(0))
            {
                Transform item = holderScript.getCurrentHeld();
                if (item.name == "key")
                {
                    item.SetParent(hit.transform);
                }
            }
            if(hit.transform.name.Contains("Line Button")&& Input.GetMouseButtonDown(0))
            {
                StackLines sLines = hit.transform.GetComponent<StackLines>();
                sLines.pullush();
            }
            if(hit.transform.name=="Key Slot"&& Input.GetMouseButtonDown(0))
            {
                Transform item = holderScript.getCurrentHeld();
                if (item.name.Contains("key"))
                {
                    statueKeys pedestals = hit.transform.GetComponent<statueKeys>();
                    pedestals.unlockPedestal(item.gameObject);
                }
            }
            if(hit.transform.name=="Table Stash"&& Input.GetMouseButtonDown(0))
            {
                TableStash stash = hit.transform.GetComponent<TableStash>();
                stash.moveLayer();
            }
            if(hit.transform.name=="cabinet door 2"&& Input.GetMouseButtonDown(0))
            {
                cabDoor2 stash =  hit.transform.GetComponent<cabDoor2>();
                //TableStash stash = hit.transform.GetComponent<TableStash>();
                stash.moveLayer();
            }
            if(hit.transform.name=="cabinet door 1"&& Input.GetMouseButtonDown(0))
            {
                cabDoor1 stash =  hit.transform.GetComponent<cabDoor1>();
                //TableStash stash = hit.transform.GetComponent<TableStash>();
                stash.moveLayer();
            }
            if(hit.transform.tag.Contains("Block")&& Input.GetMouseButtonDown(0))
            {
                Transform item = holderScript.getCurrentHeld();
                if (item.name == "Bool Parser")
                {
                    hit.transform.tag="boolBlock";
                    Renderer renderer = hit.transform.GetComponent<Renderer>();
                   renderer.material.color = Color.yellow;
                }
            }
            if(hit.transform.name=="Charger"&& Input.GetMouseButtonDown(0))
            {
                Transform item = holderScript.getCurrentHeld();
                if (item.name == "key")
                {
                    chargerScript charger = hit.transform.GetComponent<chargerScript>();
                    charger.ChargeKey(item);
                }
            }
            if(hit.transform.name=="Room Button" && Input.GetMouseButtonDown(0))
            {
                roomButton button = hit.transform.GetComponent<roomButton>();
                button.OpenDoor();
            }
            if(hit.transform.name=="Key Card Scanner" && Input.GetMouseButtonDown(0))
            {
                Transform item = holderScript.getCurrentHeld();
                if(item.name=="Laser Room Key")
                {
                    doorScanner doorSc = hit.transform.GetComponent<doorScanner>();
                    doorSc.open = true;
                
                }
                
            }
            if(hit.transform.name=="Key Card Scanner 2" && Input.GetMouseButtonDown(0))
            {
                Transform item = holderScript.getCurrentHeld();
                if(item.name=="Charging Room Key")
                {
                    doorScanner doorSc = hit.transform.GetComponent<doorScanner>();
                    doorSc.open = true;
                
                }
                
            }
            if(hit.transform.name=="Off Button" && Input.GetMouseButtonDown(0))
            {
                diableBlocker dis = hit.transform.GetComponent<diableBlocker>();
                dis.StopIt();
            }
            if(hit.transform.tag=="indexColor"&& Input.GetMouseButtonDown(0))
            {
                platformButton button = hit.transform.GetComponent<platformButton>();
                button.UpdatePlatform();
            }
            if(hit.transform.tag=="indexAccess"&& Input.GetMouseButtonDown(0))
            {
                indexAccess indexer = hit.transform.GetComponent<indexAccess>();
                indexer.updateIndex();
            }
            if(hit.transform.name.Contains("Queue Button") && Input.GetMouseButtonDown(0))
            {
                queueSpawner spawner = hit.transform.GetComponent<queueSpawner>();
                spawner.GetBasket();
            }
            if(hit.transform.tag.Contains("queueCart")&& Input.GetMouseButtonDown(0))
            {
                if (hit.transform.name.Contains("cart"))
                {
                cartBlockerScript cart = hit.transform.GetComponent<cartBlockerScript>();
                cart.tryMove();
                }
                if (hit.transform.name.Contains("MainCar"))
                {
                    trainScript train = hit.transform.GetComponent<trainScript>();
                    train.moveTrain();
                }
            }
            if (hit.transform.tag.Contains("t1") && Input.GetMouseButtonDown(0))
            {
                t1BNode nodeScript = hit.transform.GetComponent<t1BNode>();
                nodeScript.movePointer();
            }
            if (hit.transform.tag.Contains("t2") && Input.GetMouseButtonDown(0))
            {
                t2BNode nodeScript = hit.transform.GetComponent<t2BNode>();
                nodeScript.movePointer();
    
            }
            if (hit.transform.tag.Contains("t3") && Input.GetMouseButtonDown(0))
            {
                t3BNode nodeScript = hit.transform.GetComponent<t3BNode>();
                nodeScript.movePointer();
               
            }
            if (hit.transform.tag.Contains("t4") && Input.GetMouseButtonDown(0))
            {
                t4BNode nodeScript = hit.transform.GetComponent<t4BNode>();
                nodeScript.movePointer();
               
            }
            if (hit.transform.tag.Contains("t5") && Input.GetMouseButtonDown(0))
            {
                t5BNode nodeScript = hit.transform.GetComponent<t5BNode>();
                nodeScript.movePointer();
               
            }
            /*
            if(hit.transform.tag=="queueCart2"&& Input.GetMouseButtonDown(0))
            {
                cartBlockerScript cart = hit.transform.GetComponent<cartBlockerScript>();
                cart.moveCartSide();
            }
            if(hit.transform.tag=="queueCart3"&& Input.GetMouseButtonDown(0))
            {
                cartBlockerScript cart = hit.transform.GetComponent<cartBlockerScript>();
                cart.moveCartSide2();
            }
            */
            if(hit.transform.name.Contains("Vector")&& Input.GetMouseButtonDown(1))
            {
                cover cover1 = hit.transform.GetComponentInChildren<cover>();
                cover1.coverMove();
                
            }
            if(hit.transform.tag.Contains("queueBridgeButton")&& Input.GetMouseButtonDown(0))
            {
                bridgeSpawner bButton = hit.transform.GetComponentInChildren<bridgeSpawner>();
                bButton.spawnBridgeFragment();
                
            }
            if(hit.transform.name=="Queue Reset Button" && Input.GetMouseButtonDown(0))
            {
                queueReset reset = hit.transform.GetComponent<queueReset>();
                reset.resetQueue();
            }
            if(hit.transform.name=="Blockers Reset" && Input.GetMouseButtonDown(0))
            {
                resetCars reset = hit.transform.GetComponent<resetCars>();
                reset.resetBlockers();
            }
            if (hit.transform.tag == "hiddenItem" && Input.GetMouseButtonDown(0))
            {
                if (hit.transform.name == "Cat")
                {
                    tutorial2.findHiddenCat();
                    Destroy(hit.transform.gameObject);
                }
            }
            /*
            if(hit.transform.tag=="wordTreeButton"&& Input.GetMouseButtonDown(0))
            {
                WordTreeButton treeButton = hit.transform.GetComponent<WordTreeButton>();
                treeButton.moveCursor();
            }
            */
            if(hit.transform.tag=="cube"&& (hit.transform.name.Contains("Cursor")||hit.transform.name=="Door Switch") && Input.GetMouseButtonDown(0))
            {
                cursorButton bibutton = hit.transform.GetComponent<cursorButton>();
                bibutton.buttonPress();
            }
            if(hit.transform.tag=="binaryGear" && Input.GetMouseButtonDown(0))
            {
                hit.transform.SetParent(holder.transform,false);
                hit.transform.gameObject.SetActive(false);
            }
            if(hit.transform.tag=="postOrderTree"&& Input.GetMouseButtonDown(0))
            {
                Transform held = holderScript.getCurrentHeld();
                if (held.tag == "binaryGear")
                {
                    held.SetParent(hit.transform,false);
                }
            }
            if(hit.transform.name=="Sort Machine" && Input.GetMouseButtonDown(0))
            {
                sortStarter ss = hit.transform.GetComponent<sortStarter>();
                ss.initiateSort();
            }
            if(hit.transform.name=="Mysterious Button" && Input.GetMouseButtonDown(0))
            {
                shelfButton ss = hit.transform.GetComponent<shelfButton>();
                ss.moveShelf();
            }
            if (hit.transform.name == "Lock" && Input.GetMouseButtonDown(0))
            {
                Transform held = holderScript.getCurrentHeld();
                libraryLock libLock= hit.transform.GetComponent<libraryLock>();
                if (held.name == "key" && hit.transform.childCount==0)
                {
                    held.SetParent(hit.transform);
                    libLock.unlocked=true;
                    held.tag="Untagged";
                    libLock.fixKey(held);
                }
            }
            if(hit.transform.name=="Box Cover" && Input.GetMouseButtonDown(0))
            {
                libPowerCover cov = hit.transform.GetComponent<libPowerCover>();
                cov.closeOpen();
            }
            if(hit.transform.name=="Guide Button" && Input.GetMouseButtonDown(0))
            {
                memoryActivator mem = hit.transform.GetComponent<memoryActivator>();
                mem.jumpStart();
            }
            if(hit.transform.name=="Stone Block" && Input.GetMouseButtonDown(0))
            {
                Animator anim = hit.transform.GetComponent<Animator>();
                anim.SetBool("open",true);
                
            }
            if(hit.transform.name=="Stone Slot" && Input.GetMouseButtonDown(0))
            {
                Transform held = holderScript.getCurrentHeld();
                if(held.name=="Purple Gem")
                {
                    held.SetParent(hit.transform);
                    held.localPosition = new Vector3(0f,0f,-.4f);
                    held.localRotation = Quaternion.Euler(0f, 0f, 0f);
                    held.tag="Untagged";
                }
            }
            if(hit.transform.name=="Battery Slot"&& Input.GetMouseButtonDown(0))
            {
                libBattery slot = hit.transform.GetComponent<libBattery>();
                Transform held = holderScript.getCurrentHeld();
                if (held.name == "Battery")
                {
                    held.SetParent(hit.transform);
                    held.localPosition = new Vector3(0f,0f,0f);
                    held.localRotation = Quaternion.Euler(0f, 0f, 0f);
                    held.tag="Untagged";
                    slot.PowerOn();
                }
            }
            if(hit.transform.tag=="sliders"&& Input.GetMouseButtonDown(0))
            {
                t5.openSlidingPuzzle();
                t5.setTarget(hit.transform);
            }
            if(hit.transform.name.Contains("Gear Slot") && Input.GetMouseButtonDown(0))
            {
                Transform held = holderScript.getCurrentHeld();
                if (held.name.Contains("Gear"))
                {
                    held.SetParent(hit.transform);
                    held.localPosition = new Vector3(0f,0f,0f);
                }
            }
            if(hit.transform.tag=="postOrderDisp" && Input.GetMouseButtonDown(0))
            {
                t4.openPuzzleTab();
                t4.setTarget(hit.transform);
            }
            if(hit.transform.tag=="preorderDisp" && Input.GetMouseButtonDown(0))
            {
                t4.openPuzzleTab2();
                t4.setTarget(hit.transform);
            }
            if (hit.transform.tag == "treeC1"&& Input.GetMouseButtonDown(0))
            {
                t4.opens1();
                t4.setTarget(hit.transform);

            }
            if (hit.transform.tag == "treeC2"&& Input.GetMouseButtonDown(0))
            {
                t4.opens2();
                t4.setTarget(hit.transform);
                
            }
            if(hit.transform.name=="key hook" && Input.GetMouseButtonDown(0))
            {
                Transform held = holderScript.getCurrentHeld();
                if (held.name.Contains("key chain")&&cd<=0f)
                {
                    Vector3 worldScale = held.lossyScale;

                held.SetParent(hit.transform, false);

// Snap to the hook
                held.localPosition = new Vector3(0f,-.08f,0f);
                held.localRotation = Quaternion.identity;

                // Restore its world size
                held.localScale = new Vector3(
                    worldScale.x / hit.transform.lossyScale.x,
                    worldScale.y / hit.transform.lossyScale.y,
                    worldScale.z / hit.transform.lossyScale.z
                );
                cd=1f;
                }
                Transform hookparent = hit.transform.parent;
                Transform mainParent = hookparent.parent;
                chainCheck cCheck = mainParent.GetComponent<chainCheck>();
                cCheck.checkHangingChains();
            }
       }

       
    }
/*
    void checkLadder()
    {
        RaycastHit hit;
        if(Physics.SphereCast(transform.position,5f,transform.position,out hit, 10))
        {
            
        }
    }
*/
    void climb()
    {
        velocity.y=0;
        if (Input.GetKey(KeyCode.W))
        {
            velocity.y = 2f;
            controller.Move(velocity*Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.S))
        {
            velocity.y = -2f;
            controller.Move(velocity*Time.deltaTime);
        }
        
    }
    void RotateDrag()
    {
        float rotationSpeed = .5f;
        float vertical = 0f;
float horizontal = 0f;

if (Input.GetKey(KeyCode.I)) vertical += 1f;
if (Input.GetKey(KeyCode.K)) vertical -= 1f;
if (Input.GetKey(KeyCode.J)) horizontal -= 1f;
if (Input.GetKey(KeyCode.L)) horizontal += 1f;

float rotationY = vertical * rotationSpeed;
float rotationZ = horizontal * rotationSpeed;
        draggedobject.Rotate(Vector3.up,rotationZ,Space.World);
        draggedobject.Rotate(Vector3.right,rotationY,Space.World);
        //RigidbodyConstraints.FreezePositionX
        
    }
    void grabObject(Transform obj){
        grabbedobject = obj;
        //grabbedobject.GetComponent<Collider>().enabled=false;
        
        grabbedrb = grabbedobject.GetComponent<Rigidbody>();
        grabbedrb.useGravity=false;
        //grabbedrb.freezeRotation = true;
        grabbedrb.linearDamping=10f;
        grabFXSource.PlayOneShot(grabFXClip);
        grabbing=true;
        /*
        if(grabbedobject.tag == "slidingBlock")
        {
            grabbedrb.constraints = RigidbodyConstraints.FreezePositionX;
            grabbedrb.freezeRotation = true;
        }
        */
        
        if (grabbedobject.name.Contains("Chair"))
        {
            grabbedrb.constraints = RigidbodyConstraints.FreezePositionY;
            grabbedrb.freezeRotation = true;
        }
    }
    void releaseObject(){
        /*
        if (grabbedobject.tag != "slidingBlock")
        {
            grabbedrb.useGravity = true;
        }
        if(grabbedobject.tag == "slidingBlock")
        {
            grabbedrb.linearVelocity=Vector3.zero;
            //grabbedrb.constraints = RigidbodyConstraints.FreezeAll;
            grabbedrb.freezeRotation = true;
        }
        */
        if (grabbedobject.name.Contains("Chair"))
        {
            grabbedrb.constraints = RigidbodyConstraints.FreezeAll;
        }
        grabbedrb.useGravity = true;
            grabbedrb.linearDamping = 0f;
            //grabbedobject.GetComponent<Collider>().enabled=true;
            //grabbedrb.freezeRotation = false;
            grabbedobject = null;
            grabbedrb = null;
            dropFxSource.PlayOneShot(dropFXClip);
            grabbing=false;
    }

   void moveObject(){


        if (!restrictrb)
        {
            Vector3 targetPosition = mainCam.transform.position +
                             mainCam.transform.forward * grabDistance;
                              Vector3 direction = targetPosition - grabbedrb.position;
grabbedrb.linearVelocity = direction * 20f;
        }
        if (restrictrb)
        {
            
        }
    //grabbedrb.MovePosition(targetPosition);
   }
   void rotateHeldObject()
    {
        if (Input.GetKey(KeyCode.Z))
        {
            //grabbedobject.transform.Rotate(Vector3.forward*-50f*Time.deltaTime);
            Quaternion deltaRotation =
    Quaternion.Euler(Vector3.forward * -50f * Time.deltaTime);

grabbedrb.MoveRotation(grabbedrb.rotation * deltaRotation);


        }
        if (Input.GetKey(KeyCode.C))
        {
            //grabbedobject.transform.Rotate(Vector3.forward*50f*Time.deltaTime);
            Quaternion deltaRotation =
    Quaternion.Euler(Vector3.forward * 50f * Time.deltaTime);

grabbedrb.MoveRotation(grabbedrb.rotation * deltaRotation);

        }
        if (Input.GetKey(KeyCode.Q))
        {
            grabbedobject.transform.Rotate(Vector3.right*-50f*Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.E))
        {
            grabbedobject.transform.Rotate(Vector3.right*50f*Time.deltaTime);
        }
    }
   void adjustCamera()
    {
        //float sc = Input.GetAxis("Mouse ScrollWheel");
        if(Input.GetKey(KeyCode.Period))
        {
            mainCam.transform.position += mainCam.transform.forward*10*Time.deltaTime;
        }
        if(Input.GetKey(KeyCode.Comma))
        {
            mainCam.transform.position -= mainCam.transform.forward*10*Time.deltaTime;
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.name == "Portal")
        {
            speed=0f;
            manager.levelFinish();
        }
        if (other.tag == "enemy")
        {
            controller.enabled=false;
            transform.position = Spawner.transform.position;
            controller.enabled=true;
        }
        if (other.tag == "trap")
        {
            dead=true;
        }
    }
    void playDeathAnim()
    {
        Transform headT = head.transform.GetChild(2);
        manager.paused=true;
        //bodyprefab
        foreach(Transform head in headT)
        {
            HeadDissolve hd = head.GetComponent<HeadDissolve>();
            hd.enabled=true;
        }
        foreach(Transform skin in bodyPrefab.transform)
        {
            DissolveController dc = skin.GetComponent<DissolveController>();
            if (dc != null)
            {
                dc.enabled = true;
            }
        }
    }
}
