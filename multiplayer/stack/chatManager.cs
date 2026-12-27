using UnityEngine;
using UnityEngine.UI;
using TMPro; // Remove or change to UnityEngine.UI if using standard UI Text
using Photon.Pun;

public class ChatManager : MonoBehaviourPun
{
    public TMP_InputField inputField;
    public Transform chatContentPanel; // The Content object inside your ScrollView
    public GameObject textMessagePrefab; // A prefab containing a TextMeshProUGUI component
    string alterName;
    public GameObject chatBoardUI;
    public ScrollRect chatScrollRect;
    void Start()
    {
        string uname = PlayerPrefs.GetString("username", "Player");
        //alterName = "Player " + Random.Range(1000, 9999);
        alterName = uname;
    }
    // Call this method when the user clicks the Send button or presses Enter
    public void OnSendButtonClicked()
    {
        if (string.IsNullOrWhiteSpace(inputField.text)) return;

        string senderName = PhotonNetwork.NickName;
        if (string.IsNullOrEmpty(senderName))
        {
            senderName = alterName;
        }

        string message = inputField.text;

        // Send the message to all players in the room via RPC
        photonView.RPC("ReceiveMessage", RpcTarget.AllBuffered, senderName, message);

        // Clear the input field and refocus
        inputField.text = "";
        inputField.ActivateInputField();
    }

    [PunRPC]
void ReceiveMessage(string sender, string message, PhotonMessageInfo info)
{
    if (chatBoardUI != null && !chatBoardUI.activeSelf)
    {
        // Activate the panel
        chatBoardUI.SetActive(true);
        
        // Prevent Unity's EventSystem from forcing focus/selection onto the input field
        if (UnityEngine.EventSystems.EventSystem.current != null)
        {
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
        }
    }

    // Instantiate a new text element in the chat panel
    GameObject newTextObj = Instantiate(textMessagePrefab, chatContentPanel);
    TextMeshProUGUI chatText = newTextObj.GetComponent<TextMeshProUGUI>();

    chatText.text = $"<b>{sender}:</b> {message}";
    ScrollToBottom();
}
private void ScrollToBottom()
    {
        if (chatScrollRect != null)
        {
            // Force Unity to immediately calculate the new layout size
            Canvas.ForceUpdateCanvases();
            
            // 0 = bottom, 1 = top
            chatScrollRect.verticalNormalizedPosition = 0f;
            
            // Optional: If it doesn't snap immediately due to layout groups, 
            // you can also set it again on the next frame:
            // StartCoroutine(DelayedScrollToBottom());
        }
    }
}