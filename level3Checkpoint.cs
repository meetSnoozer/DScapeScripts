using UnityEngine;

public class level3Checkpoint : MonoBehaviour
{
    GameObject player;
    CharacterController controller;
    public Transform s1,s2,s3,s4;
    int progress=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player=GameObject.Find("Player");
        controller = player.GetComponent<CharacterController>();
        Transform []spawnSpots = {s1,s2,s3,s4};
        
        progress = PlayerPrefs.GetInt("level3progress",0);
        controller.enabled=false;
        player.transform.position = spawnSpots[progress].position;
        controller.enabled=true;
    }

}
