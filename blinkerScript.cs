using UnityEngine;

public class blinkerScript : MonoBehaviour
{
    GameObject glower;
    bool glow=true;
    float tm = 0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        glower = transform.GetChild(0).GetChild(0).gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        tm-=Time.deltaTime;
        if(tm<=0f){
            if(glow){
                glow=false;
            }
            else
            {
                glow=true;
            }
            tm=.5f;
            glower.SetActive(glow);
        }
    }
}
