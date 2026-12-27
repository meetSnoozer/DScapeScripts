using UnityEngine;

public class mirror : MonoBehaviour
{
    public bool bounced = false;
    Renderer renderer;
    Quaternion startingRotation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        renderer = GetComponent<Renderer>();
        startingRotation = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        if (bounced)
        {
            renderer.material.color = Color.red;
        }
        else
        {
            renderer.material.color = Color.white;
        } 
    }
    public void reset()
    {
        if (bounced)
        {
            transform.rotation = startingRotation;
        renderer.material.color = Color.white;
        bounced = false;
        Invoke("reset",.1f);
        }
    }
}
