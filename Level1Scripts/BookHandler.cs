using UnityEngine;

public class BookHandler : MonoBehaviour
{
    GameObject[] books = {};
    public GameObject organizer;
    Vector3 pos = new Vector3(0f,0f,-.35f);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int num=0;
        foreach(Transform child in transform)
        {
            Vector3 buffer = new Vector3(0f,0f,1f*num);
            child.transform.position = organizer.transform.position+buffer;
            child.transform.rotation = new Quaternion(0,0,0,0);
            child.transform.localScale = new Vector3(.6f,.6f,.2f);
            num++;
        }
    }
}
