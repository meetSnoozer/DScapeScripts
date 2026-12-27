using UnityEngine;

public class level5Trigger : MonoBehaviour
{
    level5Tutorial t5;
    Level1Manager manager;
    GameObject handle,mng;
    public GameObject endScene;
    void Start()
    {
        handle = GameObject.Find("levelHandle");
        t5= handle.GetComponent<level5Tutorial>();
        mng = GameObject.Find("GameStateManager");
        manager=mng.GetComponent<Level1Manager>();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.transform.name == "Player")
        {
            switch (transform.name)
            {
                case "wavesLook":
                    t5.lookAtWave();
                    break;
                case "missingGear":
                    t5.missingGear();
                    break;
                case "spikeLook":
                    t5.room2();
                    break;
                case "light":
                    t5.lightTrig();
                    break;
                case "lastRoom":
                    t5.lastRoom();
                    break;
                case "brokenGears":
                    t5.brokenGears();
                    break;
                case "mirrorsTrig":
                    t5.mirrorsView();
                    break;
                case "lastTrigger":
                    t5.finalClue();
                    break;
                case "chipTrigger":
                    
                    t5.finish();
                    endScene.SetActive(true);
                    manager.levelFinish();
                    //Invoke("delayScene",1f);
                    break;
                case "chipTriggertemp":
                    
                    t5.finish();
                    endScene.SetActive(true);
                    manager.levelFinish();
                    //Invoke("delayScene",1f);
                    break;
                    
            }
            Destroy(this.gameObject);
        }
        System.GC.Collect();

Resources.UnloadUnusedAssets();
    }
    void delayFinish()
    {
        t5.finish();

    }
    void delayScene()
    {
        endScene.SetActive(true);
    }
}
