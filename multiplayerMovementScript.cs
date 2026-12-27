using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using Photon.Pun;
using UnityEngine.SceneManagement;
public class multiplayerMovementScript : MonoBehaviourPun
{
    public GameObject Spawner,hand,headPrefab,bodyPrefab;
    public Animator anim;
    GameObject currentSkin;
    public bool isSafe = false;
    public multiplayerManager manager;
    //public level1Tutorial tutorial;
    public Transform respawnSpot;
    public dispenseBlock dispenser;
    public rotateWheel rotator;
    public shooterScript shooter;
    public float xrot=0f,yrot=0f;
    Camera mainCam;
    public CharacterController controller;
    public float gravityMultiplier = 1f;
    Vector3 velocity,delta;
    Vector3 gMovement;
    public Rigidbody grabbedrb; 
    public Transform grabbedobject,draggedobject;
    public GameObject head,feet;
    float x,z,gravity = -9.81f * 2,jumpHeight=5f,grabDistance=0f;
    float speed = 10f,xRotation=0f,yRotation=0f,mouseSpeed=500f;
    public bool grounded = true,grabbing=false,jumping=false,landing=false;
    public bool canClimbe = false,dragging=false,running=false,dead=false,deathPlay=false,typing=false;
    public bool moveable = false, rotateFree= true, freshCut=false;
    public Transform arm1,mod1;
    public Text desc;
    Renderer moveableObj;
    Renderer collectibleObj;
    string mode;
    PhotonView pv;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
{
    pv = GetComponent<PhotonView>();

    // 1. Find the camera attached specifically to THIS player prefab instance
    mainCam = GetComponentInChildren<Camera>(true);
    string sName = SceneManager.GetActiveScene().name;
        if (sName == "multiplayerQueue")
        {
            speed=20f;
        }
        
    if (mainCam == null)
    {
        Debug.LogError($"[Multiplayer] No child Camera found on {gameObject.name}! Do not use Camera.main as fallback.");
    }

    // 2. RPC call for scale
    pv.RPC("SetModelScale", RpcTarget.All);

    // 3. Setup scene references
   
    mode = PlayerPrefs.GetString("mode");
    GameObject mng = GameObject.Find("GameStateManager");
    if (mng != null)
    {
        manager = mng.GetComponent<multiplayerManager>();
        //tutorial = mng.GetComponent<level1Tutorial>();
    }

    controller = GetComponent<CharacterController>();
    anim = GetComponent<Animator>();
    moveableObj = null;
    collectibleObj = null;
    Spawner = GameObject.Find("Spawner");

    

    // 4. REMOTE PLAYER CLEANUP: Disable local controls & camera for clones
    if (!pv.IsMine)
    {
        if (mainCam != null)
        {
            mainCam.gameObject.SetActive(false); // Turn off clone's camera
            
            // Also disable AudioListener if present on the child camera
            AudioListener listener = mainCam.GetComponent<AudioListener>();
            if (listener != null) listener.enabled = false;
        }

        if (controller != null) controller.enabled = false;
        this.enabled = false; // Disable this movement script on remote clones
        return;
    }
     GameObject pointers = GameObject.Find("pointers");
if (pointers != null)
    {
        Debug.Log("pointer is on");
        Transform handTr = pointers.transform.Find("hand");
        if (handTr != null) hand = handTr.gameObject;
        Debug.Log("hand is on");
        GameObject pText = GameObject.Find("pointerText");
        if (pText != null) desc = pText.GetComponent<Text>();
        Debug.Log("descriptor is on");
    }
    // 5. LOCAL PLAYER SETUP: Ensure local camera is active
    if (mainCam != null)
    {
        mainCam.gameObject.SetActive(true);
    }
}
    void FixedUpdate(){
if(grabbedrb!=null&&pv.IsMine){
            moveObject();
        }
       if (transform.parent != null)
        {
            Vector3 targetPosition = transform.parent.position;

            // Keep this GameObject's current Y position independent (ignore parent's Y changes)
            targetPosition.y = transform.position.y; 

            // Apply the new position
            transform.position = targetPosition;
            
        }
        
    }
    [PunRPC]
void SetModelScale()
{
    arm1.localScale = new Vector3(10, 10, 10);
    mod1.localScale = new Vector3(10, 10, 10);
}
    // Update is called once per frame
    void Update()
    {

        if (pv.IsMine)
        {
            if (Input.GetKeyDown(KeyCode.Return))
    {
        typing = !typing;   
    }
            anim.SetBool("grabbing",grabbing);
             if (moveable&&!typing)
        {
            movement();
        }
        checkGround();
        if (Input.GetKeyDown(KeyCode.Space)&&!typing)
        {
            JumpHandle();
        }
        target();
        
        if (!manager.paused&&rotateFree&&!typing&&!manager.viewTab)
        {
            rotateView();
        }
       
        if (dragging)
        {
            RotateDrag();
        }
        if (dragging&&Input.GetMouseButtonUp(0))
        {
            dragging=false;
        }
        
         if(Input.GetMouseButtonUp(0)){
            releaseObject();
        }
        if (grabbedrb != null && (Input.GetKey(KeyCode.Z) || Input.GetKey(KeyCode.C)||Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.E)))
        {
            rotateHeldObject();
        }
        
        velocity.y+=gravity*Time.deltaTime*gravityMultiplier;
        if (grounded && velocity.y < -2f)
        {
            velocity.y=-2f*gravityMultiplier;
        }
        controller.Move(velocity*Time.deltaTime);
        

// Update position directly using transform
transform.position += gMovement;
        adjustCamera();
/*
        if (moveableObj != null)
        {
            
        }
        */
        if (anim != null)
        {
            anim.SetBool("running",running);
        }
        /*
        if (dead && !deathPlay)
        {
            playDeathAnim();
            deathPlay=true;
        }
        */
        }
        
       
            //currentSkin = GameObject.FindWithTag("Respawn");
        //anim = currentSkin.GetComponent<Animator>();
        
       
        
    }
    void checkGround()
    {
        
        RaycastHit hit;
        if(Physics.Raycast(feet.transform.position,-feet.transform.up,out hit, 0.4f))
        {
            grounded = true;
            landing = true;
            jumping = false;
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
            landing=false;
            grounded = false;
            anim.SetBool("land",false);
            //transform.SetParent(null);
        }
    }
    void movement(){
        
        
        z = Input.GetAxisRaw("Vertical");
        x = Input.GetAxisRaw("Horizontal");
        if (z != 0f || x != 0f)
        {
            running=true;
        }
        else
        {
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
        //float rotationSpeed = 10f;
        //Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
        //headPrefab.transform.rotation = Quaternion.Slerp(headPrefab.transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        //bodyPrefab.transform.rotation = Quaternion.Slerp(bodyPrefab.transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        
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
        if (grounded)
        {
            velocity.y=Mathf.Sqrt(jumpHeight*-2f*gravity);
            jumping = true;
            anim.SetBool("jumping",true);
            controller.enabled=true;   
        }
    }
    void target(){
        //Debug.DrawLine(mainCam.transform.position, mainCam.transform.position + mainCam.transform.forward * 100f, Color.red);   
        if(desc == null)
        {
            GameObject pointers = GameObject.Find("pointers");
            if (pointers != null)
                {
                    Debug.Log("pointer is on");
                    Transform handTr = pointers.transform.Find("hand");
                    if (handTr != null) hand = handTr.gameObject;
                    Debug.Log("hand is on");
                    GameObject pText = GameObject.Find("pointerText");
                    if (pText != null) desc = pText.GetComponent<Text>();
                    Debug.Log("descriptor is on");
                }
        }
        RaycastHit hit;
        Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
        LayerMask ignore = LayerMask.GetMask("skip");
       if(Physics.Raycast(mainCam.transform.position, mainCam.transform.forward, out hit, 150.0f,~ignore)){
        
            moveableObj = hit.transform.GetComponent<Renderer>();
            desc.text=hit.transform.name;
            if (hit.transform.tag == "multiplayerIndexEditor" && Input.GetMouseButtonDown(0))
            {
                colorIndexScript indexSc = hit.transform.GetComponent<colorIndexScript>();
                indexSc.indexEdit();
            }
            if (hit.transform.tag == "multiplayerL1Button" && Input.GetMouseButtonDown(0))
            {
                l1Button1 indexSc = hit.transform.GetComponent<l1Button1>();
                indexSc.opend1();
            }
            if (hit.transform.tag == "multiplayerMutualButton" && Input.GetMouseButtonDown(0))
            {
                mutualButtonSc btn = hit.transform.GetComponent<mutualButtonSc>();
                btn.buttonPress();
            }
            if (hit.transform.name.Contains("Vector"))
            {
                desc.text+="\n(Left Click to cover/uncover)";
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
                
                grabObject(hit.transform,hit.rigidbody);
                grabDistance=hit.distance;
            }
            if (hit.transform.tag == "door"&&Input.GetMouseButtonUp(0))
            {
                l1door1 door = hit.transform.gameObject.GetComponent<l1door1>();
                door.move();
            }
            if (hit.transform.tag == "drawer" && Input.GetMouseButtonUp(0))
            {
                drawer drawerLayer = hit.transform.gameObject.GetComponent<drawer>();
                drawerLayer.moveLayer();
            }
            if(hit.transform.tag.Contains("lvlClue")&&Input.GetMouseButtonUp(0)){
                //int page = hit.transform.name[hit.transform.name.Length-1]-'0';
                string tag= hit.transform.tag;
                switch (tag)
                {
                    case "lvlClue":
                        manager.unlockPage(0);
                        Destroy(hit.transform.gameObject);
                        break;
                    case "lvlClue1":
                        manager.unlockPage(1);
                        Destroy(hit.transform.gameObject);
                        break;
                    case "lvlClue2":
                        manager.unlockPage(2);
                        Destroy(hit.transform.gameObject);
                        break;
                    default:
                        break;
                }
                manager.unlockPage(0);
                Destroy(hit.transform.gameObject);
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
            
            if (hit.transform.name.Contains("mirror") && Input.GetMouseButtonDown(0))
            {
               dragging=true;
               draggedobject=hit.transform;
               delta=Input.mousePosition;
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
            }
            if(hit.transform.name=="Door Button"&&Input.GetMouseButtonDown(0))
            {
                level1Door1 door = hit.transform.GetComponent<level1Door1>();
                door.openDoor();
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
           
            if(hit.transform.name.Contains("Line Button")&& Input.GetMouseButtonDown(0))
            {
                StackLines sLines = hit.transform.GetComponent<StackLines>();
                sLines.pullush();
                Debug.Log("pullush");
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
            
            if(hit.transform.name=="Room Button" && Input.GetMouseButtonDown(0))
            {
                roomButton button = hit.transform.GetComponent<roomButton>();
                button.OpenDoor();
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
            if(hit.transform.tag=="queueCart"&& Input.GetMouseButtonDown(0))
            {
                if (hit.transform.name.Contains("Cart"))
                {
                cartBlockerScript cart = hit.transform.GetComponent<cartBlockerScript>();
                cart.moveCart();
                }
                if (hit.transform.name.Contains("MainCar"))
                {
                    trainScript train = hit.transform.GetComponent<trainScript>();
                    train.moveTrain();
                }
            }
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
            if(hit.transform.name.Contains("Vector")&& Input.GetMouseButtonDown(1))
            {
                cover cover1 = hit.transform.GetComponentInChildren<cover>();
                cover1.coverMove();
                
            }
            if(hit.transform.name=="Queue Reset Button" && Input.GetMouseButtonDown(0))
            {
                queueReset reset = hit.transform.GetComponent<queueReset>();
                reset.resetQueue();
            }
            if(hit.transform.name=="Dequeue Button" && Input.GetMouseButtonDown(0))
            {
                multiplayerDequeue dq = hit.transform.GetComponent<multiplayerDequeue>();
                dq.dequeue();
            }
            if(hit.transform.name=="Enqueue Button" && Input.GetMouseButtonDown(0))
            {
                multiplayerEnqueue eq = hit.transform.GetComponent<multiplayerEnqueue>();
                eq.enqueue();
            }
            if(hit.transform.name=="Transfer Button" && Input.GetMouseButtonDown(0))
            {
                transferTube tb = hit.transform.GetComponent<transferTube>();
                tb.moveTube();
            }
            if(hit.transform.tag=="multiplayerCompButton" && Input.GetMouseButtonDown(0))
            {
                multiplayerCompButton tb = hit.transform.GetComponent<multiplayerCompButton>();
                tb.complexityButtonFunc();
            }
            if(hit.transform.name=="Fire Cannon" && Input.GetMouseButtonDown(0)){
                multiplayerFireCannonButton btn = hit.transform.GetComponent<multiplayerFireCannonButton>();
                btn.fireCommand();
            }
            if(hit.transform.name=="Binary Search Node"&&Input.GetMouseButtonDown(0)){
                multiplayerTreeBSTNode sc = hit.transform.GetComponent<multiplayerTreeBSTNode>();
                sc.activateNode();
            }
            if(hit.transform.tag=="multiplayerTreeButton" && Input.GetMouseButtonDown(0))
            {
                Debug.Log("button pressed");
                multiplayerBSTIndex buttonSc = hit.transform.parent.GetComponent<multiplayerBSTIndex>();
                buttonSc.adjustNodeIndex(hit.transform.name);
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
        float rotationSpeed = .005f;
        Vector3 dist = Input.mousePosition-delta;
        float rotationY = -dist.y*rotationSpeed;
        float rotationZ = -dist.x*rotationSpeed;
        draggedobject.Rotate(Vector3.up,rotationZ,Space.World);
        draggedobject.Rotate(Vector3.right,rotationY,Space.World);
        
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

void grabObject(Transform obj, Rigidbody rb)
{
    Transform rootTransform = obj;
    string currentSceneName = SceneManager.GetActiveScene().name;
        if (currentSceneName == "multi")
        {
           while (rootTransform.parent != null && rootTransform.parent.name != "Boxes")
    {
        rootTransform = rootTransform.parent;
    } 
        }
        
    

    grabbing = true;
    grabbedobject = rootTransform;
    grabbedrb = rb;   // use the rigidbody Physics.Raycast already resolved

    if (grabbedrb == null)
    {
        Debug.LogWarning($"grabObject: no Rigidbody found on {obj.name}");
        grabbing = false;
        return;
    }

    PhotonView targetPV = grabbedobject.GetComponent<PhotonView>();
    if (targetPV != null)
    {
        targetPV.RequestOwnership();
        if (grabbedobject.TryGetComponent(out bridgeScript bScript))
            bScript.SetNetworkSync(true);
        if (grabbedobject.TryGetComponent(out multiplayerHanoiBlock hScript))
            hScript.SetNetworkSync(true);
    }

    grabbedrb.useGravity = false;
    grabbedrb.linearDamping = 2f;
    grabbedrb.angularDamping = 2f;
    grabbedrb.ResetCenterOfMass();
}
 /*
void playDeathAnim()
    {
        Transform headT = head.transform.GetChild(2);
        //manager.paused=true;
        //bodyprefab
        foreach(Transform head in headT)
        {
            multiHeadDisolve hd = head.GetComponent<multiHeadDisolve>();
            hd.TriggerDeathAndRevive(2f);
        }
       
        foreach(Transform skin in bodyPrefab.transform)
        {
            DissolveController dc = skin.GetComponent<DissolveController>();
            if (dc != null)
            {
                dc.enabled = true;
            }
        }
        
        //Invoke("movePlayer",2f);
    }
*/
void releaseObject()
{
    
    if (grabbedobject == null || grabbedrb == null) return;

    PhotonView targetPV = grabbedobject.GetComponent<PhotonView>();
    if (targetPV != null && targetPV.IsMine)
    {
        // PUT TO SLEEP: Stop syncing and turn physics kinematic
        // This saves your 95-block bandwidth limit
        if (grabbedobject.TryGetComponent(out bridgeScript bScript))
        {
            bScript.SetNetworkSync(false);
        }
        if(grabbedobject.TryGetComponent(out multiplayerHanoiBlock hScript))
            {
                hScript.SetNetworkSync(false);
            }
            if (!grabbedobject.name.Contains("Sphere"))
            {
                grabbedrb.useGravity = true;
            }
        
        grabbedrb.linearDamping = 0f;
        grabbedrb.linearVelocity = Vector3.zero;
        grabbedrb.angularVelocity = Vector3.zero;
    }
    grabbing=false;
    grabbedobject = null;
    grabbedrb = null;
}

void moveObject()
{
    if (grabbedobject == null || grabbedrb == null) return;

    // IF THE SPHERE WAS CAUGHT BY A QUEUE, RELEASE IT IMMEDIATELY
    if (grabbedobject.parent != null && grabbedobject.parent.GetComponent<queueTransport>() != null)
    {
        releaseObject();
        return;
    }

    PhotonView targetPV = grabbedobject.GetComponent<PhotonView>();
    
    if (targetPV != null && targetPV.IsMine) 
    {
        Vector3 targetPosition = mainCam.transform.position + mainCam.transform.forward * grabDistance;
        Vector3 direction = targetPosition - grabbedrb.position;
        
        float speedMultiplier = 40f; 
        grabbedrb.linearVelocity = direction * speedMultiplier;

        if (direction.magnitude > 5f) 
        {
            releaseObject();
        }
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
        if (pv != null && !pv.IsMine) return;
        if (other.name == "Portal")
        {
            speed=0f;
            manager.levelFinish();
            Debug.Log(manager.timer);
        }
        if (other.tag == "enemy")
        {
            controller.enabled=false;
            transform.position = Spawner.transform.position;
            controller.enabled=true;
            Debug.Log("hit");
        }
        /*
        if (other.tag == "trap"&&!dead)
        {
            dead=true;
            moveable=false;
            Invoke("respawnPlayer",3f);
        }
        */
        
    }
    void respawnPlayer()
    {
        
        controller.enabled=false;
        transform.position = respawnSpot.position;
        controller.enabled=true;
        moveable =true;
        dead = false;
        deathPlay = false;
    }
    public void returnPlayer()
    {
        controller.enabled=false;
        transform.position = respawnSpot.position;
        controller.enabled=true;
    }
    [PunRPC]
public void RPC_AttachToTrigger(int triggerViewID)
{
    PhotonView triggerView = PhotonView.Find(triggerViewID);
    if (triggerView != null)
    {
        // 1. Disable CharacterController on ALL clients to prevent position overrides
        if (controller != null) controller.enabled = false;

        // 2. Parent the transform world-position-stably on ALL clients
        transform.SetParent(triggerView.transform, true);

        // 3. Adjust custom parameters
        gravityMultiplier = 4f;
        controller.enabled = true;
    }
}
}