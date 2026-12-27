using UnityEngine;

public class clockGear : MonoBehaviour
{
    public crankHolder refWheel;
    public crankerButton btn1,btn2;
    void OnTriggerEnter(Collider other)
    {
        
        Rigidbody rb = GetComponent<Rigidbody>();
        if(rb==null){return;}
        if(other.transform.name== "Empty Gear Slot")
        {   refWheel.return2Orig();
        btn1.val = 0;
        btn2.val = 0;
            transform.SetParent(other.transform);
            transform.localPosition = new Vector3(0f,0f,.003f);
            
            if (rb != null)
            {
                Destroy(rb);
            }
            
        }
    }
}
