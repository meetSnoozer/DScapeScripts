using UnityEngine;

public class slideMovementScript : MonoBehaviour
{
    Vector3 origin;
    public slideManager mng;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        origin = transform.position;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 pos = transform.position;
        pos.x+=Time.deltaTime*15f;
        transform.position = pos;
    }
    public void resetPos()
    {
        transform.position = origin;
        mng.resetSlides();
        enabled=false;
    }
}
