using UnityEngine;

public class changeLighting : MonoBehaviour
{
    bool colorChange = false;
    public jumpManager m1,m2,m3,m4;
    level5Tutorial t5;
    GameObject handle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         handle = GameObject.Find("levelHandle");
        t5= handle.GetComponent<level5Tutorial>();
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.childCount == 1 && !colorChange)
        {
            m1.colorChange = true;
            m2.colorChange = true;
            m3.colorChange = true;
            m4.colorChange = true;
            t5.lightChanged = true;
            colorChange = true;
            t5.progressIndicator(.5f,.1f);
        }
    }
}
