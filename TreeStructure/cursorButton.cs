using UnityEngine;

public class cursorButton : MonoBehaviour
{
    string objName;
    binaryCodeHandler handler;
    GameObject digitHandler;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        objName = gameObject.name;
        digitHandler = GameObject.Find("Digits");
        handler = digitHandler.GetComponent<binaryCodeHandler>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void buttonPress()
    {
        if (objName.Contains("Left"))
        {
            handler.moveLeft();
        }
        if (objName.Contains("Right"))
        {
            handler.moveRight();
        }
        if (objName.Contains("Edit"))
        {
            handler.changeValue();
        }
        
    }
}
