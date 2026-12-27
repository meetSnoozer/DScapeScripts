using UnityEngine;

public class level2CheckPoint : MonoBehaviour
{
    GameObject player;
    CharacterController controller;
    public GameObject keyPrefab,holder,hanoiWall,tubeWall,blockers,keyObjective;
    public Transform s1,s2,s3,s4;
    int progress=0;
    string areaDone="";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player=GameObject.Find("Player");
        controller = player.GetComponent<CharacterController>();
        Transform []spawnSpots = {s1,s2,s3,s4};
        progress = PlayerPrefs.GetInt("level2progress",0);
        areaDone =  PlayerPrefs.GetString("level2keys","");
        Debug.Log("area done: "+areaDone);
        controller.enabled=false;
        player.transform.position = spawnSpots[progress].position;
        controller.enabled=true;
        switch (progress)
        {
            case 1:
                GameObject key = Instantiate(keyPrefab,holder.transform);
                key.transform.name="key";
                keyObjective.SetActive(true);
                if (areaDone == "hanoi")
                {
                    hanoiWall.SetActive(true);
                }
                if (areaDone == "tube")
                {
                    tubeWall.SetActive(true);
                }
                blockers.SetActive(false);
                break;
            case 2:
                GameObject key1 = Instantiate(keyPrefab,holder.transform);
                key1.transform.name="key";
                GameObject key2 = Instantiate(keyPrefab,holder.transform);
                key2.transform.name="key";
                blockers.SetActive(false);
                break;
            case 3:
                break;
        }
    }
}
