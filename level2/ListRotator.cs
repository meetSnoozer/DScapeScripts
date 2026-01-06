using UnityEngine;

public class ListRotator : MonoBehaviour
{
    public GameObject listWheel;
    float rotation = 0f;
    float newTarget=0f;
    bool rotating = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        listWheel.transform.localRotation = Quaternion.Euler(rotation,0f,0f);
        tryRotation();


    }
    void tryRotation()
    {
        if (rotation < newTarget)
        {
            rotation+=50f*Time.deltaTime;
            rotating = true;
        }
        else
        {
            rotating=false;
        }
    }
    public void startRotating()
    {
        if (!rotating)
        {
            newTarget+=90f;
        }
        
    }
}
