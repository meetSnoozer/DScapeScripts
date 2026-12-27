using UnityEngine;

public class removeBlockHighlights : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void unlight(string name)
    {
        foreach(Transform child in transform)
        {
            if (child.name != name)
            {
                child.GetChild(0).gameObject.SetActive(false);
                child.GetComponent<slidingBlocksElements>().isActive=false;
            }
            else
            {
                child.GetChild(0).gameObject.SetActive(true);
                child.GetComponent<slidingBlocksElements>().isActive=true;
            }
        }
    }
}
