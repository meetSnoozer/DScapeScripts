using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class indexHandle : MonoBehaviour
{

 public TMP_Text txt;
 public int index=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void UpdateIndexDisplay(int val)
    {
        index+=val;
        txt.text=$"{index}";
    }
}
