using UnityEngine;

public class crankHolder : MonoBehaviour
{
    public GameObject numWheel,gearSlot;
    Quaternion orig;
    void Start()
    {
        orig = transform.rotation;
    }
    void Update()
    {
        if (gearSlot.transform.childCount != 0)
        {
            numWheel.transform.rotation = transform.rotation;
        }

        
    }
    public void return2Orig()
    {
        transform.rotation = orig;
    }
}
