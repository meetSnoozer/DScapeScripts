using UnityEngine;

public class claimButton : MonoBehaviour
{
    public mParent parent;
    public laserReceiver receiver;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void claimItem()
    {
        parent.resetMirrors();
        Invoke("delayClaim",.2f);
        
    }
    void delayClaim()
    {
        receiver.claim();
    }
}
