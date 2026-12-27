using UnityEngine;

public class multiplayerCompRoomPower : MonoBehaviour
{
    public GameObject waveHandle;
    public Transform connectors;
    bool powered=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter(Collider other){
        if(other.transform.name=="Power Sphere"&&!powered){
            powerOn();
            powered=true;
        }
    }
    void powerOn(){
        waveHandle.SetActive(true);
        foreach(Transform child in connectors){
            child.GetChild(0).gameObject.SetActive(false);
            child.GetChild(1).gameObject.SetActive(true);
        }
    }
}
