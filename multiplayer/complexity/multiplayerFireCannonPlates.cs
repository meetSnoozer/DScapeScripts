using UnityEngine;

public class multiplayerFireCannonPlates : MonoBehaviour
{
    public multiplayerCannon cannon;
    public int offset=10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter(Collider other){
        if(other.transform.tag=="cube"){
            switch(transform.name){
            case "fireRed":
                //cannon.fireCannon(2,10);
                cannon.SetColor(2);
                break;
            case "fireBlue":
                //cannon.fireCannon(1,10);
                cannon.SetColor(1);
                break;
            case "fireYellow":
                //cannon.fireCannon(3,10);
                cannon.SetColor(3);
                break;
            case "fireGreen":
                //cannon.fireCannon(4,10);
                cannon.SetColor(4);
                break;
            case "fireWhite":
                //cannon.fireCannon(5,10);
                cannon.SetColor(5);
                break;
            case "firePink":
                //cannon.fireCannon(6,10);
                cannon.SetColor(6);
                break;
            
        }
        }
        
    }
    void OnTriggerExit(Collider other){
        if(other.transform.tag=="cube"){
            cannon.SetColor(0);
        }
    }
}
