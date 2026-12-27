using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using System.Collections.Generic;
using System.Collections;
using Photon.Realtime;
using UnityEngine.SceneManagement;
using System;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using Firebase.Extensions;
public class multiPlayerHandle : MonoBehaviourPunCallbacks
{
    private FirebaseAuth auth;
    private FirebaseFirestore db;
    public static multiPlayerHandle Instance;
    public multiplayerManager mng;
    public GameObject playerFab, StageObjectives, progress, pointer, desc, gameTimer,invCanvas,initBlocker;
    public Transform spawnPoint, spawnGuest;
    public Text hostName, guestName, hostStatus, GuestStatus, GuestButtonTxt, HostButtonTxt, gNameInitialDisplay, hNameInitialDisplay;
    public GameObject hostButton, guestButton, kickButton, startButton,initDisplay,bigDisplay;
    private bool present = false,showDisp=false;
    private string mode, playerType;
    public GameObject cutScene;
    bool _alreadyTriggeredDialogue = false, gameReady = false,dbReady=false;
    private const string PlayersCollection = "DataScapePlayerBase";
    GameObject[] heads;

    // Usernames we've already started a Firestore lookup for, so the frequent
    // Photon events don't trigger the same query over and over.
    readonly HashSet<string> lookedUp = new HashSet<string>();

    int p1 = 0;
    int p2 = 0;
    string uname,currentTeams,email,tEmail;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private IEnumerator InitializeFirebase()
    {
        var dependencyTask = FirebaseApp.CheckAndFixDependenciesAsync();
        yield return new WaitUntil(() => dependencyTask.IsCompleted);

        if (dependencyTask.Result == DependencyStatus.Available)
        {
            auth = FirebaseAuth.DefaultInstance;
            db = FirebaseFirestore.DefaultInstance;

            Debug.Log("Firebase Initialized");
            dbReady = true;
            //StartCoroutine(ExecuteSequence());
            UpdateAllPlayerDisplayNames();
        }
        else
        {
            Debug.LogError("Could not resolve Firebase dependencies: " + dependencyTask.Result);
        }
    }

    /*
    string LoadUserData(string userId)
    {
        Query playersQuery = db.Collection(PlayersCollection);

        playersQuery.GetSnapshotAsync().ContinueWith(task => {
        if (task.IsCompletedSuccessfully)
        {
            QuerySnapshot snapshot = task.Result;

            foreach (DocumentSnapshot document in snapshot.Documents)
            {
                // Each 'document' represents a player in the collection
                string docId = document.Id; // This is the userId
                
                // Read fields from the document
                if (document.TryGetValue("username", out string username))
                {
                    Debug.Log($"Found player ID: {docId}, Username: {username}");
                    onResult?.Invoke(docId);
                    return;
                }
            }
        }
        else
        {
            Debug.LogError("Failed to retrieve collection: " + task.Exception);
        }
        onResult?.Invoke("");
    });
    */

        /*
        DocumentReference docRef = db.Collection(PlayersCollection).Document(userId);
        docRef.GetSnapshotAsync().ContinueWith(task => {
            if (task.IsCompleted)
            {
                DocumentSnapshot snapshot = task.Result;
                if (snapshot.Exists)
                {
                    string email = snapshot.GetValue<string>("email");
                    string username = snapshot.GetValue<string>("username");
                    
                    Debug.Log("Loaded email from Firestore: " + email);

                    // If you need to share the username with other players via PUN:
                    ShareDataViaPUN(username);
                }
            }
        });
         }
        */
        
   

    void Start()
    {
        currentTeams = PlayerPrefs.GetString("teammates", "");
        uname = PlayerPrefs.GetString("username", "Player");
        email = PlayerPrefs.GetString("email", "");
        PhotonNetwork.SendRate = 20;
        PhotonNetwork.SerializationRate = 10;
        mode = PlayerPrefs.GetString("mode");
        playerType = PlayerPrefs.GetString("type");
        StartCoroutine(InitializeFirebase()); 
        // Set local player's custom property so everyone can read it
        ExitGames.Client.Photon.Hashtable props = new ExitGames.Client.Photon.Hashtable() { { "PlayerName", uname },{"Email",email} };
        PhotonNetwork.LocalPlayer.SetCustomProperties(props);

        if (mode == "multiplayer" && PhotonNetwork.InRoom && !present)
        {
            if (playerType == "host")
            {
                PhotonNetwork.Instantiate(playerFab.name, spawnPoint.position, Quaternion.identity);
                hostButton.SetActive(true);
                kickButton.SetActive(true);
                startButton.SetActive(true);
            }
            else
            {
                PhotonNetwork.Instantiate(playerFab.name, spawnGuest.position, Quaternion.identity);
                guestButton.SetActive(true);
            }
            present = true;
        }

        // Refresh UI immediately in case players are already there
        
    }
    void Update()
{
    // Check if this script instance belongs to the local player
    
        // Toggle or set active when Tab is pressed
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (initDisplay != null)
            {
                //showDisp=!showDisp;
                bool isActive = initDisplay.activeSelf;
                initDisplay.SetActive(!isActive); // Toggles it on/off
                bigDisplay.SetActive(isActive);
                Cursor.visible = isActive;
                mng.viewTab = !mng.viewTab;
            }
        }
    
}
    public override void OnJoinedRoom()
    {
        Debug.Log("Joined room successfully.");
        UpdateAllPlayerDisplayNames();
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        Debug.Log("Another player entered the room.");
        UpdateAllPlayerDisplayNames();
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        dbReady = false;
        Debug.Log("Player left the room: " + otherPlayer.NickName);

        // otherPlayer.IsMasterClient is unreliable here on some clients once Photon has
        // already started reassigning master client, so check against PhotonNetwork's
        // CURRENT master client instead. If the departing player is no longer in the
        // player list AND nobody else currently holds "host" status we previously
        // displayed, the safest bet is: if there are now 0 non-master players left,
        // the departing player was the guest. That's the common/expected case here.
        bool stillHaveGuest = false;
        foreach (var player in PhotonNetwork.PlayerList)
        {
            if (!player.IsMasterClient) stillHaveGuest = true;
        }

        if (!stillHaveGuest)
        {
            // Guest slot is now empty — clear its UI instead of leaving the stale name.
            if (guestName != null) guestName.text = "Waiting for player...";
            if (gNameInitialDisplay != null) gNameInitialDisplay.text = "";
            if (GuestStatus != null) GuestStatus.text = "(Not Ready)";
            if (GuestButtonTxt != null) GuestButtonTxt.text = "Ready";
            p2 = 0;
        }
        else
        {
            // The host left and PhotonNetwork promoted the guest to master client.
            // Clear the host slot; the newly-promoted master client will repopulate
            // it on the next UpdateAllPlayerDisplayNames() pass below.
            if (hostName != null) hostName.text = "Waiting for player...";
            if (hNameInitialDisplay != null) hNameInitialDisplay.text = "";
            if (hostStatus != null) hostStatus.text = "(Not Ready)";
            if (HostButtonTxt != null) HostButtonTxt.text = "Ready";
            p1 = 0;
        }

        // Re-run the normal pass so whoever's still here is displayed correctly.
        UpdateAllPlayerDisplayNames();
    }

    public override void OnPlayerPropertiesUpdate(Player targetPlayer, ExitGames.Client.Photon.Hashtable changedProps)
    {
        // Triggered when any player updates their custom properties (like their username)
        UpdateAllPlayerDisplayNames();
    }

    // Loops through players in the room to find who is MasterClient (Host) vs Guest and updates UI
    void UpdateAllPlayerDisplayNames()
    {
        foreach (var player in PhotonNetwork.PlayerList)
        {
            bool hasName = player.CustomProperties.ContainsKey("PlayerName");
            bool hasEmail = player.CustomProperties.ContainsKey("Email");
            string pName = hasName ? player.CustomProperties["PlayerName"].ToString() : "";
            string eName = hasEmail ? player.CustomProperties["Email"].ToString() : "";
            Debug.Log(pName);
            Debug.Log(eName);
            if (string.IsNullOrEmpty(pName)) pName = "Player";

            // Assuming MasterClient is the Host
            if (player.IsMasterClient)
            {
                if (hostName != null) hostName.text = pName;
                if (hNameInitialDisplay != null && pName.Length > 0)
                    //hNameInitialDisplay.text = pName.Substring(0, 1).ToUpper();
                    hNameInitialDisplay.text = pName;
            }
            else
            {
                // Non-master client is considered the guest
                if (guestName != null) guestName.text = pName;
                if (gNameInitialDisplay != null && pName.Length > 0)
                    //gNameInitialDisplay.text = pName.Substring(0, 1).ToUpper();
                    gNameInitialDisplay.text = pName;
            }
            //LoadUserData(pName);
            // Only record teammate info once we actually have BOTH their real name and
            // email synced over the network — recording too early (e.g. in Start()/
            // OnJoinedRoom() before properties arrive) would lock in a blank email
            // permanently, since the dedupe check below only looks at the name.
            // lookedUp.Add returns false if we've already started a lookup for this
            // username, so each teammate is only queried once.
            if (pName != uname && hasName && hasEmail)
            {
                SaveOrUpdateTeammate(pName,eName);
            }
            if (pName != uname && hasName && hasEmail && dbReady && lookedUp.Add(pName))
            {
                StartCoroutine(CacheAllPlayersRoutine(pName));
            }
            
        }
    }

    // Finds the Firestore document whose "username" matches the given name and
    // saves the document ID (the player's email) as that teammate's email.
    IEnumerator CacheAllPlayersRoutine(string user)
    {
        // Ask Firestore for just the matching player instead of downloading every player
        var task = db.Collection(PlayersCollection)
                     .WhereEqualTo("username", user)
                     .Limit(1)
                     .GetSnapshotAsync();
        yield return new WaitUntil(() => task.IsCompleted);

        if (task.IsFaulted || task.IsCanceled)
        {
            Debug.LogError("Failed to look up player: " + task.Exception);
            lookedUp.Remove(user); // allow a retry on the next update
            yield break;
        }

        foreach (DocumentSnapshot document in task.Result.Documents)
        {
            tEmail = document.Id;                     // the document ID is the player's email
            SaveOrUpdateTeammate(user, document.Id);  // only runs if something matched
            yield break;
        }

        Debug.LogWarning("No player document found for username: " + user);
    }

    // Parses the '*'-delimited PlayerPrefs lists and either appends a new teammate
    // entry or, if the name is already recorded but its email is blank/missing,
    // backfills the email in place instead of silently skipping it.
    void SaveOrUpdateTeammate(string pName, string eName)
    {
        List<string> names = SplitStored(PlayerPrefs.GetString("teammates", ""));
        List<string> emails = SplitStored(PlayerPrefs.GetString("teamEmails", ""));
        List<string> times = SplitStored(PlayerPrefs.GetString("teamTimes", ""));
        List<string> stages = SplitStored(PlayerPrefs.GetString("teamStages", ""));

        // Keep the parallel lists the same length even if a previous save was
        // malformed/truncated, so index lookups below stay valid.
        while (emails.Count < names.Count) emails.Add("");
        while (times.Count < names.Count) times.Add("");
        while (stages.Count < names.Count) stages.Add("");

        int index = names.IndexOf(pName);
        bool changed = false;

        if (index == -1)
        {
            names.Add(pName);
            emails.Add(eName);
            times.Add(DateTime.Now.ToString());
            stages.Add(SceneManager.GetActiveScene().name);
            changed = true;
            Debug.Log("New teammate saved: " + pName);
        }
        else if (string.IsNullOrEmpty(emails[index]) && !string.IsNullOrEmpty(eName))
        {
            // Name was already recorded (likely from a race-condition save before
            // the Email property had synced) but the email slot is still empty —
            // backfill it now that we actually have it.
            emails[index] = eName;
            changed = true;
            Debug.Log("Backfilled email for teammate: " + pName);
        }

        if (changed)
        {
            PlayerPrefs.SetString("teammates", JoinStored(names));
            PlayerPrefs.SetString("teamEmails", JoinStored(emails));
            PlayerPrefs.SetString("teamTimes", JoinStored(times));
            PlayerPrefs.SetString("teamStages", JoinStored(stages));
            PlayerPrefs.Save();
        }
    }

    static List<string> SplitStored(string stored)
    {
        // Entries are stored as "a*b*c*" (trailing delimiter), so split and drop
        // the empty tail entry that produces.
        List<string> list = new List<string>(stored.Split('*'));
        if (list.Count > 0 && list[list.Count - 1] == "") list.RemoveAt(list.Count - 1);
        return list;
    }

    static string JoinStored(List<string> list)
    {
        if (list.Count == 0) return "";
        return string.Join("*", list) + "*";
    }

    public void readyOrCancelp1()
    {
        if (p1 == 0) p1 = 1;
        else p1 = 0;
        photonView.RPC("RPC_UpdateHostState", RpcTarget.AllBuffered, p1);
    }

    public void readyOrCancelp2()
    {
        if (p2 == 0) p2 = 1;
        else p2 = 0;
        photonView.RPC("RPC_UpdateGuestState", RpcTarget.AllBuffered, p2);
    }

    public void StartGame()
    {
        if (PhotonNetwork.CurrentRoom != null)
        {
            int sm = p1 + p2;
            if (sm >= 2)
            {
                Debug.Log("Conditions met. Starting cutscene for all players.");
                photonView.RPC("RPC_StartCutsceneSequence", RpcTarget.AllBuffered);
                Application.targetFrameRate = 60;
                foreach(Transform child in initDisplay.transform){
                    child.gameObject.SetActive(false);
                }
            }
            
        }

    }

    [PunRPC]
    void RPC_UpdateHostState(int newP1State)
    {
        p1 = newP1State;
        updateHostInfo();
    }

    [PunRPC]
    void RPC_UpdateGuestState(int newP2State)
    {
        p2 = newP2State;
        updateGuestInfo();
    }

    void updateHostInfo()
    {
        if (p1 == 1)
        {
            hostStatus.text = "(Ready)";
            HostButtonTxt.text = "Cancel";
        }
        else
        {
            hostStatus.text = "(Not Ready)";
            HostButtonTxt.text = "Ready";
        }
        Debug.Log("update works");
    }

    void updateGuestInfo()
    {
        if (p2 == 1)
        {
            GuestStatus.text = "(Ready)";
            GuestButtonTxt.text = "Cancel";
        }
        else
        {
            GuestStatus.text = "(Not Ready)";
            GuestButtonTxt.text = "Ready";
        }
        Debug.Log("update works");
    }

    [PunRPC]
    void RPC_StartCutsceneSequence()
    {
        StartCoroutine(CutsceneStarter());
        initBlocker.SetActive(false);
    }

    IEnumerator CutsceneStarter()
    {
        pointer.SetActive(false);
        desc.SetActive(false);
        initDisplay.SetActive(false);
        bigDisplay.SetActive(false);
        invCanvas.SetActive(false);
        yield return new WaitForSeconds(2f);
        StartCoroutine(CutsceneRoutine());
    }

    IEnumerator CutsceneRoutine()
    {
        cutScene.SetActive(true);
        yield return new WaitForSeconds(31f);
        StageObjectives.SetActive(true);
        mng.timerStart();
        gameTimer.SetActive(true);
        progress.SetActive(true);
        pointer.SetActive(true);
        desc.SetActive(true);
        cutScene.SetActive(false);
        initDisplay.SetActive(true);
        bigDisplay.SetActive(false);
        invCanvas.SetActive(true);
        mng.viewTab = false;
        string activeSceneName = SceneManager.GetActiveScene().name;
        if (activeSceneName == "multi")
        {
            if (playerType == "host") mng.showMechanic(1);
            else mng.showMechanic(3);
        }
        else
        {
            mng.showMechanic(0);
        }
    }


//Kick Player
public void KickGuestPlayer()
{
    // Ensure only the MasterClient (Host) can execute this
    if (!PhotonNetwork.IsMasterClient) return;

    // Loop through players to find the guest
    foreach (var player in PhotonNetwork.PlayerList)
    {
        if (!player.IsMasterClient)
        {
            Debug.Log("Kicking player: " + player.NickName);
            
            // Tell that specific player to leave the room
            photonView.RPC("RPC_KickAndLeave", player);
            break;
        }
    }
}

[PunRPC]
void RPC_KickAndLeave()
{
    // This code runs on the client that got kicked
    PhotonNetwork.LeaveRoom();
    
}

}