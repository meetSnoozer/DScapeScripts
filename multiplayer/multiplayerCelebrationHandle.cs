using UnityEngine;
using Photon.Pun;

public class multiplayerCelebrationHandle : MonoBehaviourPun
{
    int skinIndex = 1;
    public GameObject head;
    public Transform rootObj;
    public Transform celebHandle;
    int currentCeleb=0;
    // Drag your parent's PhotonView into this slot in the Unity Inspector
    public PhotonView parentPhotonView;
    string lvDone = "";
    void Start(){
        //PlayerPrefs.SetString("finishedLevels","m1m4");
        lvDone = PlayerPrefs.GetString("finishedLevels","");
        //lvDone = "m1m3";
        
        Debug.Log(lvDone);
    }
    void Update()
    {
        // Check if this script belongs to YOUR local player
        if (parentPhotonView == null || !parentPhotonView.IsMine) return;

        if(Input.GetKeyDown(KeyCode.Alpha1)&&lvDone.Contains("m1")){
            if(currentCeleb == 1){
                disableCelebs();
                parentPhotonView.RPC("RPC_ReturnMesh", RpcTarget.All);
                currentCeleb = 0;
            }
            else
            {
                parentPhotonView.RPC("RPC_PlayCelebration", RpcTarget.All, 0);
                currentCeleb = 1;
            }
            
        }
        if(Input.GetKeyDown(KeyCode.Alpha2)&&lvDone.Contains("m2")){
            //parentPhotonView.RPC("RPC_PlayCelebration", RpcTarget.All, 1);
            if(currentCeleb == 2){
                disableCelebs();
                parentPhotonView.RPC("RPC_ReturnMesh", RpcTarget.All);
                currentCeleb = 0;
            }
            else
            {
                parentPhotonView.RPC("RPC_PlayCelebration", RpcTarget.All, 1);
                currentCeleb = 2;
            }
        }
        if(Input.GetKeyDown(KeyCode.Alpha3)&&lvDone.Contains("m3")){
            //parentPhotonView.RPC("RPC_PlayCelebration", RpcTarget.All, 2);
            if(currentCeleb == 3){
                disableCelebs();
                parentPhotonView.RPC("RPC_ReturnMesh", RpcTarget.All);
                currentCeleb = 0;
            }
            else
            {
                parentPhotonView.RPC("RPC_PlayCelebration", RpcTarget.All, 2);
                currentCeleb = 3;
            }
        }
        if(Input.GetKeyDown(KeyCode.Alpha4)&&lvDone.Contains("m4")){
            //parentPhotonView.RPC("RPC_PlayCelebration", RpcTarget.All, 3);
            if(currentCeleb == 4){
                disableCelebs();
                parentPhotonView.RPC("RPC_ReturnMesh", RpcTarget.All);
                currentCeleb = 0;
            }
            else
            {
                parentPhotonView.RPC("RPC_PlayCelebration", RpcTarget.All, 3);
                currentCeleb = 4;
            }
        }
        if(Input.GetKeyDown(KeyCode.Alpha5)&&lvDone.Contains("m5")){
            //parentPhotonView.RPC("RPC_PlayCelebration", RpcTarget.All, 4);
            if(currentCeleb == 5){
                disableCelebs();
                parentPhotonView.RPC("RPC_ReturnMesh", RpcTarget.All);
                currentCeleb = 0;
            }
            else
            {
                parentPhotonView.RPC("RPC_PlayCelebration", RpcTarget.All, 4);
                currentCeleb = 5;
            }
        }
        /*
        if(Input.GetKeyDown(KeyCode.Escape)){
            parentPhotonView.RPC("RPC_ReturnMesh", RpcTarget.All);
            if(currentCeleb == 1){
                disableCelebs();
                currentCeleb = 0;
            }
            else
            {
                parentPhotonView.RPC("RPC_PlayCelebration", RpcTarget.All, 1);
                currentCeleb = 1;
            }
        }
        */
        
    }

    [PunRPC]
    void RPC_PlayCelebration(int celebIndex)
    {
        resetAnim();
        disableSkinMesh();
        GameObject celebFab = celebHandle.GetChild(skinIndex - 1).gameObject;
        celebFab.SetActive(true);
        celebFab.transform.GetChild(celebIndex).gameObject.SetActive(true);
    }

    [PunRPC]
    void RPC_ReturnMesh()
    {
        returnMesh();
    }

    public void setCurrentSkin(int ind){
        skinIndex = ind;
    }
    
    void resetAnim(){
        Transform animParent = celebHandle.GetChild(skinIndex-1);
        foreach (Transform item in animParent)
        {
            item.gameObject.SetActive(false);
        }
    }
    
    void disableSkinMesh(){
        head.SetActive(false);
        rootObj.GetChild(skinIndex).gameObject.SetActive(false);
    }
    
    public void disableCelebs(){
        foreach(Transform child in celebHandle){
            foreach(Transform item in child){
                item.gameObject.SetActive(false);
            }
        }
    }
    
    void returnMesh(){
        disableCelebs();
        head.SetActive(true);
        rootObj.GetChild(skinIndex).gameObject.SetActive(true);
    }
}