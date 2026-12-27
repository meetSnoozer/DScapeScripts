using UnityEngine;

public class blkManager : MonoBehaviour
{
    level5Tutorial t5;
    GameObject handle;
    outputWave b1,b2,b3,b4,b5,b6;
    bool balanced = false,open = false;
    float timer=10f;
    public Transform door;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        handle = GameObject.Find("levelHandle");
        t5= handle.GetComponent<level5Tutorial>();
        b1 = transform.GetChild(0).GetChild(0).GetComponent<outputWave>();
        b2 = transform.GetChild(1).GetChild(0).GetComponent<outputWave>();
        b3 = transform.GetChild(2).GetChild(0).GetComponent<outputWave>();
        b4 = transform.GetChild(3).GetChild(0).GetComponent<outputWave>();
        b5 = transform.GetChild(4).GetChild(0).GetComponent<outputWave>();
        b6 = transform.GetChild(5).GetChild(0).GetComponent<outputWave>();
        
    }

    // Update is called once per frame
    void Update()
    {
        checkValues();
        if (balanced)
        {
            if (timer >= 0f)
            {
                door.position = new Vector3		(door.position.x,door.position.y,door.position.z+5f*Time.deltaTime);
                timer-=Time.deltaTime;
            }
            if (!open)
            {
                t5.balancedWaves();
                open = true;
            }
        }
    }
    public void adjustSpeed(int newVal)
    {
        float fact = 1;
        b2.waveFrequency = Mathf.Log(newVal);
        b3.waveFrequency = newVal*1f;
        b4.waveFrequency = newVal*newVal*1f;
        b5.waveFrequency = Mathf.Pow(2,newVal);
        for(int i = 1; i <= newVal; i++)
        {
            fact*=i;
        }
        b6.waveFrequency = fact;
        b2.tempWave = Mathf.Log(newVal);
        b3.tempWave = newVal*1f;
        b4.tempWave = newVal*newVal*1f;
        b5.tempWave = Mathf.Pow(2,newVal);
        b6.tempWave = fact;
    }
    void checkValues()
    {
        int count = 0;
        if (!balanced)
        {
            if(Mathf.Abs(b1.waveFrequency-5f)<0.01f&&Mathf.Abs(b2.waveFrequency-5f)<0.01f&&Mathf.Abs(b3.waveFrequency-5f)<0.01f&&Mathf.Abs(b4.waveFrequency-5f)<0.01f&&Mathf.Abs(b5.waveFrequency-5f)<0.01f&&Mathf.Abs(b6.waveFrequency-5f)<0.01f)
            {
                balanced = true;
            }
        }
        if(Mathf.Abs(b1.waveFrequency-5f)<0.01f){
            count++;
        }
        if(Mathf.Abs(b2.waveFrequency-5f)<0.01f){
            count++;
        }
        if(Mathf.Abs(b3.waveFrequency-5f)<0.01f){
            count++;
        }
        if(Mathf.Abs(b4.waveFrequency-5f)<0.01f){
            count++;
        }
        if(Mathf.Abs(b5.waveFrequency-5f)<0.01f){
            count++;
        }
        if(!balanced&&t5.l1){
            t5.currentProgres = count*1f;
        t5.percentProgress = count/5f;
        }
        
    }
}