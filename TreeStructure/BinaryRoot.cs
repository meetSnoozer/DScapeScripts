using UnityEngine;

public class BinaryRoot : MonoBehaviour
{
    public string currentPath = "00000";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void modifyPath(string path)
    {
        int counter=0;
        for(int i = 0; i < 5; i++)
        {
            foreach(Transform child in transform.GetChild(i+1))
            {
                child.GetChild(0).gameObject.SetActive(false);
            }
        }
        for(int i = 0; i < 5; i++)
        {
            int binPath = path[i]-'0';
            counter+=binPath;
            transform.GetChild(i+1).GetChild(counter).GetChild(0).gameObject.SetActive(true);
        }

    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
