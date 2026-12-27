using UnityEngine;

public class progressLocator : MonoBehaviour
{
    GameObject player;
    CharacterController controller;
    public Transform s1,s2,s3,s4;
    public Transform b1,b2,b3,b4,b5,blockParent;
    public GameObject m2,m3;
    int progress=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player=GameObject.Find("Player");
        controller = player.GetComponent<CharacterController>();
        Transform []spawnSpots = {s1,s2,s3,s4};
        Transform [] blocks = {b1,b2,b3,b4,b5};
        progress = PlayerPrefs.GetInt("level1progress",0);
        controller.enabled=false;
        player.transform.position = spawnSpots[progress].position;
        controller.enabled=true;
        if (progress == 1)
        {
            m2.SetActive(true);
        }
        if (progress == 2)
        {
            m3.SetActive(true);
        }
        if (progress >= 2)
        {
            for(int i = 0; i <5; i++)
            {
                blocks[i].SetParent(blockParent);
                Destroy(blocks[i].gameObject.GetComponent<Rigidbody>());
                blocks[i].name="red";
                blocks[i].localPosition= new Vector3(-.386f+(.2f*i),3,0);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
