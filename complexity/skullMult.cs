using UnityEngine;

public class skullMult : MonoBehaviour
{
    bool active =false;
    public outputWave wave;
    float temp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        temp = wave.tempWave;
    }
    void OnTriggerEnter(Collider other)
    {
        if (!active && other.transform.name.Contains("skull"))
        {
            float multiplier = float.Parse(other.transform.GetChild(0).name);
            wave.waveFrequency=temp*multiplier;
            active=true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.transform.name.Contains("skull"))
        {
            active=false;
            wave.waveFrequency = temp;
        }
    }
}