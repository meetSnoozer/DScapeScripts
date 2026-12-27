using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class mParent : MonoBehaviour
{
    int bounces = 5;
    public int bounce = 5,val=0;
    public int maxBounce =5;
    public bool vec = false;
    public TMP_Text txt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {
        bounce=maxBounce;
        val = 0;
        foreach(Transform child in transform)
        {
            mirror mir = child.GetComponent<mirror>();
            if (mir.bounced)
            {
                val++;
            }
        }
        bounce -= val;
        txt.text = (bounce).ToString();
        if (bounce ==-1&&!vec)
        {
            txt.text = "index out of range";
        }
        if (vec)
        {
            txt.text = "Unlimited\n"+val.ToString();
        }
    }
    public void resetMirrors()
    {
        foreach(Transform child in transform)
        {
            mirror mirror = child.GetComponent<mirror>();
            mirror.reset();
        }
    }
    public void resetStatus()
    {
        foreach(Transform child in transform)
        {
            mirror mir = child.GetComponent<mirror>();
            mir.bounced=false;
        }
    }
}
