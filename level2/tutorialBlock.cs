using UnityEngine;

public class tutorialBlock : MonoBehaviour
{
    GameObject parent;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      
    }
    void OnCollisionEnter(Collision other)
    {
        /*
        if (other.transform.tag == "container")
        {
            transform.SetParent(other.transform,true);
            //parent=other.gameObject;
            Destroy(this.gameObject.GetComponent<Rigidbody>());
        }*/
        
    }
}
