using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
public class playerMovement : MonoBehaviour
{
    public Level1Manager manager;
    public holdItem holderScript;
    public dispenseBlock dispenser;
    public rotateWheel rotator;
    public shooterScript shooter;
    Camera mainCam;
    CharacterController controller;
    Vector3 velocity,delta;
    private Rigidbody grabbedrb; 
    private Transform grabbedobject,draggedobject;
    public GameObject head,holder,feet;
    float x,z,gravity = -9.81f * 2,jumpHeight=5f,grabDistance=0f;
    float speed = 10f,xRotation=0f,yRotation=0f,mouseSpeed=500f;
    bool grounded = true;
    bool climbing = false,canClimbe = false,dragging=false;
    public Text desc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //rb=GetComponent<Rigidbody>();
        controller = GetComponent<CharacterController>();
        mainCam = Camera.main;
    }
    void FixedUpdate(){

       
    }
    // Update is called once per frame
    void Update()
    {
        
        if (!climbing)
        {
            movement();
        }
        if (climbing)
        {
            climb();
        }
        checkGround();
        if (Input.GetKeyDown(KeyCode.Space))
        {
            JumpHandle();
        }

       rotateView();
        if (dragging)
        {
            RotateDrag();
        }
        if (dragging&&Input.GetMouseButtonUp(0))
        {
            dragging=false;
        }
        target();
         if(Input.GetMouseButtonUp(0)){
            releaseObject();
        }
        if(grabbedrb!=null){
            moveObject();
        }
        controller.Move(velocity*Time.deltaTime);
        adjustCamera();
    }
    void checkGround()
    {
        
        RaycastHit hit;
        if(Physics.Raycast(feet.transform.position,-feet.transform.up,out hit, 0.4f))
        {
            grounded = true;
        }
        else
        {
            grounded = false;
        }
    }
    void movement(){
        velocity.y+=gravity*Time.deltaTime;
        
        z = Input.GetAxisRaw("Vertical");
        x = Input.GetAxisRaw("Horizontal");
        Vector3 camForward = mainCam.transform.forward;
        camForward.y = 0f;
        camForward.Normalize();
        Vector3 camRight = mainCam.transform.right;
        camRight.y = 0f;
        camRight.Normalize();
        Vector3 moveDirection = (camForward * z + camRight * x).normalized;
        moveDirection *= speed*Time.deltaTime;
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
        xRotation += mouseY;
        xRotation = Mathf.Clamp(xRotation,-90f,90f);
        yRotation += mouseX;
        head.transform.localRotation = Quaternion.Euler(xRotation,0f,0f);
        transform.localRotation= Quaternion.Euler(0f,yRotation,0f);

    }
    void JumpHandle(){
        if (grounded)
        {
            velocity.y=Mathf.Sqrt(jumpHeight*-2f*gravity);   
        }
    }
    void target(){
        //Debug.DrawLine(mainCam.transform.position, mainCam.transform.position + mainCam.transform.forward * 100f, Color.red);   
        RaycastHit hit;
        Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);
        LayerMask mask = LayerMask.GetMask("interactable");
       if(Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, 25.0f)){
            if (hit.transform.name.Contains("level1Clue"))
            {
                desc.text = "?";
            }
            else
            {
            desc.text=hit.transform.name;                
            }

            if(hit.rigidbody != null && Input.GetMouseButtonDown(0)){
                if (hit.transform.tag == "powerConnector")
                {
                    GameObject cloneConnector = Instantiate(hit.transform.gameObject,hit.transform.position,Quaternion.identity);
                }
                grabObject(hit.transform);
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
            if(hit.transform.tag=="collectibleItem"&&Input.GetMouseButtonUp(0)){
                hit.transform.SetParent(holder.transform);
            }
            if(hit.transform.tag=="lvlClue"&&Input.GetMouseButtonUp(0)){
                int page = hit.transform.name[hit.transform.name.Length-1]-'0';
                Debug.Log(page);
                manager.unlockPage(page-1);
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
            if(hit.transform.tag=="ladder"&& Input.GetMouseButtonUp(0))
            {
                climbing=!climbing;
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
            if (hit.transform.name == "mirror" && Input.GetMouseButtonDown(0))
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
    void grabObject(Transform obj){
        grabbedobject = obj;
        //grabbedobject.GetComponent<Collider>().enabled=false;
        grabbedrb = grabbedobject.GetComponent<Rigidbody>();
        grabbedrb.useGravity=false;
        grabbedrb.freezeRotation = true;
        grabbedrb.linearDamping=10f;
       
    }
    void releaseObject(){
            grabbedrb.useGravity = true;
            grabbedrb.linearDamping = 0f;
            //grabbedobject.GetComponent<Collider>().enabled=true;
            grabbedrb.freezeRotation = false;
            grabbedobject = null;
            grabbedrb = null;
    }

   void moveObject(){
        
        grabbedobject.position=mainCam.transform.position+mainCam.transform.forward*grabDistance;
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
}
