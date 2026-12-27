using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class photonServerSc : MonoBehaviourPunCallbacks
{
    public static photonServerSc Instance;
    public Text stageTxt;
    public Text difTxt;
    public GameObject roomPassObj,roomPassChecker,wrongPassword;
    public TMP_InputField myInputField,roomPassword,passCheck;

    int currentSelection = 0;
    int currentDif = 0;
    bool isPrivate = false,showPass=false;
    [Header("Room UI")]
    public Transform roomListParent;
    string currentPassword = "",currentStage="";
    List<string> nameList = new List<string>
    {
        "List Stage","Stack Stage","Queue Stage","Tree Stage","Complexity Stage"
    };
    List<string> difList = new List<string>
    {
        "Easy","Normal","Hard","Impossible"
    };
    List<string> stageNames = new List<string>()
    {
        "multi","multiplayerStack","multiplayerQueue","multiplayerTree","multiplayerComplexity"  
    };
    public GameObject roomItemPrefab, roomList, multiOptions, roomCreation;

    private List<RoomInfo> cachedList = new List<RoomInfo>();

    // Tracks whether we WANT to be in the lobby (so we know to rejoin it
    // whenever we end up back in Menu / back online).
    private bool wantsLobby = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        PhotonNetwork.AutomaticallySyncScene = true;
    }

    void Start()
    {
        if (!PhotonNetwork.IsConnected)
        {
            PhotonNetwork.ConnectUsingSettings();
        }
    }

    void Update()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "Menu" && multiOptions == null)
        {
            Transform canvasTrans = GameObject.Find("Canvas").transform;
            multiOptions = canvasTrans.Find("MultiPlayerOptions").gameObject;
        }
    }

    // -------------------- CONNECTION --------------------

    public override void OnConnectedToMaster()
    {
        Debug.Log("Connected to Master");

        // Only auto-join lobby on first connect, or if something
        // explicitly asked us to get back into the lobby.
        if (!PhotonNetwork.InLobby)
        {
            PhotonNetwork.JoinLobby();
        }
    }
    public void DebugPhotonState()
{
    Debug.Log("--- PHOTON STATE DIAGNOSTIC ---");
    Debug.Log("Is Connected: " + PhotonNetwork.IsConnected);
    Debug.Log("Is Connected & Ready: " + PhotonNetwork.IsConnectedAndReady);
    Debug.Log("Current Server: " + PhotonNetwork.Server); // Should be MasterServer in menu, GameServer in match
    Debug.Log("Client State: " + PhotonNetwork.NetworkClientState); // Watch for 'Leaving' or 'Authenticated'
    Debug.Log("In Room?: " + PhotonNetwork.InRoom);
    if (PhotonNetwork.InRoom)
    {
        Debug.Log(" -> Room Name: " + PhotonNetwork.CurrentRoom.Name);
        Debug.Log(" -> Player Count: " + PhotonNetwork.CurrentRoom.PlayerCount);
    }
    Debug.Log("In Lobby?: " + PhotonNetwork.InLobby);
    Debug.Log("--------------------------------");
}
    public override void OnJoinedLobby()
    {
        Debug.Log("Joined Lobby");
        wantsLobby = true;
        DebugPhotonState();
    }

    public override void OnCreatedRoom()
    {
        Debug.Log("Room CREATED successfully");
    }

    public override void OnCreateRoomFailed(short code, string message)
    {
        Debug.Log("Create room FAILED: " + message);
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.Log("Disconnected: " + cause);
        cachedList.Clear();
    }

    // -------------------- ROOM LIST --------------------

    public override void OnRoomListUpdate(List<RoomInfo> rooms)
    {
        Debug.Log("OnRoomListUpdate called with " + rooms.Count + " rooms.");

        foreach (RoomInfo room in rooms)
        {
            int index = cachedList.FindIndex(r => r.Name == room.Name);

            if (room.RemovedFromList)
            {
                if (index != -1)
                {
                    cachedList.RemoveAt(index);
                }
            }
            else
            {
                if (index != -1)
                {
                    cachedList[index] = room;
                }
                else
                {
                    cachedList.Add(room);
                }
            }
        }

        UpdateRoomUI();
    }

    public void UpdateRoomUI()
{
    if (roomListParent == null) return;

    foreach (Transform child in roomListParent)
    {
        Destroy(child.gameObject);
    }

    foreach (RoomInfo room in cachedList)
    {
        if (room.IsVisible && room.IsOpen)
        {
            GameObject item = Instantiate(roomItemPrefab, roomListParent);

            RoomItem roomScript = item.GetComponent<RoomItem>();
            if (roomScript != null)
            {
                int stageIdx = 0;
                int stageD = 0;
                string roompass = "";
                // Read the custom property sent by the host
                if (room.CustomProperties.ContainsKey("stageIndex"))
                {
                    stageIdx = (int)room.CustomProperties["stageIndex"];
                }
                if (room.CustomProperties.ContainsKey("stageDif"))
                {
                    stageD = (int)room.CustomProperties["stageDif"];
                }
                if (room.CustomProperties.ContainsKey("password"))
                {
                    roompass = room.CustomProperties["password"]?.ToString() ?? "";
                }
                
                roomScript.SetRoom(room.Name, room.PlayerCount, room.MaxPlayers, stageIdx,stageD,roompass);
            }
        }
    }
}
public void JoinRoomWithStage(string name, int stageIndex,int stageDif,string password)
{
    currentSelection = stageIndex; // Force the guest to match the host's map choice
    currentPassword = password;
    currentDif = stageDif;
    currentStage = name;
    Debug.Log(password);
    Debug.Log(currentPassword);

    if(string.IsNullOrEmpty(password)){
    PlayerPrefs.SetString("mode", "multiplayer");
    PlayerPrefs.SetString("type", "guest");
    PlayerPrefs.SetString("dif",difList[stageDif]);
    PhotonNetwork.JoinRoom(name);
    Debug.Log("Joining room: " + name + " with stage index: " + stageIndex);
    }
    else{
        enterRoomPassword();
    }
}
public void enterRoomPassword(){
    roomPassChecker.SetActive(true);
    }
public void showHidePass(){
    if (roomPassword == null) return;

        // Check current content type and toggle it
        if (roomPassword.contentType == TMP_InputField.ContentType.Password)
        {
            // Switch to Standard (Visible)
            roomPassword.contentType = TMP_InputField.ContentType.Standard;
            passCheck.contentType = TMP_InputField.ContentType.Standard;
            
            // Optional: Update button UI to show "Hide"
            // if (buttonLabel != null) buttonLabel.text = "Hide";
        }
        else
        {
            // Switch to Password (Masked)
            roomPassword.contentType = TMP_InputField.ContentType.Password;
            passCheck.contentType = TMP_InputField.ContentType.Password;
            
            // Optional: Update button UI to show "Show"
            // if (buttonLabel != null) buttonLabel.text = "Show";
        }

        // CRITICAL: Force TMP to re-evaluate and redraw the text field with the new content type
        roomPassword.ForceLabelUpdate();
        passCheck.ForceLabelUpdate();
}
public void checkRoomPass(){
    if(passCheck.text==currentPassword){
    PlayerPrefs.SetString("mode", "multiplayer");
    PlayerPrefs.SetString("type", "guest");
    PlayerPrefs.SetString("dif",difList[currentDif]);
    PhotonNetwork.JoinRoom(currentStage);
    Debug.Log("Joining room: " + currentStage + " with stage index: " + currentSelection);
    }
    else{
        wrongPassword.SetActive(true);
    }
    Debug.Log("You typed: "+passCheck.text);
    Debug.Log("Correct Password: "+currentPassword);
    
}
    // -------------------- CREATE ROOM --------------------

    public void CreateRoom()
{
    string roomName = myInputField.text;
    string roomPass = roomPassword.text;
    Debug.Log(roomName);

    PlayerPrefs.SetString("mode", "multiplayer");
    PlayerPrefs.SetString("type", "host");
    PlayerPrefs.SetString("dif",difList[currentDif]);
    RoomOptions options = new RoomOptions();
    options.MaxPlayers = 2;
    options.IsVisible = true;
    options.IsOpen = true;
    options.PublishUserId = true;

    // Save the current stage selection into Custom Room Properties
    options.CustomRoomProperties = new ExitGames.Client.Photon.Hashtable()
    {
        { "stageIndex", currentSelection },
        { "stageDif", currentDif },
        {"password", roomPass}
    };

    // Tell Photon to make this property visible in the lobby so RoomInfo can read it
    options.CustomRoomPropertiesForLobby = new string[] { "stageIndex","stageDif","password"};

    PhotonNetwork.CreateRoom(roomName, options);
}

    // -------------------- JOIN ROOM --------------------

    public void JoinRoom(string Name)
    {
        PlayerPrefs.SetString("mode", "multiplayer");
        PlayerPrefs.SetString("type", "guest");
        PhotonNetwork.JoinRoom(Name);
        Debug.Log("work");
    }

    public void tryJoin()
    {
        PlayerPrefs.SetString("mode", "multiplayer");
        PlayerPrefs.SetString("type", "guest");
        JoinRoom("test");
    }

    // -------------------- AFTER JOIN --------------------

    public override void OnJoinedRoom()
    {
        Debug.Log("Joined Room Successfully");
        wantsLobby = false; // we're in a room now, not the lobby
        PhotonNetwork.LoadLevel(stageNames[currentSelection]);
        DebugPhotonState();
    }

    // Call this from whatever "leave match / back to menu" button you have
    // inside the multiplayer scene, INSTEAD of loading Menu directly.
   // Replace your existing LeaveRoomAndReturnToMenu() with this:
public void LeaveRoomAndReturnToMenu()
{
    // ONLY try to leave if we are genuinely inside a room AND still talking to a GameServer.
    // This prevents the "Operation LeaveRoom not allowed on MasterServer" error if it gets called twice.
    if (PhotonNetwork.InRoom && PhotonNetwork.Server == ServerConnection.GameServer)
    {
        wantsLobby = true; 
        PhotonNetwork.LeaveRoom();
    }
    else
    {
        Debug.Log("Already left room or on MasterServer. Skipping redundant leave call.");
        SceneManager.LoadScene("Menu");
    }
}

    // Fires once LeaveRoom() finishes. This is the key missing piece:
    // without it, Photon stays "stuck" thinking you're in a room, and
    // CreateRoom/JoinRoom/OnRoomListUpdate won't work back on the menu.
    public override void OnLeftRoom()
    {
        Debug.Log("Left room");
        SceneManager.LoadScene("Menu");

        if (wantsLobby && PhotonNetwork.IsConnectedAndReady && !PhotonNetwork.InLobby)
        {
            PhotonNetwork.JoinLobby();
        }
    }
    public void closePasswordChecker(){
        roomPassChecker.SetActive(false);
        passCheck.text = "";
    }
    public void closePasswordNotif(){
        wrongPassword.SetActive(false);
    }
    public void disableNetSync()
    {
        if (PhotonNetwork.IsConnected)
        {
            PhotonNetwork.Disconnect(); // Triggers OnDisconnected
            Debug.Log("disconnecting....");
        }
    }

    public void showRooms()
    {
        multiOptions.SetActive(false);
        roomList.SetActive(true);
    }

    public void showOptions()
    {
        Debug.Log("show");
        multiOptions.SetActive(true);
    }

    // Call this when the player picks "Play Offline" from the menu.
    // Previously this only set a PlayerPrefs flag and left Photon connected
    // (or connected-but-not-in-lobby), which is why multiplayer broke
    // afterwards. Now we actually disconnect Photon for offline play,
    // and Start()/OnConnectedToMaster() will reconnect + rejoin the lobby
    // automatically the next time this object is active and offline mode
    // isn't requested again.
    public void disableSync()
    {
        PlayerPrefs.SetString("mode", "offline");
        wantsLobby = false;

        if (PhotonNetwork.IsConnected)
        {
            PhotonNetwork.Disconnect(); // Triggers OnDisconnected
        }
    }

    // Call this when returning to Menu from offline play, so Photon
    // reconnects and rejoins the lobby (room list works again).
    public void reconnectForMultiplayer()
    {
        wantsLobby = true;
        if (!PhotonNetwork.IsConnected)
        {
            PhotonNetwork.ConnectUsingSettings();
        }
        else if (!PhotonNetwork.InLobby)
        {
            PhotonNetwork.JoinLobby();
        }
    }

    public void hideMultiplayerOptions()
    {
        multiOptions.SetActive(false);
    }

    public void showRoomCreationScreen()
    {
        roomCreation.SetActive(true);
    }

    public void hideRoomCreation()
    {
        roomCreation.SetActive(false);
    }
    
    public void createRoomPassword(){
        isPrivate = !isPrivate;
        roomPassObj.SetActive(isPrivate);
    }
    public void hideRooms()
    {
        roomList.SetActive(false);
    }
    public void selectNextStage()
    {
        currentSelection = (currentSelection+1)%5;
        stageTxt.text = nameList[currentSelection];
    }
    public void selectLastStage()
    {
        Debug.Log("pressed");
        currentSelection = (currentSelection+4)%5;
        stageTxt.text = nameList[currentSelection];
    }
    public void selectNextDif()
    {
        currentDif = (currentDif+1)%4;
        difTxt.text = difList[currentDif];
    }
    public void selectLastDif()
    {
        Debug.Log("pressed");
        currentDif = (currentDif+3)%4;
        difTxt.text = difList[currentDif];
    }
}