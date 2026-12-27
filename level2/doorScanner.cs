using UnityEngine;
using TMPro;
public class doorScanner : MonoBehaviour
{
    public bool open = false;
    public TMP_Text txt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (open)
        {
            txt.text = "open";
        }
        else
        {
            txt.text = "closed";
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
