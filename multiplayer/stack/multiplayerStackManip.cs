using UnityEngine;
using TMPro;
public class multiplayerStackManip : MonoBehaviour
{
    
    public int stackLayer=0;
    public int limit = 1;
    public void addLayer(){
        if(stackLayer<limit){
            transform.GetChild(stackLayer).gameObject.SetActive(true);
            stackLayer++;
            Debug.Log("push success");
        }
    }
    public void removeLayer(){
        if(stackLayer>0){
            stackLayer--;
            transform.GetChild(stackLayer).gameObject.SetActive(false);
            
            Debug.Log("pop success");
        }
    }
    
}
