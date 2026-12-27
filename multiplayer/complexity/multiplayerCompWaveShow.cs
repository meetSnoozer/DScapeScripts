using UnityEngine;

public class multiplayerCompWaveShow : MonoBehaviour
{
    public GameObject wave;
    void OnTriggerEnter(Collider other){
        if(other.tag=="cube"){
            wave.SetActive(true);
        }
    }
    void OnTriggerExit(Collider other){
        if(other.tag=="cube"){
            wave.SetActive(false);
        }
    }
    
}
