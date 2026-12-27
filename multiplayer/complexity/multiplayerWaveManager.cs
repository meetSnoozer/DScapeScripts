using UnityEngine;
using TMPro;
using Photon.Pun; // Required for PUN 2

public class multiplayerWaveManager : MonoBehaviourPun
{
    public outputWave b1,b2,b3,b4,b5,b6,b7;
    bool balanced = false, open = false;
    float timer = 10f;
    int cVal = 0;
    public TextMeshPro textComponent;

    void Start()
    {
        
    }

    // Call this method from your UI buttons (e.g., + / - buttons)
    public void adjustWaves(int val)
    {
        // Send the action through an RPC so all players sync the adjustment
        photonView.RPC("RPC_AdjustWaves", RpcTarget.All, val);
    }

    [PunRPC]
    void RPC_AdjustWaves(int val)
    {
        if(val == 1)
        {
            cVal++;
        }
        else
        {
            if(cVal > 0)
            {
                cVal--;
            }
        }
        adjustSpeed(cVal);
        
        if (textComponent != null)
        {
            textComponent.text = $"{cVal}";
        }
    }

    public void adjustSpeed(int newVal)
    {
        float fact = 1;
        
        // Safety check to prevent log of 0 or negative numbers if newVal is 0
        float logVal = newVal > 0 ? Mathf.Log(newVal) : 0f;

        if(b2 != null) { b2.waveFrequency = logVal; b2.tempWave = logVal; }
        if(b3 != null) { b3.waveFrequency = newVal * 1f; b3.tempWave = newVal * 1f; }
        if(b4 != null) { b4.waveFrequency = newVal * newVal * 1f; b4.tempWave = newVal * newVal * 1f; }
        if(b5 != null) { b5.waveFrequency = Mathf.Pow(2, newVal); b5.tempWave = Mathf.Pow(2, newVal); }
        
        for(int i = 1; i <= newVal; i++)
        {
            fact *= i;
        }
        
        if(b6 != null) { b6.waveFrequency = fact; b6.tempWave = fact; }
        if(b7 != null) { b7.waveFrequency = newVal; }
    }
}

/*
using UnityEngine;
using TMPro;
public class multiplayerWaveManager : MonoBehaviour
{
    public outputWave b1,b2,b3,b4,b5,b6,b7;
    bool balanced = false,open = false;
    float timer=10f;
    int cVal = 0;
    public TextMeshPro textComponent;
    void Start()
    {
        
        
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
        b7.waveFrequency = newVal;
    }
    public void adjustWaves(int val){
        if(val==1){
            cVal++;
        }
        else{
            if(cVal>0){
                cVal--;
            }
        }
        adjustSpeed(cVal);
        textComponent.text = $"{cVal}";
    }
}

*/