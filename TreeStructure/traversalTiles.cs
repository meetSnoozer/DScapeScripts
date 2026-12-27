using UnityEngine;

public class traversalTiles : MonoBehaviour
{
    public GameObject previousStep,nextStep;
    Collider prevCollider, nextCollider;
    GameObject tutorialHandle;
    level4Tutorial tutorial;
    bool active = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        prevCollider = previousStep.GetComponent<Collider>();
        nextCollider = nextStep.GetComponent<Collider>();
        tutorialHandle = GameObject.Find("levelTutorial");
        tutorial = tutorialHandle.GetComponent<level4Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Something hit me: " + collision.gameObject.name);
        
        if (collision.gameObject.name.Contains("Player"))
        {
            Debug.Log("land");
            prevCollider.isTrigger=true;
            nextCollider.isTrigger = false;
            
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("land");
            prevCollider.isTrigger=true;
            nextCollider.isTrigger = false;
        }
        Collider parentCollider = transform.parent.GetComponent<Collider>();
        MeshRenderer parentRenderer = transform.parent.GetComponent<MeshRenderer>();
if (parentCollider != null && !parentCollider.isTrigger)
{
    
    if (parentRenderer != null)
    {
        parentRenderer.material.color = Color.green;
        if(!active){
                active=true;
                if(transform.tag!="drawer"){
                    tutorial.progressIndicator(.25f,.05f);
                }
                
            }
    }
}
        else
        {
            parentRenderer.material.color = Color.red;
        }
    }
}
