using UnityEngine;

public class multiplayerCompActivateBridge : MonoBehaviour
{
    public Transform bridgeHandle;
    void OnTriggerEnter(Collider other){
        if(other.transform.name.Contains(transform.name)){
            spawnBridge(transform.name);
            Destroy(this.gameObject);
        }
    }
    void spawnBridge(string name){
        switch(name){
            case "Blue":
                bridgeHandle.GetChild(0).gameObject.SetActive(true);
                break;
            case "Red":
                bridgeHandle.GetChild(2).gameObject.SetActive(true);
                break;
            case "Pink":
                bridgeHandle.GetChild(1).gameObject.SetActive(true);
                break;
            case "Green":
                bridgeHandle.GetChild(3).gameObject.SetActive(true);
                break;
            case "Yellow":
                bridgeHandle.GetChild(4).gameObject.SetActive(true);
                break;
            case "White":
                bridgeHandle.GetChild(5).gameObject.SetActive(true);
                break;
            default:
                break;
        }
    }
}
