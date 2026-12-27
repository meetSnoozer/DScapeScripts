using UnityEngine;

public class removeHighlights : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void unlight(string cubeName)
    {
        foreach(Transform child in transform)
        {
            if (child.name != cubeName)
            {
                child.GetComponent<Renderer>().enabled = false;
            }
            if (child.name == cubeName)
            {
                child.GetComponent<Renderer>().enabled = true;
            }
        }

    }
}
