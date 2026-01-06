using UnityEngine;
using UnityEngine.UI;
public class ItemDetails : MonoBehaviour
{
    public Text txt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void setLabel(string name){
        txt.text=name;
    }
}
