using UnityEngine;

public class TrackScript : MonoBehaviour
{
    public float speed = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GameObject train = GameObject.Find("cart");
        if (Input.GetKeyDown(KeyCode.G))
        {
            StopOrGo();
        }
        if(train==null){
            speed=0f;
        }
    }
    void StopOrGo()
    {
        if (speed == 0f)
        {
            speed=15f;
        }
        else
        {
            speed=0f;
        }
    }
}
