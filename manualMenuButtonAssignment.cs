using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

public class ManualMenuButtonAssignment : MonoBehaviour
{
    public Button multiButton;
    public Button createRoomButton, showRooms, showCreation, multiExit, roomViewExit, roomCreationExit;
    public Button roomSelectionNext, roomSelectionBack, difForward, difBackward;
    public Button showHidePass,SetPass,tryPass,showHideTry;
    public GameObject roomList;
    public GameObject multiOptions,roompassobj,passChecker,wrongPassword;
    public GameObject roomCreation;
    
    public TMP_InputField myInputField,passwordField,checkPassField;
    public Transform roomListParent;
    public Text levelLabel;
    public Text difLabel;

    void Start()
    {
        if (photonServerSc.Instance != null)
        {
            // Pass UI references to Singleton
            photonServerSc.Instance.roomList = roomList;
            photonServerSc.Instance.multiOptions = multiOptions;
            photonServerSc.Instance.roomCreation = roomCreation;
            photonServerSc.Instance.myInputField = myInputField;
            photonServerSc.Instance.roomListParent = roomListParent;
            photonServerSc.Instance.stageTxt = levelLabel;
            photonServerSc.Instance.difTxt = difLabel;
            photonServerSc.Instance.roomPassObj = roompassobj;
            photonServerSc.Instance.roomPassChecker = passChecker;
            photonServerSc.Instance.wrongPassword = wrongPassword;
            photonServerSc.Instance.roomPassword = passwordField;
            photonServerSc.Instance.passCheck = checkPassField;
            
            
            // Re-bind listeners cleanly
            AssignButton(multiButton, () => {
                photonServerSc.Instance.showOptions();
                photonServerSc.Instance.UpdateRoomUI();
            });

            AssignButton(createRoomButton, photonServerSc.Instance.CreateRoom);
            AssignButton(showRooms, photonServerSc.Instance.showRooms);
            AssignButton(showCreation, photonServerSc.Instance.showRoomCreationScreen);
            AssignButton(multiExit, photonServerSc.Instance.hideMultiplayerOptions);
            AssignButton(roomCreationExit, photonServerSc.Instance.hideRoomCreation);
            AssignButton(roomViewExit, photonServerSc.Instance.hideRooms);
            AssignButton(roomSelectionNext, photonServerSc.Instance.selectNextStage);
            AssignButton(roomSelectionBack, photonServerSc.Instance.selectLastStage);
            AssignButton(difForward, photonServerSc.Instance.selectNextDif);
            AssignButton(showHidePass, photonServerSc.Instance.showHidePass);
            AssignButton(difBackward, photonServerSc.Instance.selectLastDif);
            AssignButton(SetPass, photonServerSc.Instance.createRoomPassword);
            AssignButton(tryPass, photonServerSc.Instance.checkRoomPass);
            AssignButton(showHideTry, photonServerSc.Instance.showHidePass);
            
            Debug.Log("UI re-assigned successfully without duplicates.");
        }
        else
        {
            Debug.LogError("PhotonServerSc Instance not found!");
        }
    }

    // Helper method to safely clear runtime listeners and re-add single action
    private void AssignButton(Button btn, UnityAction action)
    {
        if (btn == null) return;
        
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(action);
    }
}