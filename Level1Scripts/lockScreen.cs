using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class lockScreen : MonoBehaviour
{
    public TMP_Text text;
    public TMP_Text slotNumber;
    public GameObject parentDoor;
    int targetValue;
    int num = 1;
    string value= "0000";
    bool opened = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetValue = int.Parse(slotNumber.text);
       
    }

    // Update is called once per frame
    void Update()
    {

    updateScreen();
        if (opened)
        {
            parentDoor.transform.rotation = new Quaternion(0,90,0,0);
            parentDoor.SetActive(false);
        }
    }
    public void updateValue(string val)
    {
        if (!value.Contains(val[0]))
        {
            value += val;
        value = value.Substring(1);
        }
        if (val[0] == value[0])
        {
            value+=val;
            value=value.Substring(1);
        }
        checkValue();
    }
    void updateScreen()
    {
         targetValue = int.Parse(slotNumber.text);
        text.text=value;
    }
    void checkValue()
    {
        int temp = 1;
        char[] numSplit=value.ToCharArray();
        foreach(char n in numSplit)
        {
            temp*=n-'0';
        }
        if (temp == targetValue)
        {
            opened=true;
        }
    }
}
