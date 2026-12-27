using UnityEngine;

public class multiplayerPushPopButton : MonoBehaviour
{
    public multiplayerStackPlatforms plat;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other){
        if(other.transform.tag=="cube"){
            if(transform.name=="pop"){
                plat.customRemove();
                Debug.Log("popActivated");
            }
            if(transform.name=="push"){
                plat.customAdd();
                Debug.Log("pushActivated");
            }
            if(transform.name=="1"){
                plat.selected=1;
                plat.updateColor(0);
            }
            if(transform.name=="0"){
                plat.selected=0;
                plat.updateColor(1);
            }
            if(transform.name=="2"){
                plat.selected=2;
                plat.updateColor(2);
            }
            if(transform.name=="3"){
                plat.selected=3;
                plat.updateColor(3);
            }
            
        }
    }
}
