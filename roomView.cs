using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using System.Collections.Generic;
using System.Collections;
using TMPro;

public class roomView : MonoBehaviour
{/*

    [Header("UI")] public Transform roomListParent;
    public GameObject roomListItem;
    List<RoomInfo> cachedList = new List<RoomInfo>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    IEnumerator Start()
    {
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
            PhotonNetwork.Disconnect();
        }
        yield return new WaitUntil(()=>!PhotonNetwork.IsConnected);
        PhotonNetwork.ConnectUsingSettings();
    }
    public override void OnConnectedToMaster()
    {
        Debug.Log("Connected to Master");
        base.OnConnectedToMaster();
        PhotonNetwork.JoinLobby();
        
    }
     public override void OnRoomListUpdate(List<RoomInfo> rooms)
    {
        if (cachedList.Count <= 0)
        {
            cachedList = rooms;
        }
        else
        {
            foreach (RoomInfo room in rooms)
            {
                for(int i = 0; i < cachedList.Count; i++)
            {
                    if (cachedList[i].Name == room.Name)
                    {
                        List<RoomInfo> newList = cachedList;
                        if (room.RemovedFromList)
                        {
                            newList.Remove(newList[i]);
                        }
                        else
                        {
                            newList[i]=room;
                        }
                        cachedList = newList;
                    }
            }

            }
        }
        

        UpdateRoomUI();
    }
/*

void UpdateRoomUI()
    {
        foreach (Transform child in roomListParent)
            Destroy(child.gameObject);

        foreach (RoomInfo room in cachedList)
        {
            GameObject item = Instantiate(roomItemPrefab, roomListParent);

            RoomItem roomScript = item.GetComponent<RoomItem>();
            roomScript.SetRoom(room.Name, room.PlayerCount, room.MaxPlayers);
        }
    }
*/
    /*
void UpdateRoomUI()
    {
        foreach(Transform roomItem in roomListParent)
        {
            Destroy(roomItem.gameObject);
        }
        foreach(var room in cachedList)
        {
            GameObject item = Instantiate(roomListItem,roomListParent);
        }
    }



*/

}
