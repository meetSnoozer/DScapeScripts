using UnityEngine;

public class previewTrigger : MonoBehaviour
{
    public previewManager mng;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider other){
        if(transform.name=="jumpTrigger"&&other.transform.name=="Player"){
            mng.jumpQueue();
            Destroy(this.gameObject);
        }
        if(transform.name=="grabTrigger"&&other.transform.name=="Player"){
            mng.grabQueue();
            Destroy(this.gameObject);
        }
        if(transform.name=="lastTrigger"&&(other.transform.name=="Player"||other.transform.name.Contains("Box"))){
            mng.FinishQueue();
            Destroy(this.gameObject);
        }
    }
}
