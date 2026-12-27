using UnityEngine;

public class crusher : MonoBehaviour
{
    GameObject crushRoomDoor,indicator,manager;
    level3Tutorial tutorial;
    public bool finish = false;
    bool done=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        crushRoomDoor = GameObject.Find("Crusher Zone Gate");
        indicator = GameObject.Find("collectionIndicators");
        manager = GameObject.Find("Manager");
        tutorial = manager.GetComponent<level3Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("chargedKey");
        if (enemies.Length == 15)
        {
            //crushRoomDoor
            
            finish = true;
        }
        if (finish)
        {
            if (!done)
            {
                //tutorial.viewExit();
            }
            done=true;
            crushRoomDoor.transform.position+=new Vector3(0,0,-10f*Time.deltaTime);
            indicator.transform.GetChild(0).gameObject.SetActive(false);
            indicator.transform.GetChild(1).gameObject.SetActive(true);
            
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag=="container")
        {
            other.transform.localScale -= new Vector3(0f, .6f, 0f);
            other.gameObject.layer=LayerMask.NameToLayer("Default");
            other.gameObject.tag="chargedKey";

        }
    }
}
