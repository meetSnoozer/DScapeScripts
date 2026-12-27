using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
public class RoomItem : MonoBehaviour
{
    public Text roomNameText,levelName,diffText;
    public Text playerCountText;

    private string roomName,roompassword;
    private int roomStageIndex; // Store the stage index for this room
    private int roomDif;
    List<string> nameList = new List<string>
    {
        "List Stage","Stack Stage","Queue Stage","Tree Stage","Complexity Stage"
    };
    List<string> difList = new List<string>
    {
        "Easy","Normal","Hard","Impossible"
    };
    public void SetRoom(string name, int currentPlayers, int maxPlayers, int stageIndex,int stageDif,string password)
    {
        roomName = name;
        roomStageIndex = stageIndex;
        roomDif = stageDif;
        levelName.text = nameList[stageIndex];
        roomNameText.text = name;
        playerCountText.text = currentPlayers + " / " + maxPlayers;
        diffText.text = difList[stageDif];
        roompassword = password;
    }

    public void OnClickJoin()
    {
        // Sync the guest's selection with the room's chosen stage before joining
        photonServerSc.Instance.JoinRoomWithStage(roomName, roomStageIndex, roomDif,roompassword);
    }
}