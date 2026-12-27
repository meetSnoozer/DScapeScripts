using UnityEngine;

public class cover : MonoBehaviour
{
    public bool cover1=false;

    float offset = -1f;
    Vector3 pos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        /*
        if (cover1)
        {
            transform.rotation = Quaternion.Euler(0, 90, 90);
            
        }
        if (!cover1)
        {
            transform.rotation=Quaternion.Euler(0, 90, 0);
        }
        */
        transform.GetChild(0).gameObject.SetActive(cover1);
    }
    public void coverMove()
    {
        cover1=!cover1;
       
        offset*=-1f;
    }
}
