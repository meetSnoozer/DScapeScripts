using UnityEngine;

public class stackTube : MonoBehaviour
{
    Vector3 tubepos;
    string type;
    float offset=-7f;
    
    public bool ready=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tubepos=transform.position;
        switch (transform.name)
        {
            case "YellowTube":
                type="Yellow";
                break;
            case "RedTube":
                type="Red";
                break;
            case "CyanTube":
                type="Blue";
                break;
            case "GreenTube":
                type="Green";
                break;
            default:
                break;
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        offset=-7f;
        foreach (Transform child in transform)
        {
            child.position = new Vector3(tubepos.x+offset,tubepos.y,tubepos.z);
            offset+=2f;
        }
        foreach(Transform child in transform)
        {
            if (child.transform.name.Contains(type))
            {
                ready=true;
            }
            else
            {
                ready=false;
                break;
            }
        }
    }
}
