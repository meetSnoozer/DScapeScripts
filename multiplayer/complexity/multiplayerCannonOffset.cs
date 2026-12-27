using UnityEngine;

public class multiplayerCannonOffset : MonoBehaviour
{
    public multiplayerCannon cannon;
    void OnTriggerEnter(Collider other){
        if(other.transform.tag=="cube"){
        switch(transform.name){
            case "1":
                cannon.SetOffset(85);
                break;
            case "2":
                cannon.SetOffset(6);
                break;
            case "3":
                cannon.SetOffset(10);
                break;
            case "4":
                cannon.SetOffset(4);
                break;
            case "5":
                cannon.SetOffset(50);
                break;
            case "6":
                cannon.SetOffset(15);
                break;
                
        }
        }
        
    }
    void OnTriggerExit(Collider other){
        if(other.transform.tag=="cube"){
            cannon.SetOffset(0);
        }
    }

}
