using UnityEngine;

public class pulleyHook : MonoBehaviour
{
    public GameObject step;
    Vector3 pos,stepPos,target,stepTarget;
    GameObject temp;
    public bool haveWeight=false;
    public int weight = 0;
    string nm = "";
    bool pulled = false;
    public level1Tutorial tutorialSc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pos = transform.position;
        stepPos= step.transform.position;
        temp = new GameObject("tempParent");
        temp.transform.position=transform.position;
        temp.transform.SetParent(transform);   
    }

    // Update is called once per frame
    void Update()
    {
        //transform.position = new Vector3(pos.x,pos.y-weight,pos.z);
        //step.transform.position = new Vector3(stepPos.x,stepPos.y+weight,stepPos.z);
        if (haveWeight)
        {
            target = new Vector3(pos.x,pos.y-weight,pos.z);
            stepTarget = new Vector3(stepPos.x,stepPos.y+1.3f*weight,stepPos.z);
        }
        if (!haveWeight)
        {
            target=pos;
            stepTarget=stepPos;
        }
        transform.position = Vector3.Lerp(transform.position,target,Time.deltaTime);
        
        step.transform.position =Vector3.Lerp(step.transform.position,stepTarget,Time.deltaTime);
    }
    
    /*
    void OnCollisionEnter(Collision collision)
    {
       Debug.Log(collision.transform.name);
        if (collision.transform.name.Contains("Vector") || collision.transform.name.Contains("Array"))
        {
             haveWeight=true;
        Vector3 originalScale = collision.transform.localScale;
        
        //collision.transform.SetParent(temp.transform);
        collision.transform.localScale = originalScale;
            if (collision.transform.name.Contains("Int"))
            {
            dynamicPyra box = collision.transform.GetChild(0).GetComponent<dynamicPyra>();
            weight = box.offset;
            }
            if (collision.transform.name.Contains("Boolean"))
            {
            dynamicSphere box = collision.transform.GetChild(0).GetComponent<dynamicSphere>();
            weight = box.offset;
            }
            if (collision.transform.name.Contains("String"))
            {
            dynamicCube box = collision.transform.GetChild(0).GetComponent<dynamicCube>();
            weight = box.offset;
            }
        }
    }
    void OnCollisionStay(Collision collision)
    {
        
        if (collision.transform.name.Contains("Vector") || collision.transform.name.Contains("Array"))
        {
            Vector3 originalScale = collision.transform.localScale;
        
        //collision.transform.SetParent(temp.transform);
        collision.transform.localScale = originalScale;
        haveWeight=true;
            if (collision.transform.name.Contains("Int"))
            {
            dynamicPyra box = collision.transform.GetChild(0).GetComponent<dynamicPyra>();
            weight = box.offset;
            }
            if (collision.transform.name.Contains("Boolean"))
            {
            dynamicSphere box = collision.transform.GetChild(0).GetComponent<dynamicSphere>();
            weight = box.offset;
            }
            if (collision.transform.name.Contains("String"))
            {
            dynamicCube box = collision.transform.GetChild(0).GetComponent<dynamicCube>();
            weight = box.offset;
            }
        }
    }
    void OnCollisionExit(Collision collision)
    {
        
        if (collision.transform.name.Contains("Vector") || collision.transform.name.Contains("Array"))
        {
            haveWeight=false;
        //collision.transform.SetParent(null);
            if (collision.transform.name.Contains("Int"))
            {
            dynamicPyra box = collision.transform.GetChild(0).GetComponent<dynamicPyra>();
            weight = box.offset;
            }
            if (collision.transform.name.Contains("Boolean"))
            {
            dynamicSphere box = collision.transform.GetChild(0).GetComponent<dynamicSphere>();
            weight = box.offset;
            }
            if (collision.transform.name.Contains("String"))
            {
            dynamicCube box = collision.transform.GetChild(0).GetComponent<dynamicCube>();
            weight = box.offset;
            }
        }

    }
    void OnTriggerStay(Collider other)
    {
        
        if (other.transform.name.Contains("Vector") || other.transform.name.Contains("Array"))
        {
            Vector3 originalScale = other.transform.localScale;
        
        //other.transform.SetParent(temp.transform);
        other.transform.localScale = originalScale;
        haveWeight=true;
        
            if (other.transform.name.Contains("Int"))
            {
            dynamicPyra box = other.transform.GetChild(0).GetComponent<dynamicPyra>();
            weight = box.offset;
            }
            if (other.transform.name.Contains("Boolean"))
            {
            dynamicSphere box = other.transform.GetChild(0).GetComponent<dynamicSphere>();
            weight = box.offset;
            }
            if (other.transform.name.Contains("String"))
            {
            dynamicCube box = other.transform.GetChild(0).GetComponent<dynamicCube>();
            weight = box.offset;
            }
        }
    } void OnCollisionExit(Collider other)
    {
        if (other.transform.name.Contains("Vector") || other.transform.name.Contains("Array"))
        {
            haveWeight=false;
        //other.transform.SetParent(null);
            if (other.transform.name.Contains("Int"))
            {
            dynamicPyra box = other.transform.GetChild(0).GetComponent<dynamicPyra>();
            weight = box.offset;
            }
            if (other.transform.name.Contains("Boolean"))
            {
            dynamicSphere box = other.transform.GetChild(0).GetComponent<dynamicSphere>();
            weight = box.offset;
            }
            if (other.transform.name.Contains("String"))
            {
            dynamicCube box = other.transform.GetChild(0).GetComponent<dynamicCube>();
            weight = box.offset;
            }
        }
    }
    
    */
    void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.name);
       
        if (other.transform.name.Contains("Vector") || other.transform.name.Contains("Array"))
        {
            haveWeight=true;
             //weight=5; 
        Vector3 originalScale = other.transform.localScale;
        
        //other.transform.SetParent(temp.transform);
        other.transform.localScale = originalScale;
            if (other.transform.name.Contains("Int"))
            {
            dynamicPyra box = other.transform.GetChild(0).GetComponent<dynamicPyra>();
            weight = box.offset;
            
            }
            if (other.transform.name.Contains("Boolean"))
            {
            dynamicSphere box = other.transform.GetChild(0).GetComponent<dynamicSphere>();
            weight = box.offset;
            }
            if (other.transform.name.Contains("String"))
            {
            dynamicCube box = other.transform.GetChild(0).GetComponent<dynamicCube>();
            weight = box.offset;
            }
         if(!pulled){
            pulled = true;
            moveProgress();
        }
        }
        
        Debug.Log(weight);
    }
   void OnTriggerExit(Collider other)
    {
        //Debug.Log(other.name);
        
        if (other.transform.name.Contains("Vector") || other.transform.name.Contains("Array"))
        {
            if(pulled){
                resetProgress();
                pulled = false; 
            }
            haveWeight=false;
             weight=0;
            
            
        }
        
        //Debug.Log(weight);
    }
    void moveProgress(){
        if(transform.name=="Pulley Hook 1"){
            float prgCapped = weight/3f;
            if(prgCapped>1f){
                tutorialSc.progressIndicator(0f,0f); 
            }
            else{
                tutorialSc.progressIndicator(prgCapped*.75f,prgCapped*.15f); 
            }
        }
        if(transform.name=="Pulley Hook 2"){
            float prgCapped = weight/7f;
            if(prgCapped>1f){
                tutorialSc.progressIndicator(0f,0f); 
            }
            else{
                tutorialSc.progressIndicator(prgCapped*1.75f,prgCapped*.35f);   
            }
            
        }
        if(transform.name=="Pulley Hook 3"){
            float prgCapped = Mathf.Clamp01(weight / 10f);
            tutorialSc.progressIndicator(prgCapped*2.5f,prgCapped*.5f);   
        }
    }
    void resetProgress(){
        if(transform.name=="Pulley Hook 1"){
            float prgCapped = weight/3f;
            if(prgCapped>1f){
                tutorialSc.progressIndicator(0f,0f); 
            }
            else{
                tutorialSc.progressIndicator(-prgCapped*.75f,-prgCapped*.15f); 
            }
              
        }
        if(transform.name=="Pulley Hook 2"){
            float prgCapped = weight/7f;
            if(prgCapped>1f){
                tutorialSc.progressIndicator(0f,0f); 
            }
            else{
                tutorialSc.progressIndicator(-prgCapped*1.75f,-prgCapped*.35f);  
            }
             
        }
        if(transform.name=="Pulley Hook 3"){
            float prgCapped = Mathf.Clamp01(weight / 10f);
            tutorialSc.progressIndicator(-prgCapped*2.5f,-prgCapped*.5f);   
        }
    }
}
