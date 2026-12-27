using UnityEngine;

public class spawnBlockers : MonoBehaviour
{
    public GameObject blue,red,green,yellow;
    float timer = 1f;
    int phase = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer-=5*Time.deltaTime;
        if (timer <= 0f)
        {
            //Instantiate(blue,transform.position,Quaternion.Euler(90f,0,0));
           
            switch (phase)
            {
                case 0:
                    Instantiate(red,this.transform.position,Quaternion.Euler(90f,0,0));
                    phase++;
                    break;
                case 1:
                    Instantiate(blue,this.transform.position,Quaternion.Euler(90f,0,0));
                    phase++;
                    break;
                case 2:
                    Instantiate(yellow,this.transform.position,Quaternion.Euler(90f,0,0));
                    phase++;
                    break;
                case 3:
                    Instantiate(green,this.transform.position,Quaternion.Euler(90f,0,0));
                    phase=0;
                    break;
                
            }
            timer=2f;
        }    
    }
}
