using UnityEngine;

public class bridgeSpawner : MonoBehaviour
{
    Transform bposition;
    public GameObject blueBridge,redBridge,yellowBridge,GreenBridge;
    public AudioSource click;
    public AudioClip clickSoundFxClip;
    public queueBridgeManager bridgeManager;
    int bIndex=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bposition = GameObject.Find("blocksPosition").transform;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void spawnBridgeFragment()
    {
        click.PlayOneShot(clickSoundFxClip);
        switch (transform.name)
        {
            case "Red Button":
                GameObject bb=Instantiate(redBridge,bposition.GetChild(bIndex).position,Quaternion.identity);
                bb.transform.localScale = new Vector3(15.0f, 1.0f, 4.0f);
                bridgeManager.addBridgeFrag(bb);
                //bIndex++;
                break;
            case "Green Button":
                GameObject cc=Instantiate(GreenBridge,bposition.GetChild(bIndex).position,Quaternion.identity);
                cc.transform.localScale = new Vector3(15.0f, 1.0f, 4.0f);
                bridgeManager.addBridgeFrag(cc);
                //bIndex++;
                break;
            case "Blue Button":
                GameObject dd=Instantiate(blueBridge,bposition.GetChild(bIndex).position,Quaternion.identity);
                dd.transform.localScale = new Vector3(15.0f, 1.0f, 4.0f);
                bridgeManager.addBridgeFrag(dd);
                //bIndex++;
                break;
            case "Yellow Button":
                GameObject ee=Instantiate(yellowBridge,bposition.GetChild(bIndex).position,Quaternion.identity);
                ee.transform.localScale = new Vector3(15.0f, 1.0f, 4.0f);
                bridgeManager.addBridgeFrag(ee);
                //bIndex++;
                break;
        }
    }
}
